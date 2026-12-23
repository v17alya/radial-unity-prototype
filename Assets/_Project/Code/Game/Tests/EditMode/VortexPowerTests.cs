using NUnit.Framework;
using RadialPrototype.Game.Vortex;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class VortexPowerTests
    {
        private VortexConfig _config = null!;
        private VortexPower _power = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<VortexConfig>();
            _config.SetWeakensWhenFast(true);
            _power = new VortexPower(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void ByDefaultAFastVortexKeepsFullPower()
        {
            _config.SetWeakensWhenFast(false);

            Run(_config.NoPowerSpeed * 2f, 5f);

            Assert.That(_power.Value, Is.EqualTo(1f));
        }

        [Test]
        public void ASlowVortexKeepsFullPower()
        {
            Run(_config.FullPowerSpeed, 2f);

            Assert.That(_power.Value, Is.EqualTo(1f));
        }

        [Test]
        public void AFastVortexDrainsToItsFloorAndNoLower()
        {
            Run(_config.NoPowerSpeed * 2f, 5f);

            Assert.That(_power.Value, Is.EqualTo(_config.MinPower).Within(1e-5f));
        }

        [Test]
        public void PowerComesBackSlowerThanItGoes()
        {
            float drainTime = TimeToCross(_config.NoPowerSpeed, 0.5f);
            Run(_config.NoPowerSpeed, 5f);
            float recoverTime = TimeToCross(0f, 0.5f);

            Assert.That(recoverTime, Is.GreaterThan(drainTime));
            Assert.That(_power.Value, Is.GreaterThanOrEqualTo(0.5f));
        }

        private void Run(float speed, float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.02f)
            {
                _power.Tick(speed, 0.02f);
            }
        }

        private float TimeToCross(float speed, float level)
        {
            bool isFalling = _power.Value > level;
            float time = 0f;
            while (isFalling ? _power.Value > level : _power.Value < level)
            {
                _power.Tick(speed, 0.02f);
                time += 0.02f;
            }

            return time;
        }
    }
}
