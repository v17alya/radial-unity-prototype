using System;
using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// Rocks the obstacle back and forth around where it was placed, like a pendulum.
    /// </summary>
    [Serializable]
    public sealed class Swing : ObstacleBehaviour
    {
        [SerializeField]
        [Range(0f, 180f)]
        [Tooltip("The largest turn either way, degrees.")]
        private float _amplitude = 35f;

        [SerializeField]
        [Min(0.1f)]
        [Tooltip("Seconds for a full swing there and back.")]
        private float _period = 2f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Where in the swing the obstacle starts, as a share of the period.")]
        private float _phase;

        public Swing()
        {
        }

        public Swing(float amplitude, float period, float phase)
        {
            _amplitude = amplitude;
            _period = period;
            _phase = phase;
        }

        public override void Apply(float time, ref ObstaclePose pose)
        {
            pose.Angle += _amplitude * Mathf.Sin(2f * Mathf.PI * ((time / _period) + _phase));
        }
    }
}
