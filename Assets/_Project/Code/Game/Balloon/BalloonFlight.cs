using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon's climb. It eases up to its speed after a launch and slows down to stop on the finish. The
    /// camera, the vortex and the level all measure from its height.
    /// </summary>
    public sealed class BalloonFlight : ITickable, IRestartable
    {
        // The slowest the balloon gets while braking, as a share of its speed, so it still reaches the finish.
        private const float CrawlShare = 0.1f;

        private readonly BalloonConfig _config;
        private float _flyingFor;
        private float _stopHeight = float.PositiveInfinity;

        public BalloonFlight(BalloonConfig config)
        {
            _config = config;
        }

        public float Height { get; private set; }

        public bool IsFlying { get; private set; }

        /// <summary>
        /// True from the moment the balloon reaches the finish until the run restarts.
        /// </summary>
        public bool IsFinished { get; private set; }

        /// <summary>
        /// Starts the climb; it slows down near the given height and stops on it.
        /// </summary>
        public void Launch(float stopHeight = float.PositiveInfinity)
        {
            IsFlying = true;
            _flyingFor = 0f;
            _stopHeight = stopHeight;
        }

        public void Stop()
        {
            IsFlying = false;
        }

        public void Finish()
        {
            IsFlying = false;
            IsFinished = true;
        }

        public void Restart()
        {
            Height = 0f;
            IsFlying = false;
            IsFinished = false;
        }

        public void Tick(float deltaTime)
        {
            if (!IsFlying)
            {
                return;
            }

            _flyingFor += deltaTime;
            float ramp = _config.LaunchRamp > 0f ? Mathf.Clamp01(_flyingFor / _config.LaunchRamp) : 1f;
            float speed = _config.RiseSpeed * Mathf.SmoothStep(0f, 1f, ramp);
            float left = _stopHeight - Height;
            if (left < _config.BrakeDistance)
            {
                speed *= Mathf.Max(CrawlShare, left / _config.BrakeDistance);
            }

            Height = Mathf.Min(_stopHeight, Height + (speed * deltaTime));
        }
    }
}
