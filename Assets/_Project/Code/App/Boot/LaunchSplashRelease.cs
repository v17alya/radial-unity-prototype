using RadialPrototype.Shared.Ticking;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
#elif UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// Lets the Android launch screen go (<c>LaunchSplashHold</c> in <c>Plugins/Android/LaunchSplash.androidlib</c>) once
    /// the game has drawn a few frames. Until then the launch icon covers the window, so no blank frame shows in between.
    /// The web page's loader waits for the same moment (<c>Plugins/WebGL/GameReady.jslib</c>).
    /// </summary>
    public sealed class LaunchSplashRelease : ITickable
    {
        // Frames right after the first one may not be on screen yet.
        private const int FramesToWait = 5;

        private int _frames;

        public void Tick(float deltaTime)
        {
            if (_frames > FramesToWait)
            {
                return;
            }

            _frames++;
            if (_frames > FramesToWait)
            {
                Release();
            }
        }

        private static void Release()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var hold = new AndroidJavaClass("com.vitaliinovosad.radialprototype.launchsplash.LaunchSplashHold");
            hold.CallStatic("release");
#elif UNITY_WEBGL && !UNITY_EDITOR
            RadialGameReady();
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void RadialGameReady();
#endif
    }
}
