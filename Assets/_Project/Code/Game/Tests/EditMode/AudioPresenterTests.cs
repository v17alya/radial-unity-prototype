using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Audio;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class AudioPresenterTests
    {
        private const float Finish = 20f;

        private readonly List<Object> _created = new List<Object>();
        private RecordingOutput _output = null!;
        private FakeDragInput _input = null!;
        private BalloonFlight _flight = null!;
        private RunScore _run = null!;
        private GameSession _session = null!;
        private AudioConfig _config = null!;
        private AudioPresenter _presenter = null!;
        private FakeSettings _settings = null!;
        private AudioClip _swallow = null!;
        private AudioClip _win = null!;
        private AudioClip _tap = null!;

        [SetUp]
        public void SetUp()
        {
            BalloonConfig balloon = Create<BalloonConfig>();
            LevelCatalog catalog = Create<LevelCatalog>();
            catalog.Set(new LevelConfig[0], new BlockConfig[0], new LevelTemplate[0], Finish, 1f);
            var root = new GameObject("Level");
            _created.Add(root);
            var level = new LevelRun(new LevelPlanner(catalog), new FakeProgress(1), new ObstaclePool(root.AddComponent<LevelRoot>()), new Obstacles.ObstacleField(), root.GetComponent<LevelRoot>());
            _input = new FakeDragInput();
            _flight = new BalloonFlight(balloon);
            _run = new RunScore();
            _session = new GameSession(_input, _flight, new FakeContact(), level, new List<IRestartable> { _flight, _run });
            _swallow = Clip("swallow");
            _win = Clip("win");
            _tap = Clip("tap");
            _config = Create<AudioConfig>();
            Assign("_swallow", _swallow);
            Assign("_win", _win);
            Assign("_tap", _tap);
            Assign("_music", Clip("music"));
            _output = new RecordingOutput();
            _settings = new FakeSettings();
            _presenter = new AudioPresenter(_config, _output, _session, _run, _input, _settings, new GamePause());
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
        public void ALaunchTaps()
        {
            _input.Press();

            Assert.That(_output.Clips, Is.EqualTo(new[] { _tap }));
        }

        [Test]
        public void ARestartTapsOnce()
        {
            _input.Press();
            _output.Clips.Clear();

            _session.RestartRun();
            _session.Tick(GameSession.SwitchTime);

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_output.Clips, Is.EqualTo(new[] { _tap }));
        }

        [Test]
        public void ALaunchFromTheMenuAfterARunTaps()
        {
            _input.Press();
            _session.ToMenu();
            _session.Tick(GameSession.SwitchTime);
            _output.Clips.Clear();

            _input.Press();

            Assert.That(_output.Clips, Is.EqualTo(new[] { _tap }));
        }

        [Test]
        public void ABurstSoundsOncePerIntervalAndRisesInPitch()
        {
            _input.Press();
            _output.Clips.Clear();
            for (int i = 0; i < 10; i++)
            {
                _run.Add(Vector3.zero);
            }

            _presenter.Tick(0.01f);
            _run.Add(Vector3.zero);
            _presenter.Tick(0.01f);
            _presenter.Tick(_config.SwallowInterval);

            Assert.That(_output.Clips, Is.EqualTo(new[] { _swallow, _swallow }));
            Assert.That(_output.Pitches[1], Is.GreaterThan(_output.Pitches[0]));
        }

        [Test]
        public void TheMusicFadesOutUnderTheWinJingle()
        {
            _presenter.Tick(1f);
            Assert.That(_output.Volumes[AudioChannel.Music], Is.EqualTo(_config.MusicVolume).Within(1e-4f));

            _input.Press();
            _flight.Tick(Finish);
            _session.Tick(0.02f);
            _presenter.Tick(1f);

            Assert.That(_output.Clips, Has.Member(_win));
            Assert.That(_output.Volumes[AudioChannel.Music], Is.EqualTo(0f));
        }

        [Test]
        public void ThePlayersVolumesScaleTheMusicAndTheSoundsApart()
        {
            _settings.Music = 0.5f;
            _settings.Sfx = 0f;

            _presenter.Tick(1f);
            _input.Press();

            Assert.That(_output.Volumes[AudioChannel.Music], Is.EqualTo(_config.MusicVolume * 0.5f).Within(1e-4f));
            Assert.That(_output.OneShotVolumes, Is.EqualTo(new[] { 0f }));
        }

        private AudioClip Clip(string name)
        {
            var clip = AudioClip.Create(name, 64, 1, 44100, false);
            _created.Add(clip);
            return clip;
        }

        private void Assign(string field, AudioClip clip)
        {
            typeof(AudioConfig).GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(_config, clip);
        }

        private T Create<T>()
            where T : ScriptableObject
        {
            T created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }

        private sealed class RecordingOutput : IAudioOutput
        {
            public List<AudioClip> Clips { get; } = new List<AudioClip>();

            public List<float> Pitches { get; } = new List<float>();

            public List<float> OneShotVolumes { get; } = new List<float>();

            public Dictionary<AudioChannel, float> Volumes { get; } = new Dictionary<AudioChannel, float>();

            public void PlayOnce(AudioClip clip, float volume, float pitch)
            {
                Clips.Add(clip);
                Pitches.Add(pitch);
                OneShotVolumes.Add(volume);
            }

            public void Loop(AudioChannel channel, AudioClip clip)
            {
            }

            public void SetVolume(AudioChannel channel, float volume)
            {
                Volumes[channel] = volume;
            }
        }
    }
}
