using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Controls
{
    /// <summary>
    /// The parts of the screen whose presses don't count as a tap anywhere. Screens add themselves here, so the input
    /// doesn't depend on them.
    /// </summary>
    public sealed class PressFilters
    {
        private readonly List<IPressFilter> _filters = new List<IPressFilter>();

        /// <summary>
        /// A window covers the game: neither presses nor drags reach it.
        /// </summary>
        public bool IsModal { get; set; }

        public void Add(IPressFilter filter)
        {
            _filters.Add(filter);
        }

        public bool Ignores(Vector2 screenPosition)
        {
            foreach (IPressFilter filter in _filters)
            {
                if (filter.Ignores(screenPosition))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
