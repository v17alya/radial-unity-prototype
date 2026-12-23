using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class BestProgressTests
    {
        private const float Finish = 20f;

        private readonly List<Object> _created = new List<Object>();
        private FakeDragInput _input = null!;
        private FakeContact _contact = null!;
        private BalloonFlight _flight = null!;
        private FakeProgress _progress = null!;
        private GameSession _session = null!;
        private BestProgress _best = null!;
        private LevelRun _level = null!;

        [SetUp]
        public void SetUp()
        {
            BalloonConfig config = ScriptableObject.CreateInstance<BalloonConfig>();
            LevelCatalog catalog = ScriptableObject.CreateInstance<LevelCatalog>();
            _created.Add(config);
            _created.Add(catalog);
            catalog.Set(new LevelConfig[0], new BlockConfig[0], new LevelTemplate[0], Finish, 1f);
            var root = new GameObject("Level");
            _created.Add(root);
            _progress = new FakeProgress(1);
            _level = new LevelRun(new LevelPlanner(catalog), _progress, new ObstaclePool(root.AddComponent<LevelRoot>()), new Obstacles.ObstacleField(), root.GetComponent<LevelRoot>());
            _input = new FakeDragInput();
            _contact = new FakeContact();
            _flight = new BalloonFlight(config);
            _session = new GameSession(_input, _flight, _contact, _level, new List<IRestartable> { _flight });
            _best = new BestProgress(_session, _flight, _level, _progress);
        }

        [TearDown]
        public void TearDown()
        {
            _best.Dispose();
            _session.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [Test]
        public void ALossKeepsTheHighestClimb()
        {
            _progress.LevelBest = 0.6f;
            _input.Press();
            _flight.Tick(1f);
            _contact.Touch();

            Assert.That(_best.Value, Is.EqualTo(0.6f));
        }

        [Test]
        public void AHigherLossRaisesTheBest()
        {
            _input.Press();
            _flight.Tick(2f);
            _contact.Touch();

            Assert.That(_best.Value, Is.EqualTo(_flight.Height / _level.FinishHeight).Within(1e-4f));
        }

        [Test]
        public void HomeAfterALossKeepsTheBest()
        {
            _input.Press();
            _flight.Tick(2f);
            _contact.Touch();
            float reached = _best.Value;
            _session.Tick(GameSession.NextRunDelay);

            _session.ToMenu();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(reached, Is.Positive);
            Assert.That(_best.Value, Is.EqualTo(reached));
        }

        [Test]
        public void ARunGivenUpRaisesTheBest()
        {
            _input.Press();
            _flight.Tick(2f);
            float reached = _flight.Height / _level.FinishHeight;

            _session.ToMenu();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_best.Value, Is.EqualTo(reached).Within(1e-4f));
        }

        [Test]
        public void TheNextLevelStartsFromNothing()
        {
            _progress.LevelBest = 0.6f;
            _input.Press();
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_best.Value, Is.Zero);
        }
    }
}
