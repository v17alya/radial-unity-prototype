using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// The vortex follows the finger's target through a critically damped spring: it catches up fast, settles
    /// without overshoot and stays stable at any frame time. Positions are relative to the balloon.
    /// </summary>
    public sealed class VortexMotion
    {
        private readonly float _rate;
        private Rect _area;
        private Vector2 _velocity;

        public VortexMotion(float rate)
        {
            _rate = rate;
        }

        public Vector2 Position { get; private set; }

        /// <summary>
        /// Where the finger wants the vortex, always inside the area.
        /// </summary>
        public Vector2 Target { get; private set; }

        public void Place(Vector2 position, Rect area)
        {
            _area = area;
            Target = Clamp(position);
            Position = Target;
            _velocity = Vector2.zero;
        }

        public void SetArea(Rect area)
        {
            _area = area;
            Target = Clamp(Target);
        }

        public void Drag(Vector2 delta)
        {
            Target = Clamp(Target + delta);
        }

        public void Tick(float deltaTime)
        {
            float decay = Mathf.Exp(-_rate * deltaTime);
            Vector2 offset = Position - Target;
            Vector2 impulse = (_velocity + (_rate * offset)) * deltaTime;
            _velocity = (_velocity - (_rate * impulse)) * decay;
            Position = Target + ((offset + impulse) * decay);
        }

        private Vector2 Clamp(Vector2 point)
        {
            return new Vector2(Mathf.Clamp(point.x, _area.xMin, _area.xMax), Mathf.Clamp(point.y, _area.yMin, _area.yMax));
        }
    }
}
