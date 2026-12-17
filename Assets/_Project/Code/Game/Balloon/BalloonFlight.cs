using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon's climb. It eases up to its speed after a launch. The camera, the vortex and the level all
    /// measure from its height.
    /// </summary>
    public sealed class BalloonFlight : ITickable, IRestartable
    {
        private readonly BalloonConfig _config;
        private float _flyingFor;

        public BalloonFlight(BalloonConfig config)
        {
            _config = config;
        }

        public float Height { get; private set; }

        public bool IsFlying { get; private set; }

        /// <summary>
        /// True from the moment the balloon is hit until the run restarts.
        /// </summary>
        public bool IsPopped { get; private set; }

        public void Launch()
        {
            IsFlying = true;
            _flyingFor = 0f;
        }

        public void Stop()
        {
            IsFlying = false;
        }

        public void Pop()
        {
            IsFlying = false;
            IsPopped = true;
        }

        public void Restart()
        {
            Height = 0f;
            IsFlying = false;
            IsPopped = false;
        }

        public void Tick(float deltaTime)
        {
            if (!IsFlying)
            {
                return;
            }

            _flyingFor += deltaTime;
            float ramp = _config.LaunchRamp > 0f ? Mathf.Clamp01(_flyingFor / _config.LaunchRamp) : 1f;
            Height += _config.RiseSpeed * Mathf.SmoothStep(0f, 1f, ramp) * deltaTime;
        }
    }
}
