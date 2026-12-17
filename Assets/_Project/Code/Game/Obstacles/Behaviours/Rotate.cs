using System;
using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// Turns the obstacle at a steady speed.
    /// </summary>
    [Serializable]
    public sealed class Rotate : ObstacleBehaviour
    {
        [SerializeField]
        [Tooltip("Degrees per second; negative turns clockwise.")]
        private float _speed = 60f;

        [SerializeField]
        [Range(0f, 360f)]
        [Tooltip("Starting angle in degrees, so copies of one block can turn out of step.")]
        private float _phase;

        public Rotate()
        {
        }

        public Rotate(float speed, float phase)
        {
            _speed = speed;
            _phase = phase;
        }

        public override void Apply(float time, ref ObstaclePose pose)
        {
            pose.Angle += _phase + (_speed * time);
        }
    }
}
