using System;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// Which game events vibrate, the waveform each one plays, and how often swallowed pieces may tick.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Haptics Config", fileName = nameof(HapticsConfig))]
    public sealed class HapticsConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Shortest gap between two swallow ticks, seconds; pieces swallowed in between share one tick.")]
        private float _swallowInterval = 0.08f;

        [SerializeField]
        [Tooltip("Per swallowed piece, at most once per interval.")]
        private HapticWaveform _tick = new HapticWaveform(new HapticPulse(12, 60));

        [SerializeField]
        [Tooltip("On a tap that launches a run or closes an end screen.")]
        private HapticWaveform _tap = new HapticWaveform(new HapticPulse(25, 120));

        [SerializeField]
        [Tooltip("When the balloon reaches the finish.")]
        private HapticWaveform _success = new HapticWaveform(new HapticPulse(80, 140), new HapticPulse(120, 200, 60));

        [SerializeField]
        [Tooltip("When the balloon is hit.")]
        private HapticWaveform _failure = new HapticWaveform(new HapticPulse(60, 255), new HapticPulse(90, 255, 50));

        public float SwallowInterval => _swallowInterval;

        public HapticWaveform For(HapticPattern pattern)
        {
            return pattern switch
            {
                HapticPattern.Tick => _tick,
                HapticPattern.Tap => _tap,
                HapticPattern.Success => _success,
                HapticPattern.Failure => _failure,
                _ => throw new ArgumentOutOfRangeException(nameof(pattern), pattern, null),
            };
        }
    }
}
