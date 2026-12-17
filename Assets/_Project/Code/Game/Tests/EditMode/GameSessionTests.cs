using System;
using System.Collections.Generic;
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
        private FakeDragInput _input = null!;
        private FakeContact _contact = null!;
        private CountingRestartable _restartable = null!;
        private BalloonFlight _flight = null!;
        private GameSession _session = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalloonConfig>();
            _input = new FakeDragInput();
            _contact = new FakeContact();
            _restartable = new CountingRestartable();
            _flight = new BalloonFlight(_config);
            _session = new GameSession(_input, _flight, _contact, new List<IRestartable> { _flight, _restartable });
        }

        [TearDown]
        public void TearDown()
        {
            _session.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void TheFirstTouchLaunchesTheBalloon()
        {
            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_flight.IsFlying, Is.True);
        }

        [Test]
        public void TouchesDuringTheRunChangeNothing()
        {
            _input.Press();
            int changes = 0;
            _session.StateChanged += _ => changes++;

            _input.Press();

            Assert.That(changes, Is.Zero);
        }

        [Test]
        public void AHitBeforeLaunchIsIgnored()
        {
            _contact.Touch();

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_flight.IsPopped, Is.False);
        }

        [Test]
        public void AHitPopsTheBalloonAndEndsTheRun()
        {
            _input.Press();
            _flight.Tick(1f);

            _contact.Touch();

            Assert.That(_session.State, Is.EqualTo(SessionState.Failed));
            Assert.That(_flight.IsPopped, Is.True);
            Assert.That(_flight.IsFlying, Is.False);
        }

        [Test]
        public void ATouchRightAfterThePopIsNotARetry()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.RetryDelay * 0.5f);

            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Failed));
            Assert.That(_restartable.Count, Is.Zero);
        }

        [Test]
        public void ARetryPutsEverythingBackAndLaunchesAtOnce()
        {
            _input.Press();
            _flight.Tick(2f);
            _contact.Touch();
            _session.Tick(GameSession.RetryDelay);

            _input.Press();

            Assert.That(_restartable.Count, Is.EqualTo(1));
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_flight.Height, Is.Zero);
            Assert.That(_flight.IsPopped, Is.False);
            Assert.That(_flight.IsFlying, Is.True);
        }

        private sealed class FakeDragInput : IDragInput
        {
            public event Action Pressed;

            public bool IsHeld => false;

            public Vector2 Delta => Vector2.zero;

            public void Press()
            {
                Pressed?.Invoke();
            }
        }

        private sealed class FakeContact : IBalloonContact
        {
            public event Action Hit;

            public void Touch()
            {
                Hit?.Invoke();
            }
        }

        private sealed class CountingRestartable : IRestartable
        {
            public int Count { get; private set; }

            public void Restart()
            {
                Count++;
            }
        }
    }
}
