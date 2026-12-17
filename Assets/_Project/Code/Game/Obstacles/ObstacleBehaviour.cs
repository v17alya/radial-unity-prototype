using System;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// One part of how an obstacle moves, stored with the obstacle's placement. It holds only its own settings
    /// and reads time, never the transform, so a retry replays it exactly and any number of behaviours combine.
    /// </summary>
    [Serializable]
    public abstract class ObstacleBehaviour
    {
        /// <summary>
        /// Adds this behaviour's share of the pose at <paramref name="time"/>. Add to the pose, never assign it.
        /// </summary>
        /// <param name="time">Seconds since the run started.</param>
        public abstract void Apply(float time, ref ObstaclePose pose);
    }
}
