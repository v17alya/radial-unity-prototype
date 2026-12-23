using System;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Settings;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// Vibrates on a launch, on a tap that closes an end screen, on a win and a loss, and while pieces are
    /// swallowed: a tick at most every <see cref="HapticsConfig.SwallowInterval"/>, since a burst swallows dozens at
    /// once. Silent when the player turned the vibration off.
    /// </summary>
    public sealed class HapticsPresenter : ITickable, IDisposable
    {
        private readonly GameSession _session;
        private readonly RunScore _run;
        private readonly IHaptics _haptics;
        private readonly HapticsConfig _config;
        private readonly IPlayerSettings _settings;
        private bool _hasSwallowed;
        private float _sinceTick = float.MaxValue;

        public HapticsPresenter(GameSession session, RunScore run, IHaptics haptics, HapticsConfig config, IPlayerSettings settings)
        {
            _config = config;
            _settings = settings;
            _session = session;
            _run = run;
            _haptics = haptics;
            _session.StateChanged += OnSessionStateChanged;
            _run.Gained += OnGained;
        }

        public void Tick(float deltaTime)
        {
            _sinceTick += deltaTime;
            if (_hasSwallowed && _sinceTick >= _config.SwallowInterval)
            {
                _hasSwallowed = false;
                _sinceTick = 0f;
                Play(HapticPattern.Tick);
            }
        }

        /// <summary>
        /// The tap vibration, the settings window's answer to turning the vibration on.
        /// </summary>
        public void PlayTap()
        {
            Play(HapticPattern.Tap);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            _run.Gained -= OnGained;
        }

        private void OnGained(int points, Vector3 position)
        {
            _hasSwallowed = true;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            _hasSwallowed = false;
            switch (state)
            {
                case SessionState.Playing:
                case SessionState.Switching:
                    Play(HapticPattern.Tap);
                    break;
                case SessionState.Won:
                    Play(HapticPattern.Success);
                    break;
                case SessionState.Failed:
                    Play(HapticPattern.Failure);
                    break;
            }
        }

        private void Play(HapticPattern pattern)
        {
            if (_settings.IsVibrationOn && _config.For(pattern).IsOn)
            {
                _haptics.Play(pattern);
            }
        }
    }
}
