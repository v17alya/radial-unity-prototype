using UnityEngine;

namespace RadialPrototype.Game.Debris
{
    /// <summary>
    /// Swallowed pieces that share a mesh, a submesh and a material, drawn in one call.
    /// </summary>
    internal sealed class DebrisBatch
    {
        public DebrisBatch(Mesh mesh, int submesh, Material material)
        {
            Mesh = mesh;
            Submesh = submesh;
            Material = material;
        }

        public Mesh Mesh { get; }

        public int Submesh { get; }

        public Material Material { get; }

        /// <summary>
        /// This frame's pieces, then this frame's write position, in the shared matrix array.
        /// </summary>
        public int Start { get; set; }

        public int Count { get; set; }
    }
}
