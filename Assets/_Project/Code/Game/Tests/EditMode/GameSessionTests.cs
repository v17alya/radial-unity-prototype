using System;
using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Session;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RadialPrototype.Game.Tests
{
    public sealed class GameSessionTests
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
        public void TheFirstTouchLaunchesTheBalloon()
        {
            var input = new FakeDragInput();
            var flight = new BalloonFlight(_config);
            using var session = new GameSession(input, flight);

            input.Press();

            Assert.That(session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(flight.IsFlying, Is.True);
        }

        [Test]
        public void TouchesDuringTheRunChangeNothing()
        {
            var input = new FakeDragInput();
            var flight = new BalloonFlight(_config);
            using var session = new GameSession(input, flight);
            input.Press();
            int changes = 0;
            session.StateChanged += _ => changes++;

            input.Press();

            Assert.That(changes, Is.Zero);
        }

        private sealed class FakeDragInput : IDragInput
        {
            public event Action? Pressed;

            public bool IsHeld => false;

            public Vector2 Delta => Vector2.zero;

            public void Press()
            {
                Pressed?.Invoke();
            }
        }
    }
}
