using System;
using UnityEngine;

namespace RadialPrototype.Game.Controls
{
    /// <summary>
    /// One-finger drag as gameplay reads it. The delta is measured in screen heights, so a swipe feels the same on
    /// every resolution.
    /// </summary>
    public interface IDragInput
    {
        /// <summary>
        /// Fires once when a drag starts. A second finger taking over a drag doesn't fire it.
        /// </summary>
        event Action? Pressed;

        bool IsHeld { get; }

        /// <summary>
        /// The finger's movement since the last frame, in screen heights; zero when nothing is held.
        /// </summary>
        Vector2 Delta { get; }
    }
}
