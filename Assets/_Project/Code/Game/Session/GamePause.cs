using System;
using UnityEngine;

namespace RadialPrototype.Game.Session
{
    /// <summary>
    /// Freezes game time while a window covers a run.
    /// </summary>
    public sealed class GamePause : IDisposable
    {
        public bool IsPaused { get; private set; }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
        }

        public void Resume()
        {
            if (IsPaused)
            {
                IsPaused = false;
                Time.timeScale = 1f;
            }
        }

        /// <summary>
        /// A scene unloaded in a pause doesn't leave the next one frozen.
        /// </summary>
        public void Dispose()
        {
            Resume();
        }
    }
}
