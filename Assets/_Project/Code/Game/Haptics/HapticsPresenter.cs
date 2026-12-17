using System;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// Vibrates on a launch, on a tap that closes an end screen, on a win and a loss, and while pieces are
    /// swallowed: a tick at most every <see cref="SwallowInterval"/>, since a burst swallows dozens at once.
    /// </summary>
    public sealed class HapticsPresenter : ITickable, IDisposable
    {
        public const float SwallowInterval = 0.08f;

        private readonly GameSession _session;
        private readonly RunScore _run;
        private readonly IHaptics _haptics;
        private bool _hasSwallowed;
        private float _sinceTick = SwallowInterval;

        public HapticsPresenter(GameSession session, RunScore run, IHaptics haptics)
        {
            _session = session;
            _run = run;
            _haptics = haptics;
            _session.StateChanged += OnSessionStateChanged;
            _run.Gained += OnGained;
        }

        public void Tick(float deltaTime)
        {
            _sinceTick += deltaTime;
            if (_hasSwallowed && _sinceTick >= SwallowInterval)
            {
                _hasSwallowed = false;
                _sinceTick = 0f;
                _haptics.Play(HapticPattern.Tick);
            }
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
                    _haptics.Play(HapticPattern.Tap);
                    break;
                case SessionState.Won:
                    _haptics.Play(HapticPattern.Success);
                    break;
                case SessionState.Failed:
                    _haptics.Play(HapticPattern.Failure);
                    break;
            }
        }
    }
}
