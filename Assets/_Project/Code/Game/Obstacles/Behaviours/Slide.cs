using System;
using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// Moves the obstacle to an offset and back, easing at both ends.
    /// </summary>
    [Serializable]
    public sealed class Slide : ObstacleBehaviour
    {
        [SerializeField]
        [Tooltip("The far end of the slide, relative to where the obstacle was placed, world units.")]
        private Vector2 _offset = new Vector2(2f, 0f);

        [SerializeField]
        [Min(0.1f)]
        [Tooltip("Seconds for a full trip there and back.")]
        private float _period = 2.5f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Where in the trip the obstacle starts, as a share of the period.")]
        private float _phase;

        public Slide()
        {
        }

        public Slide(Vector2 offset, float period, float phase)
        {
            _offset = offset;
            _period = period;
            _phase = phase;
        }

        public override void Apply(float time, ref ObstaclePose pose)
        {
            float cycle = 2f * Mathf.PI * ((time / _period) + _phase);
            pose.Offset += _offset * ((1f - Mathf.Cos(cycle)) * 0.5f);
        }
    }
}
