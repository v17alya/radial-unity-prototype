using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class BalloonFlightTests
    {
        private BalloonConfig _config = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalloonConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void TheBalloonWaitsUntilLaunched()
        {
            var flight = new BalloonFlight(_config);

            flight.Tick(1f);

            Assert.That(flight.Height, Is.Zero);
        }

        [Test]
        public void TheBalloonStartsSlowerThanItsRiseSpeed()
        {
            var flight = new BalloonFlight(_config);
            flight.Launch();

            flight.Tick(0.1f);

            Assert.That(flight.Height, Is.GreaterThan(0f));
            Assert.That(flight.Height, Is.LessThan(_config.RiseSpeed * 0.1f * 0.5f));
        }

        [Test]
        public void AfterTheRampTheBalloonClimbsAtItsRiseSpeed()
        {
            var flight = new BalloonFlight(_config);
            flight.Launch();
            flight.Tick(_config.LaunchRamp);
            float before = flight.Height;

            flight.Tick(0.5f);

            Assert.That(flight.Height - before, Is.EqualTo(_config.RiseSpeed * 0.5f).Within(1e-5f));
        }

        [Test]
        public void RestartReturnsToTheGround()
        {
            var flight = new BalloonFlight(_config);
            flight.Launch();
            flight.Tick(1f);

            flight.Restart();

            Assert.That(flight.Height, Is.Zero);
            Assert.That(flight.IsFlying, Is.False);
        }

        [Test]
        public void TheBalloonSlowsDownNearItsStopHeight()
        {
            var flight = new BalloonFlight(_config);
            flight.Launch(_config.BrakeDistance * 0.5f);
            flight.Tick(_config.LaunchRamp);
            float before = flight.Height;

            flight.Tick(0.01f);

            Assert.That((flight.Height - before) / 0.01f, Is.LessThan(_config.RiseSpeed));
            Assert.That(flight.Height, Is.LessThanOrEqualTo(_config.BrakeDistance * 0.5f));
        }
    }
}
