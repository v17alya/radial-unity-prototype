using System;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Scoring
{
    /// <summary>
    /// The score across levels: points banked by won levels plus the attempt in play. A win banks the attempt
    /// and may raise the best; a loss drops it, and the retry starts again from the banked points.
    /// </summary>
    public sealed class ScoreTotals : IDisposable
    {
        private readonly GameSession _session;
        private readonly RunScore _run;
        private readonly IPlayerProgress _progress;
        private int _banked;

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

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            if (state is SessionState.Playing or SessionState.Ready)
            {
                _banked = _progress.Score;
            }
            else if (state == SessionState.Won)
            {
                _progress.Score = Total;
                _progress.Best = Best;
            }
        }
    }
}
