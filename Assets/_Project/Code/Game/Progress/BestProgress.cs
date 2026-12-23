using System;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Progress
{
    /// <summary>
    /// Remembers how far the best attempt at the current level climbed: a loss or a run given up keeps the higher
    /// of the two, and a new level starts from nothing.
    /// </summary>
    public sealed class BestProgress : IDisposable
    {
        private readonly GameSession _session;
        private readonly BalloonFlight _flight;
        private readonly LevelRun _level;
        private readonly IPlayerProgress _progress;
        private SessionState _last;

        public BestProgress(GameSession session, BalloonFlight flight, LevelRun level, IPlayerProgress progress)
        {
            _session = session;
            _flight = flight;
            _level = level;
            _progress = progress;
            _session.StateChanged += OnSessionStateChanged;
        }

        /// <summary>
        /// From 0 to 1.
        /// </summary>
        public float Value => _progress.LevelBest;

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            SessionState last = _last;
            _last = state;
            bool isGivenUp = state == SessionState.Switching && last == SessionState.Playing;
            if ((state == SessionState.Failed || isGivenUp) && _level.FinishHeight > 0f)
            {
                float reached = Mathf.Clamp01(_flight.Height / _level.FinishHeight);
                _progress.LevelBest = Mathf.Max(_progress.LevelBest, reached);
            }
            else if (state == SessionState.Switching && last == SessionState.Won)
            {
                _progress.LevelBest = 0f;
            }
        }
    }
}
