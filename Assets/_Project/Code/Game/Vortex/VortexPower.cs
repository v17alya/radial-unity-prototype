using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// How strong the vortex is, from its floor to 1. Always 1 unless the config makes a fast vortex weaken: then
    /// one swept fast loses strength quickly and, held slow, gets it back more slowly, so careful steering eats
    /// more than a fast swipe.
    /// </summary>
    public sealed class VortexPower
    {
        private readonly VortexConfig _config;

        public VortexPower(VortexConfig config)
        {
            _config = config;
            Value = 1f;
        }

        public float Value { get; private set; }

        /// <param name="speed">The vortex's speed against the balloon, world units per second.</param>
        public void Tick(float speed, float deltaTime)
        {
            if (!_config.WeakensWhenFast)
            {
                Value = 1f;
                return;
            }

            float target = Mathf.Lerp(1f, _config.MinPower, Mathf.InverseLerp(_config.FullPowerSpeed, _config.NoPowerSpeed, speed));
            float rate = target < Value ? _config.PowerDropRate : _config.PowerRecoverRate;
            Value = Mathf.MoveTowards(Value, target, rate * deltaTime);
        }

        public void Refill()
        {
            Value = 1f;
        }
    }
}
