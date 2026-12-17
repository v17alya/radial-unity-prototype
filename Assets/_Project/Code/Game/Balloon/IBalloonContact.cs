using System;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// Tells when something solid touches the balloon.
    /// </summary>
    public interface IBalloonContact
    {
        /// <summary>
        /// Fires on the physics step an obstacle first touches the balloon.
        /// </summary>
        event Action? Hit;
    }
}
