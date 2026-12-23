using System;
using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Session;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RadialPrototype.Game.Tests
{
    public sealed class GameSessionTests
    {
        private const float Finish = 20f;

        private BalloonConfig _config = null!;
        private LevelCatalog _catalog = null!;
        private GameObject _levelRoot = null!;
        private LevelRun _level = null!;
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
            _catalog = ScriptableObject.CreateInstance<LevelCatalog>();
            _catalog.Set(Array.Empty<LevelConfig>(), Array.Empty<BlockConfig>(), Array.Empty<LevelTemplate>(), Finish, 1f);
            _levelRoot = new GameObject("Level");
            LevelRoot root = _levelRoot.AddComponent<LevelRoot>();
            _level = new LevelRun(new LevelPlanner(_catalog), new FakeProgress(1), new ObstaclePool(root), new ObstacleField(), root);
            _session = new GameSession(_input, _flight, _contact, _level, new List<IRestartable> { _flight, _restartable });
        }

        [TearDown]
        public void TearDown()
        {
            _session.Dispose();
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_catalog);
            Object.DestroyImmediate(_levelRoot);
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
            Assert.That(_flight.IsFlying, Is.False);
        }

        [Test]
        public void AHitStopsTheBalloonAndEndsTheRun()
        {
            _input.Press();
            _flight.Tick(1f);

            _contact.Touch();

            Assert.That(_session.State, Is.EqualTo(SessionState.Failed));
            Assert.That(_flight.IsFlying, Is.False);
        }

        [Test]
        public void ATouchRightAfterThePopIsNotARetry()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay * 0.5f);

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
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_restartable.Count, Is.EqualTo(1));
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_flight.Height, Is.Zero);
            Assert.That(_flight.IsFlying, Is.True);
        }

        [Test]
        public void ReachingTheFinishWinsAndStopsTheClimb()
        {
            _input.Press();
            _flight.Tick(Finish);

            _session.Tick(0.02f);

            Assert.That(_session.State, Is.EqualTo(SessionState.Won));
            Assert.That(_flight.IsFlying, Is.False);
            Assert.That(_flight.IsFinished, Is.True);
        }

        [Test]
        public void ATouchOnAnEndScreenClosesTheScreenBeforeTheNextRun()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime * 0.5f);

            Assert.That(_session.State, Is.EqualTo(SessionState.Switching));
            Assert.That(_restartable.Count, Is.Zero);
        }

        [Test]
        public void HomeOnTheLossScreenOpensTheMenuWithoutALaunch()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay);

            _session.ToMenu();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_restartable.Count, Is.EqualTo(1));
        }

        [Test]
        public void ARestartInTheRunLaunchesTheSameLevelAgain()
        {
            _input.Press();
            _flight.Tick(2f);

            _session.RestartRun();
            Assert.That(_session.State, Is.EqualTo(SessionState.Switching));
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_restartable.Count, Is.EqualTo(1));
            Assert.That(_flight.Height, Is.Zero);
            Assert.That(_level.Number, Is.EqualTo(1));
        }

        [Test]
        public void HomeInTheRunOpensTheMenuWithoutALaunch()
        {
            _input.Press();
            _flight.Tick(2f);

            _session.ToMenu();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_flight.IsFlying, Is.False);
            Assert.That(_flight.Height, Is.Zero);
        }

        [Test]
        public void TheBalloonStopsOnTheFinish()
        {
            _input.Press();
            for (int i = 0; i < 1000; i++)
            {
                _flight.Tick(0.05f);
            }

            Assert.That(_flight.Height, Is.EqualTo(Finish));
        }

        [Test]
        public void ATouchAfterAWinShowsTheNextLevelsMenu()
        {
            _input.Press();
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_level.Number, Is.EqualTo(2));
            Assert.That(_restartable.Count, Is.EqualTo(1));
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_flight.Height, Is.Zero);
            Assert.That(_flight.IsFlying, Is.False);
        }

        [Test]
        public void ATouchOnTheNextLevelsMenuLaunches()
        {
            _input.Press();
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _session.Tick(GameSession.NextRunDelay);
            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_flight.IsFlying, Is.True);
        }

        [Test]
        public void ARetryAfterALossKeepsTheLevel()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_level.Number, Is.EqualTo(1));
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
