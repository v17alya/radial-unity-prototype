using UnityEngine;

namespace RadialPrototype.Game.Debris
{
    /// <summary>
    /// One piece on its way down the vortex.
    /// </summary>
    internal struct SwallowedPiece
    {
        public Vector3 Start;
        public Quaternion Rotation;
        public Vector3 Scale;
        public float Age;
        public int Batch;
    }
}
