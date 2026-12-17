using System;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// One vibration: a series of pulses, each after a pause. Off: the event doesn't vibrate.
    /// </summary>
    [Serializable]
    public sealed class HapticWaveform
    {
        [SerializeField]
        [Tooltip("Off: this event doesn't vibrate.")]
        private bool _isOn = true;

        [SerializeField]
        private HapticPulse[] _pulses;

        public HapticWaveform(params HapticPulse[] pulses)
        {
            _pulses = pulses;
        }

        public bool IsOn => _isOn && _pulses.Length > 0;

        /// <summary>
        /// The waveform as Android's <c>VibrationEffect.createWaveform</c> takes it: a pause and a pulse per entry, in
        /// milliseconds, with amplitude 0 for every pause.
        /// </summary>
        public (long[] Timings, int[] Amplitudes) ToTimings()
        {
            long[] timings = new long[_pulses.Length * 2];
            int[] amplitudes = new int[_pulses.Length * 2];
            for (int i = 0; i < _pulses.Length; i++)
            {
                timings[i * 2] = _pulses[i].PauseMs;
                timings[(i * 2) + 1] = _pulses[i].DurationMs;
                amplitudes[(i * 2) + 1] = _pulses[i].Amplitude;
            }

            return (timings, amplitudes);
        }
    }
}
