#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Threading;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// Android vibrations through <c>Vibrator.vibrate(VibrationEffect)</c>. The effects are built once and played
    /// from a worker thread, because the JNI call can take a few milliseconds and would show up in the frame.
    /// </summary>
    public sealed class AndroidHaptics : IHaptics, IDisposable
    {
        private const int NoPattern = -1;
        private const int SetupFrameCapacity = 64;

        private static readonly TimeSpan s_stopTimeout = TimeSpan.FromSeconds(1);

        private readonly IntPtr[] _effects = new IntPtr[Enum.GetValues(typeof(HapticPattern)).Length];
        private readonly jvalue[] _args = new jvalue[1];
        private readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private readonly Thread _thread;

        private IntPtr _activity;
        private IntPtr _vibrator;
        private IntPtr _vibrate;
        private int _pending = NoPattern;
        private volatile bool _isDisposed;

        public AndroidHaptics()
        {
            // The activity can only be read on the main thread; the worker takes it from here.
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                _activity = AndroidJNI.NewGlobalRef(activity.GetRawObject());
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Haptics are off: the activity could not be read. {exception.Message}");
            }

            _thread = new Thread(Run) { IsBackground = true, Name = "Haptics" };
            _thread.Start();
        }

        public void Play(HapticPattern pattern)
        {
            if (_isDisposed)
            {
                return;
            }

            Interlocked.Exchange(ref _pending, (int)pattern);
            _wake.Set();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _wake.Set();
            if (_thread.Join(s_stopTimeout))
            {
                _wake.Dispose();
            }
        }

        private static (long[] Timings, int[] Amplitudes) Waveform(HapticPattern pattern)
        {
            // Timings alternate a pause and a pulse in milliseconds; every pause has amplitude 0.
            return pattern switch
            {
                HapticPattern.Tick => (new long[] { 0, 12 }, new[] { 0, 60 }),
                HapticPattern.Tap => (new long[] { 0, 25 }, new[] { 0, 120 }),
                HapticPattern.Success => (new long[] { 0, 80, 60, 120 }, new[] { 0, 140, 0, 200 }),
                _ => (new long[] { 0, 60, 50, 90 }, new[] { 0, 255, 0, 255 }),
            };
        }

        private static bool ClearJavaException()
        {
            IntPtr exception = AndroidJNI.ExceptionOccurred();
            if (exception == IntPtr.Zero)
            {
                return false;
            }

            AndroidJNI.ExceptionClear();
            AndroidJNI.DeleteLocalRef(exception);
            return true;
        }

        private static bool Failed(IntPtr result, string what)
        {
            if (!ClearJavaException() && result != IntPtr.Zero)
            {
                return false;
            }

            Debug.LogWarning($"Haptics are off: {what} is unavailable.");
            return true;
        }

        private void Run()
        {
            if (_activity == IntPtr.Zero || AndroidJNI.AttachCurrentThread() != 0)
            {
                return;
            }

            bool isReady = false;
            if (AndroidJNI.PushLocalFrame(SetupFrameCapacity) >= 0)
            {
                try
                {
                    isReady = TrySetUp();
                }
                finally
                {
                    AndroidJNI.PopLocalFrame(IntPtr.Zero);
                }
            }

            AndroidJNI.DeleteGlobalRef(_activity);
            _activity = IntPtr.Zero;

            while (isReady)
            {
                _wake.WaitOne();
                if (_isDisposed)
                {
                    break;
                }

                int pending = Interlocked.Exchange(ref _pending, NoPattern);
                if (pending == NoPattern)
                {
                    continue;
                }

                _args[0].l = _effects[pending];
                AndroidJNI.CallVoidMethod(_vibrator, _vibrate, _args);
                ClearJavaException();
            }

            Release();
            AndroidJNI.DetachCurrentThread();
        }

        private bool TrySetUp()
        {
            IntPtr activityClass = AndroidJNI.GetObjectClass(_activity);
            IntPtr getSystemService = AndroidJNI.GetMethodID(activityClass, "getSystemService", "(Ljava/lang/String;)Ljava/lang/Object;");
            if (Failed(getSystemService, "Context.getSystemService"))
            {
                return false;
            }

            IntPtr name = AndroidJNI.NewStringUTF("vibrator");
            IntPtr vibrator = AndroidJNI.CallObjectMethod(_activity, getSystemService, new[] { new jvalue { l = name } });
            if (Failed(vibrator, "the vibrator service"))
            {
                return false;
            }

            IntPtr vibratorClass = AndroidJNI.GetObjectClass(vibrator);
            IntPtr hasVibrator = AndroidJNI.GetMethodID(vibratorClass, "hasVibrator", "()Z");
            if (Failed(hasVibrator, "Vibrator.hasVibrator") || !AndroidJNI.CallBooleanMethod(vibrator, hasVibrator, Array.Empty<jvalue>()) || ClearJavaException())
            {
                return false;
            }

            _vibrate = AndroidJNI.GetMethodID(vibratorClass, "vibrate", "(Landroid/os/VibrationEffect;)V");
            IntPtr effectClass = AndroidJNI.FindClass("android/os/VibrationEffect");
            if (Failed(_vibrate, "Vibrator.vibrate") || Failed(effectClass, "VibrationEffect"))
            {
                return false;
            }

            IntPtr createWaveform = AndroidJNI.GetStaticMethodID(effectClass, "createWaveform", "([J[II)Landroid/os/VibrationEffect;");
            if (Failed(createWaveform, "VibrationEffect.createWaveform"))
            {
                return false;
            }

            _vibrator = AndroidJNI.NewGlobalRef(vibrator);
            foreach (HapticPattern pattern in Enum.GetValues(typeof(HapticPattern)))
            {
                (long[] timings, int[] amplitudes) = Waveform(pattern);
                jvalue[] args = new[]
                {
                    new jvalue { l = AndroidJNI.ToLongArray(timings) },
                    new jvalue { l = AndroidJNI.ToIntArray(amplitudes) },
                    new jvalue { i = -1 },
                };
                IntPtr effect = AndroidJNI.CallStaticObjectMethod(effectClass, createWaveform, args);
                if (Failed(effect, $"the {pattern} effect"))
                {
                    return false;
                }

                _effects[(int)pattern] = AndroidJNI.NewGlobalRef(effect);
            }

            return true;
        }

        private void Release()
        {
            for (int i = 0; i < _effects.Length; i++)
            {
                if (_effects[i] != IntPtr.Zero)
                {
                    AndroidJNI.DeleteGlobalRef(_effects[i]);
                    _effects[i] = IntPtr.Zero;
                }
            }

            if (_vibrator != IntPtr.Zero)
            {
                AndroidJNI.DeleteGlobalRef(_vibrator);
                _vibrator = IntPtr.Zero;
            }
        }
    }
}
#endif
