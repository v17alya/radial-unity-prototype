using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// What an obstacle's behaviours add up to this moment, on top of where it was placed: a shift on the play
    /// plane and a turn around the camera's axis. Each behaviour adds its share, so they combine in any order.
    /// </summary>
    public struct ObstaclePose
    {
        public Vector2 Offset;

        /// <summary>
        /// Degrees around the play plane's normal; positive turns counter-clockwise.
        /// </summary>
        public float Angle;
    }
}
