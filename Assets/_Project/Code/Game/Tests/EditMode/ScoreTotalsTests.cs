using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class ScoreTotalsTests
    {
        private const float Finish = 20f;

        private readonly List<Object> _created = new List<Object>();
        private FakeDragInput _input = null!;
        private FakeContact _contact = null!;
        private BalloonFlight _flight = null!;
        private RunScore _run = null!;
        private FakeProgress _progress = null!;
        private GameSession _session = null!;
        private ScoreTotals _totals = null!;

        [SetUp]
        public void SetUp()
        {
            BalloonConfig config = Create<BalloonConfig>();
            LevelCatalog catalog = Create<LevelCatalog>();
            catalog.Set(new LevelConfig[0], new BlockConfig[0], new LevelTemplate[0], Finish, 1f);
            var root = new GameObject("Level");
            _created.Add(root);
            _progress = new FakeProgress(1) { Score = 100, Best = 120 };
            var level = new LevelRun(new LevelPlanner(catalog), _progress, new ObstaclePool(root.AddComponent<LevelRoot>()), new Obstacles.ObstacleField(), root.GetComponent<LevelRoot>());
            _input = new FakeDragInput();
            _contact = new FakeContact();
            _flight = new BalloonFlight(config);
            _run = new RunScore();
            _session = new GameSession(_input, _flight, _contact, level, new List<IRestartable> { _flight, _run });
            _totals = new ScoreTotals(_session, _run, _progress);
        }

        [TearDown]
        public void TearDown()
        {
            _totals.Dispose();
            _session.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [Test]
        public void TheTotalAddsTheAttemptToTheBankedPoints()
        {
            _input.Press();
            Swallow(5);

            Assert.That(_totals.Total, Is.EqualTo(105));
        }

        [Test]
        public void AWinBanksTheAttemptAndRaisesTheBest()
        {
            _input.Press();
            Swallow(30);
            _flight.Tick(Finish);
            _session.Tick(0.02f);

            Assert.That(_progress.Score, Is.EqualTo(130));
            Assert.That(_progress.Best, Is.EqualTo(130));
            Assert.That(_totals.Total, Is.EqualTo(130));
        }

        [Test]
        public void TheMenuAfterAWinShowsTheBankedTotal()
        {
            _input.Press();
            Swallow(30);
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _session.Tick(GameSession.NextRunDelay);

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_totals.Total, Is.EqualTo(130));
        }

        [Test]
        public void AWinAboveTheBestIsANewBestUntilTheNextLaunch()
        {
            _input.Press();
            Swallow(30);
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _session.Tick(GameSession.NextRunDelay);
            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_totals.IsNewBest, Is.True);

            _input.Press();

            Assert.That(_totals.IsNewBest, Is.False);
        }

        [Test]
        public void ALossKeepsTheBestAndTheRetryStartsFromZero()
        {
            _input.Press();
            Swallow(30);
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay);

            Assert.That(_totals.Total, Is.EqualTo(130));
            Assert.That(_progress.Best, Is.EqualTo(130));

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_progress.Score, Is.EqualTo(0));
            Assert.That(_totals.Total, Is.EqualTo(0));
        }

        [Test]
        public void ARunGivenUpKeepsTheBestAndEndsTheStreak()
        {
            _input.Press();
            Swallow(30);

            _session.RestartRun();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_progress.Best, Is.EqualTo(130));
            Assert.That(_totals.Total, Is.Zero);
        }

        private void Swallow(int pieces)
        {
            for (int i = 0; i < pieces; i++)
            {
                _run.Add(Vector3.zero);
            }
        }

        private T Create<T>()
            where T : ScriptableObject
        {
            T created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }
    }
}
