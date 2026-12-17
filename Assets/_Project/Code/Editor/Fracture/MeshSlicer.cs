using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Editor.Fracture
{
    /// <summary>
    /// Cuts closed meshes by axis-aligned planes and closes every cut with a cap, so a piece looks solid from any
    /// side. A piece is what lies inside one grid cell on the play plane, across the model's whole depth.
    /// </summary>
    public static class MeshSlicer
    {
        private const float OnPlane = 1e-5f;
        private const float KeyScale = 1e4f;

        /// <summary>
        /// The faces of a mesh, one triangle each, with the given material index per submesh.
        /// </summary>
        public static List<Face> FacesOf(Mesh mesh, Matrix4x4 toSpace, IReadOnlyList<int> materialOfSubmesh)
        {
            Vector3[] positions = mesh.vertices;
            Vector3[] normals = mesh.normals;
            Vector2[] uvs = mesh.uv;
            var faces = new List<Face>();
            for (int submesh = 0; submesh < mesh.subMeshCount; submesh++)
            {
                int[] triangles = mesh.GetTriangles(submesh);
                for (int i = 0; i + 2 < triangles.Length; i += 3)
                {
                    var corners = new List<Corner>(3);
                    for (int k = 0; k < 3; k++)
                    {
                        int index = triangles[i + k];
                        Vector3 normal = normals.Length > index ? toSpace.MultiplyVector(normals[index]).normalized : Vector3.zero;
                        Vector2 uv = uvs.Length > index ? uvs[index] : Vector2.zero;
                        corners.Add(new Corner(toSpace.MultiplyPoint3x4(positions[index]), normal, uv));
                    }

                    faces.Add(new Face(corners, materialOfSubmesh[submesh]));
                }
            }

            return faces;
        }

        /// <summary>
        /// The part of a closed mesh inside the box <paramref name="min"/>..<paramref name="max"/> on x and y.
        /// </summary>
        public static List<Face> Cut(List<Face> faces, Vector2 min, Vector2 max)
        {
            List<Face> result = faces;
            result = Clip(result, Vector3.right, min.x);
            result = Clip(result, Vector3.left, -max.x);
            result = Clip(result, Vector3.up, min.y);
            result = Clip(result, Vector3.down, -max.y);
            return result;
        }

        /// <summary>
        /// Keeps the part of a closed mesh where dot(normal, p) is at least <paramref name="offset"/> and caps the
        /// cut. The result is closed again, so it can be cut by the next plane.
        /// </summary>
        public static List<Face> Clip(List<Face> faces, Vector3 normal, float offset)
        {
            var kept = new List<Face>(faces.Count);
            var cutEdges = new List<(Corner From, Corner To, int Material)>();
            var flushEdges = new HashSet<(Vector3Int, Vector3Int)>();
            foreach (Face face in faces)
            {
                if (IsFlush(face, normal, offset))
                {
                    // A face lying in the plane already closes the cut where it faces outwards; facing inwards,
                    // the solid is on the other side.
                    if (Vector3.Dot(FaceNormal(face), normal) < 0f)
                    {
                        kept.Add(face);
                        AddFlushEdges(face, flushEdges);
                    }

                    continue;
                }

                List<Corner> clipped = ClipPolygon(face.Corners, normal, offset);
                if (clipped.Count < 3)
                {
                    continue;
                }

                kept.Add(new Face(clipped, face.Material));
                for (int i = 0; i < clipped.Count; i++)
                {
                    Corner from = clipped[i];
                    Corner to = clipped[(i + 1) % clipped.Count];
                    if (IsOn(from.Position, normal, offset) && IsOn(to.Position, normal, offset))
                    {
                        cutEdges.Add((from, to, face.Material));
                    }
                }
            }

            cutEdges.RemoveAll(edge => flushEdges.Contains((Key(edge.To.Position), Key(edge.From.Position))));
            AddCaps(kept, cutEdges, -normal);
            return kept;
        }

        /// <summary>
        /// The volume a closed set of faces encloses, by the divergence theorem.
        /// </summary>
        public static float Volume(List<Face> faces)
        {
            float volume = 0f;
            foreach (Face face in faces)
            {
                Vector3 a = face.Corners[0].Position;
                for (int i = 1; i + 1 < face.Corners.Count; i++)
                {
                    // Unity's front faces wind clockwise in a left-handed space, so the outward normal is (b - a) x (c - a).
                    volume += Vector3.Dot(a, Vector3.Cross(face.Corners[i].Position, face.Corners[i + 1].Position)) / 6f;
                }
            }

            return volume;
        }

        private static List<Corner> ClipPolygon(List<Corner> polygon, Vector3 normal, float offset)
        {
            var output = new List<Corner>(polygon.Count + 2);
            for (int i = 0; i < polygon.Count; i++)
            {
                Corner current = polygon[i];
                Corner next = polygon[(i + 1) % polygon.Count];
                float currentDistance = Vector3.Dot(normal, current.Position) - offset;
                float nextDistance = Vector3.Dot(normal, next.Position) - offset;
                bool isCurrentIn = currentDistance >= -OnPlane;
                bool isNextIn = nextDistance >= -OnPlane;
                if (isCurrentIn)
                {
                    output.Add(current);
                }

                if (isCurrentIn != isNextIn && Mathf.Abs(currentDistance) > OnPlane && Mathf.Abs(nextDistance) > OnPlane)
                {
                    output.Add(Intersect(current, next, normal, offset));
                }
            }

            return output;
        }

        // The point is worked out from the edge's ends in a fixed order, so the two faces that share the edge get
        // the very same point and the cap's edges join up exactly.
        private static Corner Intersect(Corner a, Corner b, Vector3 normal, float offset)
        {
            if (IsBefore(b.Position, a.Position))
            {
                (a, b) = (b, a);
            }

            float distanceA = Vector3.Dot(normal, a.Position) - offset;
            float distanceB = Vector3.Dot(normal, b.Position) - offset;
            float t = distanceA / (distanceA - distanceB);
            var position = Vector3.Lerp(a.Position, b.Position, t);
            position -= normal * (Vector3.Dot(normal, position) - offset);
            return new Corner(position, Vector3.Lerp(a.Normal, b.Normal, t).normalized, Vector2.Lerp(a.Uv, b.Uv, t));
        }

        private static void AddCaps(List<Face> kept, List<(Corner From, Corner To, int Material)> edges, Vector3 outward)
        {
            var byStart = new Dictionary<Vector3Int, List<int>>();
            for (int i = 0; i < edges.Count; i++)
            {
                Vector3Int key = Key(edges[i].From.Position);
                if (!byStart.TryGetValue(key, out List<int> list))
                {
                    list = new List<int>();
                    byStart.Add(key, list);
                }

                list.Add(i);
            }

            bool[] isUsed = new bool[edges.Count];
            for (int first = 0; first < edges.Count; first++)
            {
                if (isUsed[first])
                {
                    continue;
                }

                var loop = new List<Vector3>();
                int current = first;
                while (current >= 0 && !isUsed[current])
                {
                    isUsed[current] = true;
                    loop.Add(edges[current].From.Position);
                    current = NextEdge(byStart, isUsed, Key(edges[current].To.Position));
                }

                if (loop.Count >= 3)
                {
                    // The faces walk the cut one way; the cap walks it the other way to face outwards.
                    loop.Reverse();
                    AddCap(kept, loop, outward, edges[first].Material);
                }
            }
        }

        private static int NextEdge(Dictionary<Vector3Int, List<int>> byStart, bool[] isUsed, Vector3Int key)
        {
            if (byStart.TryGetValue(key, out List<int> list))
            {
                foreach (int index in list)
                {
                    if (!isUsed[index])
                    {
                        return index;
                    }
                }
            }

            return -1;
        }

        private static void AddCap(List<Face> kept, List<Vector3> loop, Vector3 outward, int material)
        {
            Vector3 u = Vector3.Cross(outward, Mathf.Abs(outward.z) < 0.9f ? Vector3.forward : Vector3.up).normalized;
            var v = Vector3.Cross(outward, u);
            var flat = new List<Vector2>(loop.Count);
            foreach (Vector3 point in loop)
            {
                flat.Add(new Vector2(Vector3.Dot(point, u), Vector3.Dot(point, v)));
            }

            foreach ((int a, int b, int c) in Triangulate(flat))
            {
                var corners = new List<Corner>
                {
                    new Corner(loop[a], outward, Vector2.zero),
                    new Corner(loop[b], outward, Vector2.zero),
                    new Corner(loop[c], outward, Vector2.zero),
                };
                kept.Add(new Face(corners, material));
            }
        }

        // Ear clipping that keeps the loop's own winding, whichever way it turns.
        private static List<(int, int, int)> Triangulate(List<Vector2> polygon)
        {
            var triangles = new List<(int, int, int)>();
            var indices = new List<int>();
            for (int i = 0; i < polygon.Count; i++)
            {
                indices.Add(i);
            }

            float winding = Mathf.Sign(SignedArea(polygon));
            int guard = polygon.Count * polygon.Count;
            while (indices.Count > 3 && guard-- > 0)
            {
                for (int i = 0; i < indices.Count; i++)
                {
                    int previous = indices[(i + indices.Count - 1) % indices.Count];
                    int current = indices[i];
                    int next = indices[(i + 1) % indices.Count];
                    if (IsEar(polygon, indices, previous, current, next, winding))
                    {
                        triangles.Add((previous, current, next));
                        indices.RemoveAt(i);
                        break;
                    }
                }
            }

            if (indices.Count == 3)
            {
                triangles.Add((indices[0], indices[1], indices[2]));
            }

            return triangles;
        }

        private static bool IsEar(List<Vector2> polygon, List<int> indices, int previous, int current, int next, float winding)
        {
            Vector2 a = polygon[previous];
            Vector2 b = polygon[current];
            Vector2 c = polygon[next];
            if (Cross(b - a, c - b) * winding <= 0f)
            {
                return false;
            }

            foreach (int index in indices)
            {
                if (index != previous && index != current && index != next && IsInTriangle(polygon[index], a, b, c, winding))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsInTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c, float winding)
        {
            return Cross(b - a, point - a) * winding > 0f && Cross(c - b, point - b) * winding > 0f && Cross(a - c, point - c) * winding > 0f;
        }

        private static float SignedArea(List<Vector2> polygon)
        {
            float area = 0f;
            for (int i = 0; i < polygon.Count; i++)
            {
                area += Cross(polygon[i], polygon[(i + 1) % polygon.Count]);
            }

            return area * 0.5f;
        }

        private static float Cross(Vector2 a, Vector2 b)
        {
            return (a.x * b.y) - (a.y * b.x);
        }

        private static bool IsFlush(Face face, Vector3 normal, float offset)
        {
            foreach (Corner corner in face.Corners)
            {
                if (!IsOn(corner.Position, normal, offset))
                {
                    return false;
                }
            }

            return true;
        }

        private static void AddFlushEdges(Face face, HashSet<(Vector3Int, Vector3Int)> edges)
        {
            for (int i = 0; i < face.Corners.Count; i++)
            {
                Vector3Int from = Key(face.Corners[i].Position);
                Vector3Int to = Key(face.Corners[(i + 1) % face.Corners.Count].Position);

                // An edge between two flush triangles is inside the flush face: only its outline closes the cut.
                if (!edges.Remove((to, from)))
                {
                    edges.Add((from, to));
                }
            }
        }

        private static Vector3 FaceNormal(Face face)
        {
            Vector3 a = face.Corners[0].Position;
            return Vector3.Cross(face.Corners[1].Position - a, face.Corners[2].Position - a);
        }

        private static bool IsOn(Vector3 point, Vector3 normal, float offset)
        {
            return Mathf.Abs(Vector3.Dot(normal, point) - offset) <= OnPlane;
        }

        private static bool IsBefore(Vector3 a, Vector3 b)
        {
            if (a.x != b.x)
            {
                return a.x < b.x;
            }

            return a.y != b.y ? a.y < b.y : a.z < b.z;
        }

        private static Vector3Int Key(Vector3 point)
        {
            return new Vector3Int(Mathf.RoundToInt(point.x * KeyScale), Mathf.RoundToInt(point.y * KeyScale), Mathf.RoundToInt(point.z * KeyScale));
        }

        /// <summary>
        /// One corner of a face: where it is and how it is shaded.
        /// </summary>
        public struct Corner
        {
            public Vector3 Position;
            public Vector3 Normal;
            public Vector2 Uv;

            public Corner(Vector3 position, Vector3 normal, Vector2 uv)
            {
                Position = position;
                Normal = normal;
                Uv = uv;
            }
        }

        /// <summary>
        /// A convex polygon of a mesh, in the winding Unity draws as front-facing.
        /// </summary>
        public sealed class Face
        {
            public Face(List<Corner> corners, int material)
            {
                Corners = corners;
                Material = material;
            }

            public List<Corner> Corners { get; }

            /// <summary>
            /// Index into the obstacle's material list; caps take the material of the faces they close.
            /// </summary>
            public int Material { get; }
        }
    }
}
