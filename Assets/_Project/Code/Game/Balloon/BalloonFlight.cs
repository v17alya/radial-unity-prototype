using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon's climb. The camera, the vortex and the level all measure from its height.
    /// </summary>
    public sealed class BalloonFlight : ITickable, IRestartable
    {
        private readonly BalloonConfig _config;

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
            if (IsFlying)
            {
                Height += _config.RiseSpeed * deltaTime;
            }
        }
    }
}
