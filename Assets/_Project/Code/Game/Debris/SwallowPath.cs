using UnityEngine;

namespace RadialPrototype.Game.Debris
{
    /// <summary>
    /// The path of a swallowed piece down the vortex's funnel: it circles the centre faster and faster, slides
    /// down the funnel's wall and shrinks to nothing at the bottom. A pure function of progress, so every piece
    /// follows it the same way.
    /// </summary>
    public static class SwallowPath
    {
        // Keeps a piece a hair in front of the wall it slides along, so the wall never cuts through it.
        private const float WallClearance = 0.05f;

        /// <param name="start">Where the piece began, relative to the vortex centre.</param>
        /// <param name="progress">0 when swallowed, 1 when gone.</param>
        /// <returns>The piece's offset from the vortex centre.</returns>
        public static Vector3 Offset(Vector3 start, float progress, float turns, float funnelRadius, float funnelDepth)
        {
            float t = Mathf.Clamp01(progress);
            float pull = t * t;
            float angle = turns * 2f * Mathf.PI * pull;
            float sin = Mathf.Sin(angle);
            float cos = Mathf.Cos(angle);
            float radiusScale = 1f - pull;
            var flat = new Vector2(((start.x * cos) - (start.y * sin)) * radiusScale, ((start.x * sin) + (start.y * cos)) * radiusScale);
            float wall = Mathf.Max(0f, WallDepth(flat.magnitude, funnelRadius, funnelDepth) - (WallClearance * radiusScale));
            return new Vector3(flat.x, flat.y, Mathf.Lerp(start.z, wall, Mathf.Clamp01(t * 4f)));
        }

        /// <summary>
        /// How deep the funnel's wall is at a distance from its axis: flat at the rim, steep near the centre.
        /// </summary>
        public static float WallDepth(float radius, float funnelRadius, float funnelDepth)
        {
            float open = 1f - Mathf.Clamp01(radius / funnelRadius);
            return funnelDepth * open * open;
        }

        /// <returns>The piece's size as a share of its own.</returns>
        public static float Scale(float progress)
        {
            float t = Mathf.Clamp01(progress);
            return 1f - (t * t * t);
        }

        /// <returns>How far the piece has turned about its own axis, in degrees.</returns>
        public static float Spin(float progress, float turns)
        {
            float t = Mathf.Clamp01(progress);
            return 360f * turns * t * t;
        }
    }
}
