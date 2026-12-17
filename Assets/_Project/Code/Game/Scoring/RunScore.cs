using System;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Vortex;
using UnityEngine;

namespace RadialPrototype.Game.Scoring
{
    /// <summary>
    /// The run's points: one per swallowed piece.
    /// </summary>
    public sealed class RunScore : IDisposable, IRestartable
    {
        private readonly VortexAttractor _attractor;

        public RunScore(VortexAttractor attractor)
        {
            _attractor = attractor;
            _attractor.FragmentSwallowed += OnAttractorFragmentSwallowed;
        }

        /// <summary>
        /// Raised for every point gained, with where it came from in the world.
        /// </summary>
        public event Action<int, Vector3>? Gained;

        public int Points { get; private set; }

        public void Restart()
        {
            Points = 0;
        }

        public void Dispose()
        {
            _attractor.FragmentSwallowed -= OnAttractorFragmentSwallowed;
        }

        private void OnAttractorFragmentSwallowed(Vector3 position)
        {
            Points++;
            Gained?.Invoke(1, position);
        }
    }
}
