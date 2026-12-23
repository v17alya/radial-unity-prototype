using System;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Scoring
{
    /// <summary>
    /// The score of a streak: points banked by the levels won in a row plus the attempt in play. A win banks the
    /// attempt, a loss or a run given up ends the streak and the retry starts from zero; any of them may raise
    /// the best.
    /// </summary>
    public sealed class ScoreTotals : IDisposable
    {
        private readonly GameSession _session;
        private readonly RunScore _run;
        private readonly IPlayerProgress _progress;
        private int _banked;
        private SessionState _last;

        public ScoreTotals(GameSession session, RunScore run, IPlayerProgress progress)
        {
            _session = session;
            _run = run;
            _progress = progress;
            _banked = progress.Score;
            _session.StateChanged += OnSessionStateChanged;
        }

        public int Total => _banked + _run.Points;

        public int Best => Mathf.Max(_progress.Best, Total);

        /// <summary>
        /// True from a finished run that beat the best until the next launch.
        /// </summary>
        public bool IsNewBest { get; private set; }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            bool isGivenUp = state == SessionState.Switching && _last == SessionState.Playing;
            _last = state;
            if (state is SessionState.Playing or SessionState.Ready)
            {
                _banked = _progress.Score;
            }

            if (state == SessionState.Playing)
            {
                IsNewBest = false;
            }
            else if (state is SessionState.Won or SessionState.Failed || isGivenUp)
            {
                IsNewBest = Total > _progress.Best;
                _progress.Best = Best;
                _progress.Score = state == SessionState.Won ? Total : 0;
            }
        }
    }
}
