using System;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Settings;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Audio
{
    /// <summary>
    /// Plays the game's sounds from its events. The music loops all the time, dips while pieces are being
    /// swallowed and fades out under the win jingle until the next menu. Each swallowed piece of a combo raises
    /// the swallow pitch; sounds come at most every <see cref="AudioConfig.SwallowInterval"/>. The vortex hums
    /// while it is dragged during a run. The player's volumes scale everything.
    /// </summary>
    public sealed class AudioPresenter : ITickable, IDisposable
    {
        private readonly AudioConfig _config;
        private readonly IAudioOutput _output;
        private readonly GameSession _session;
        private readonly RunScore _run;
        private readonly IDragInput _input;
        private readonly IPlayerSettings _settings;
        private readonly GamePause _pause;
        private float _music;
        private float _loop;
        private float _pitch = 1f;
        private float _sinceSwallow = float.MaxValue;
        private float _sinceSound = float.MaxValue;
        private bool _hasPending;
        private bool _isStarted;
        private SessionState _last;

        public AudioPresenter(AudioConfig config, IAudioOutput output, GameSession session, RunScore run, IDragInput input, IPlayerSettings settings, GamePause pause)
        {
            _config = config;
            _output = output;
            _session = session;
            _last = session.State;
            _run = run;
            _input = input;
            _settings = settings;
            _pause = pause;
            _session.StateChanged += OnSessionStateChanged;
            _run.Gained += OnGained;
        }

        public void Tick(float deltaTime)
        {
            if (!_isStarted)
            {
                _isStarted = true;
                Loop(AudioChannel.Music, _config.Music);
                Loop(AudioChannel.Vortex, _config.VortexLoop);
            }

            _sinceSwallow += deltaTime;
            _sinceSound += deltaTime;
            if (_sinceSwallow > _config.ComboWindow)
            {
                _pitch = 1f;
            }

            if (_hasPending && _sinceSound >= _config.SwallowInterval)
            {
                _hasPending = false;
                _sinceSound = 0f;
                PlayOnce(_config.Swallow, _pitch);
            }

            bool isCombo = _sinceSwallow <= _config.ComboWindow;
            float music = _session.State is SessionState.Won ? 0f : _config.MusicVolume * (isCombo ? _config.MusicDuck : 1f);
            float loop = _session.State == SessionState.Playing && _input.IsHeld ? _config.LoopVolume : 0f;
            // The vortex's hum fades out in a pause too, when game time stands still.
            float step = (_pause.IsPaused ? Time.unscaledDeltaTime : deltaTime) / _config.FadeTime;
            _music = Mathf.MoveTowards(_music, music, step * _config.MusicVolume);
            _loop = Mathf.MoveTowards(_loop, loop, step * _config.LoopVolume);
            _output.SetVolume(AudioChannel.Music, _music * _settings.Music);
            _output.SetVolume(AudioChannel.Vortex, _loop * _settings.Sfx);
        }

        /// <summary>
        /// The tap sound, for the settings window's controls.
        /// </summary>
        public void PlayTap()
        {
            PlayOnce(_config.Tap, 1f);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            _run.Gained -= OnGained;
        }

        private void OnGained(int points, Vector3 position)
        {
            _hasPending = true;
            _sinceSwallow = 0f;
            _pitch = Mathf.Min(_config.MaxPitch, _pitch + _config.PitchStep);
        }

        private void OnSessionStateChanged(SessionState state)
        {
            _hasPending = false;
            SessionState last = _last;
            _last = state;
            switch (state)
            {
                // The tap that closed the last run already sounded.
                case SessionState.Playing when last == SessionState.Switching:
                    break;
                case SessionState.Playing:
                case SessionState.Switching:
                    PlayOnce(_config.Tap, 1f);
                    break;
                case SessionState.Won:
                    PlayOnce(_config.Win, 1f);
                    break;
                case SessionState.Failed:
                    PlayOnce(_config.Hit, 1f);
                    PlayOnce(_config.Lose, 1f);
                    break;
            }
        }

        private void PlayOnce(AudioClip? clip, float pitch)
        {
            if (clip != null)
            {
                _output.PlayOnce(clip, _config.SfxVolume * _settings.Sfx, pitch);
            }
        }

        private void Loop(AudioChannel channel, AudioClip? clip)
        {
            if (clip != null)
            {
                _output.Loop(channel, clip);
            }
        }
    }
}
