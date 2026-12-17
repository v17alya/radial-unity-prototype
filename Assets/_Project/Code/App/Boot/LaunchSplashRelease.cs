using RadialPrototype.Shared.Ticking;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
#endif

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// Lets the Android launch screen go (<c>LaunchSplashHold</c> in <c>Plugins/Android/LaunchSplash.androidlib</c>) once
    /// the game has drawn a few frames. Until then the launch icon covers the window, so no blank frame shows in between.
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
#endif
        }
    }
}
