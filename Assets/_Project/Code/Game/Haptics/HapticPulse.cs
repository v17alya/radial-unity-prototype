using System;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// One pulse of a vibration and the pause before it.
    /// </summary>
    [Serializable]
    public struct HapticPulse
    {
        [SerializeField]
        [Min(0)]
        [Tooltip("Pause before the pulse, milliseconds.")]
        private int _pauseMs;

        [SerializeField]
        [Min(1)]
        [Tooltip("Pulse length, milliseconds.")]
        private int _durationMs;

        [SerializeField]
        [Range(1, 255)]
        [Tooltip("Pulse strength, 1 to 255.")]
        private int _amplitude;

        public HapticPulse(int durationMs, int amplitude, int pauseMs = 0)
        {
            _pauseMs = pauseMs;
            _durationMs = durationMs;
            _amplitude = amplitude;
        }

        public int PauseMs => _pauseMs;

        public int DurationMs => _durationMs;

        public int Amplitude => _amplitude;
    }
}
