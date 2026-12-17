using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon's climb. The camera, the vortex and the level all measure from its height.
    /// </summary>
    public sealed class BalloonFlight : ITickable
    {
        private readonly BalloonConfig _config;

        public BalloonFlight(BalloonConfig config)
        {
            _config = config;
        }

        public float Height { get; private set; }

        public bool IsFlying { get; private set; }

        public void Launch()
        {
            IsFlying = true;
        }

        public void Stop()
        {
            IsFlying = false;
        }

        public void Restart()
        {
            Height = 0f;
            IsFlying = false;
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
