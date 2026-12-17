using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Editor.Fracture
{
    /// <summary>
    /// The faces of one piece turned into mesh data around the piece's own centre, one submesh per material it
    /// uses.
    /// </summary>
    internal sealed class PieceMesh
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<List<int>> _trianglesByMaterial = new List<List<int>>();
        private readonly List<int> _materials = new List<int>();

        private PieceMesh()
        {
        }

        public Bounds Bounds { get; private set; }

        public int MaterialCount => _materials.Count;

        public int OnlyMaterial => _materials[0];

        /// <summary>
        /// True when every corner samples the same texture point: a flat colour from a palette texture.
        /// </summary>
        public bool HasConstantUv { get; private set; }

        public static PieceMesh Build(List<MeshSlicer.Face> faces, Vector3 center, int materialCount)
        {
            var piece = new PieceMesh();
            int[] slots = new int[materialCount];
            for (int i = 0; i < materialCount; i++)
            {
                slots[i] = -1;
            }

            bool hasBounds = false;
            var bounds = new Bounds();
            Vector2? firstUv = null;
            bool isUvConstant = true;
            foreach (MeshSlicer.Face face in faces)
            {
                if (slots[face.Material] < 0)
                {
                    slots[face.Material] = piece._materials.Count;
                    piece._materials.Add(face.Material);
                    piece._trianglesByMaterial.Add(new List<int>());
                }

                List<int> triangles = piece._trianglesByMaterial[slots[face.Material]];
                int first = piece._vertices.Count;
                foreach (MeshSlicer.Corner corner in face.Corners)
                {
                    Vector3 local = corner.Position - center;
                    piece._vertices.Add(local);
                    piece._normals.Add(corner.Normal);
                    piece._uvs.Add(corner.Uv);
                    if (hasBounds)
                    {
                        bounds.Encapsulate(local);
                    }
                    else
                    {
                        bounds = new Bounds(local, Vector3.zero);
                        hasBounds = true;
                    }

                    // Caps carry no texture point of their own, so they don't decide this.
                    if (corner.Normal != Vector3.zero && corner.Uv != Vector2.zero)
                    {
                        firstUv ??= corner.Uv;
                        isUvConstant &= (corner.Uv - firstUv.Value).sqrMagnitude < 1e-8f;
                    }
                }

                for (int i = 1; i + 1 < face.Corners.Count; i++)
                {
                    triangles.Add(first);
                    triangles.Add(first + i);
                    triangles.Add(first + i + 1);
                }
            }

            piece.Bounds = bounds;
            piece.HasConstantUv = isUvConstant;
            return piece;
        }

        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name, subMeshCount = _trianglesByMaterial.Count };
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            for (int i = 0; i < _trianglesByMaterial.Count; i++)
            {
                mesh.SetTriangles(_trianglesByMaterial[i], i);
            }

            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// The renderer's material list for a mesh with <paramref name="submeshCount"/> submeshes.
        /// </summary>
        public Material[] UsedMaterials(List<Material> materials, int submeshCount)
        {
            var used = new Material[submeshCount];
            for (int i = 0; i < submeshCount; i++)
            {
                used[i] = materials[_materials[i]];
            }

            return used;
        }
    }
}
