using System;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Scoring
{
    /// <summary>
    /// The attempt's points: one per swallowed piece.
    /// </summary>
    public sealed class RunScore : IRestartable
    {
        /// <summary>
        /// Raised for every point gained, with where it came from in the world.
        /// </summary>
        public event Action<int, Vector3>? Gained;

        /// <summary>
        /// Raised when a new attempt starts from zero.
        /// </summary>
        public event Action? Reset;

        public int Points { get; private set; }

        /// <summary>
        /// Counts a swallowed piece.
        /// </summary>
        public void Add(Vector3 position)
        {
            Points++;
            Gained?.Invoke(1, position);
        }

        public void Restart()
        {
            Points = 0;
            Reset?.Invoke();
        }
    }
}
