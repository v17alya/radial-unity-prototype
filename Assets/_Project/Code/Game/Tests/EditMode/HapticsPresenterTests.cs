using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Haptics;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class HapticsPresenterTests
    {
        private const float Finish = 20f;

        private readonly List<Object> _created = new List<Object>();
        private RecordingHaptics _haptics = null!;
        private FakeDragInput _input = null!;
        private FakeContact _contact = null!;
        private RunScore _run = null!;
        private GameSession _session = null!;
        private HapticsPresenter _presenter = null!;
        private HapticsConfig _config = null!;
        private FakeSettings _settings = null!;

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
            var progress = new FakeProgress(1);
            var level = new LevelRun(new LevelPlanner(catalog), progress, new ObstaclePool(root.AddComponent<LevelRoot>()), new Obstacles.ObstacleField(), root.GetComponent<LevelRoot>());
            _input = new FakeDragInput();
            _contact = new FakeContact();
            var flight = new BalloonFlight(config);
            _run = new RunScore();
            _haptics = new RecordingHaptics();
            _config = ScriptableObject.CreateInstance<HapticsConfig>();
            _created.Add(_config);
            _session = new GameSession(_input, flight, _contact, level, new List<IRestartable> { flight, _run });
            _settings = new FakeSettings();
            _presenter = new HapticsPresenter(_session, _run, _haptics, _config, _settings);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _session.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [Test]
        public void ALaunchAndALossVibrate()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(0.02f);

            Assert.That(_haptics.Played, Is.EqualTo(new[] { HapticPattern.Tap, HapticPattern.Failure }));
        }

        [Test]
        public void ARetryAfterALossVibratesOnce()
        {
            _input.Press();
            _contact.Touch();
            _session.Tick(GameSession.NextRunDelay);
            _haptics.Played.Clear();

            _input.Press();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_haptics.Played, Is.EqualTo(new[] { HapticPattern.Tap }));
        }

        [Test]
        public void NothingVibratesWhenThePlayerTurnedItOff()
        {
            _settings.IsVibrationOn = false;

            _input.Press();
            _contact.Touch();

            Assert.That(_haptics.Played, Is.Empty);
        }

        [Test]
        public void ABurstOfSwallowedPiecesTicksOncePerInterval()
        {
            _input.Press();
            _haptics.Played.Clear();
            for (int i = 0; i < 20; i++)
            {
                _run.Add(Vector3.zero);
            }

            _presenter.Tick(0.02f);
            _run.Add(Vector3.zero);
            _presenter.Tick(0.02f);
            _presenter.Tick(_config.SwallowInterval);

            Assert.That(_haptics.Played, Is.EqualTo(new[] { HapticPattern.Tick, HapticPattern.Tick }));
        }

        private sealed class RecordingHaptics : IHaptics
        {
            public List<HapticPattern> Played { get; } = new List<HapticPattern>();

            public void Play(HapticPattern pattern)
            {
                Played.Add(pattern);
            }
        }
    }
}
