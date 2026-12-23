using System;
using System.Collections.Generic;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Playfield;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RadialPrototype.Editor.Fracture
{
    /// <summary>
    /// Cuts a Fracturable's models into pieces on a square grid seen from the camera and saves them as child
    /// objects with their own meshes and box colliders. Pieces that came out as plain boxes share one mesh; the
    /// rest keep the model's own edges. The models' own colliders go: the pieces are the obstacle's colliders.
    /// </summary>
    public static class FractureBaker
    {
        private const string PiecesName = "Pieces";
        private const string MeshFolder = "Assets/_Project/Content/Art/Models/Fracture";
        private const float Tolerance = 1e-3f;

        public static int BakePrefab(string prefabPath)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                if (!root.TryGetComponent(out Fracturable fracturable))
                {
                    return 0;
                }

                int pieces = Bake(fracturable, $"{MeshFolder}/{root.name}.asset");
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return pieces;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <param name="meshAssetPath">Where the pieces' meshes are saved; a previous bake there is replaced.</param>
        /// <returns>The number of pieces baked.</returns>
        public static int Bake(Fracturable fracturable, string meshAssetPath)
        {
            Transform root = fracturable.transform;
            Transform old = root.Find(PiecesName);
            if (old != null)
            {
                Object.DestroyImmediate(old.gameObject);
            }

            var materials = new List<Material>();
            var parts = new List<List<MeshSlicer.Face>>();
            var wholeRenderers = new List<Renderer>();
            var bounds = new Bounds();
            bool hasBounds = false;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null || !filter.TryGetComponent(out MeshRenderer renderer))
                {
                    continue;
                }

                var materialOfSubmesh = new List<int>();
                foreach (Material material in renderer.sharedMaterials)
                {
                    int index = materials.IndexOf(material);
                    if (index < 0)
                    {
                        materials.Add(material);
                        index = materials.Count - 1;
                    }

                    materialOfSubmesh.Add(index);
                }

                Matrix4x4 toRoot = root.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                List<MeshSlicer.Face> faces = MeshSlicer.FacesOf(filter.sharedMesh, toRoot, materialOfSubmesh);
                foreach (MeshSlicer.Face face in faces)
                {
                    foreach (MeshSlicer.Corner corner in face.Corners)
                    {
                        if (hasBounds)
                        {
                            bounds.Encapsulate(corner.Position);
                        }
                        else
                        {
                            bounds = new Bounds(corner.Position, Vector3.zero);
                            hasBounds = true;
                        }
                    }
                }

                parts.Add(faces);
                wholeRenderers.Add(renderer);
                foreach (Collider collider in filter.GetComponents<Collider>())
                {
                    Object.DestroyImmediate(collider, true);
                }
            }

            if (!hasBounds)
            {
                Debug.LogWarning($"{fracturable.name}: no model under the Fracturable to bake.", fracturable);
                return 0;
            }

            float cell = fracturable.CellSizeToBake;
            int columns = Mathf.Max(1, Mathf.CeilToInt((bounds.size.x / cell) - Tolerance));
            int rows = Mathf.Max(1, Mathf.CeilToInt((bounds.size.y / cell) - Tolerance));
            var origin = new Vector2(bounds.center.x - (columns * cell * 0.5f), bounds.center.y - (rows * cell * 0.5f));

            Transform piecesRoot = new GameObject(PiecesName).transform;
            piecesRoot.SetParent(root, false);
            piecesRoot.gameObject.layer = GameLayers.Obstacle;
            var meshes = new List<Mesh>();
            var boxes = new Dictionary<Vector3Int, Mesh>();
            var filters = new List<MeshFilter>();
            var renderers = new List<MeshRenderer>();
            var colliders = new List<Collider>();
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var min = new Vector2(origin.x + (column * cell), origin.y + (row * cell));
                    var max = new Vector2(min.x + cell, min.y + cell);
                    var faces = new List<MeshSlicer.Face>();
                    foreach (List<MeshSlicer.Face> part in parts)
                    {
                        faces.AddRange(MeshSlicer.Cut(part, min, max));
                    }

                    if (MeshSlicer.Volume(faces) < cell * cell * Tolerance)
                    {
                        continue;
                    }

                    var center = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f, 0f);
                    var piece = PieceMesh.Build(faces, center, materials.Count);
                    Mesh mesh = IsBox(piece, faces, cell, materials) ? SharedBox(boxes, meshes, piece.Bounds) : Keep(meshes, piece.ToMesh($"{root.name}_{row}_{column}"));
                    var go = new GameObject($"Piece_{row}_{column}");
                    go.layer = GameLayers.Obstacle;
                    go.transform.SetParent(piecesRoot, false);
                    go.transform.localPosition = center;
                    MeshFilter filter = go.AddComponent<MeshFilter>();
                    filter.sharedMesh = mesh;
                    MeshRenderer renderer = go.AddComponent<MeshRenderer>();
                    renderer.sharedMaterials = piece.UsedMaterials(materials, mesh.subMeshCount);
                    renderer.enabled = false;
                    BoxCollider box = go.AddComponent<BoxCollider>();
                    box.center = piece.Bounds.center;
                    box.size = piece.Bounds.size;
                    filters.Add(filter);
                    renderers.Add(renderer);
                    colliders.Add(box);
                }
            }

            SaveMeshes(meshes, meshAssetPath);
            Undo.RecordObject(fracturable, "Bake Fracture");
            fracturable.SetBakedPieces(wholeRenderers.ToArray(), filters.ToArray(), renderers.ToArray(), colliders.ToArray(), cell);
            EditorUtility.SetDirty(fracturable);
            return filters.Count;
        }

        [MenuItem(MenuPaths.Root + "Bake Fracture of Selected Prefabs")]
        private static void BakeSelected()
        {
            foreach (string guid in Selection.assetGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".prefab", StringComparison.Ordinal))
                {
                    BakePrefab(path);
                }
            }
        }

        // A piece is a plain box when it fills its bounds, and its surface carries one material whose look does
        // not depend on where on the model the piece was cut.
        private static bool IsBox(PieceMesh piece, List<MeshSlicer.Face> faces, float cell, List<Material> materials)
        {
            Vector3 size = piece.Bounds.size;
            if (Mathf.Abs(size.x - cell) > Tolerance || Mathf.Abs(size.y - cell) > Tolerance || piece.MaterialCount != 1)
            {
                return false;
            }

            float volume = MeshSlicer.Volume(faces);
            if (Mathf.Abs(volume - (size.x * size.y * size.z)) > size.x * size.y * size.z * Tolerance)
            {
                return false;
            }

            Material material = materials[piece.OnlyMaterial];
            return piece.HasConstantUv || material.mainTexture == null;
        }

        private static Mesh SharedBox(Dictionary<Vector3Int, Mesh> boxes, List<Mesh> meshes, Bounds bounds)
        {
            var key = Vector3Int.RoundToInt(new Vector3(bounds.size.x, bounds.size.z, bounds.center.z) * 1000f);
            if (!boxes.TryGetValue(key, out Mesh mesh))
            {
                mesh = Keep(meshes, BoxMesh(bounds, $"Box_{boxes.Count}"));
                boxes.Add(key, mesh);
            }

            return mesh;
        }

        private static Mesh Keep(List<Mesh> meshes, Mesh mesh)
        {
            meshes.Add(mesh);
            return mesh;
        }

        private static Mesh BoxMesh(Bounds bounds, string name)
        {
            Vector3 e = bounds.extents;
            Vector3 c = bounds.center;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            Vector3[] axes = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (Vector3 n in axes)
            {
                Vector3 u = Mathf.Abs(n.y) > 0.5f ? Vector3.forward : Vector3.up;
                var v = Vector3.Cross(n, u);
                int first = vertices.Count;
                Vector3 faceCenter = c + Vector3.Scale(n, e);
                var du = Vector3.Scale(u, e);
                var dv = Vector3.Scale(v, e);
                vertices.Add(faceCenter - du - dv);
                vertices.Add(faceCenter + du - dv);
                vertices.Add(faceCenter + du + dv);
                vertices.Add(faceCenter - du + dv);
                for (int i = 0; i < 4; i++)
                {
                    normals.Add(n);
                }

                // Clockwise seen from outside, the way Unity draws front faces.
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void SaveMeshes(List<Mesh> meshes, string path)
        {
            string folder = System.IO.Path.GetDirectoryName(path)!.Replace('\\', '/');
            CreateFolder(folder);
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(meshes[0], path);
            for (int i = 1; i < meshes.Count; i++)
            {
                AssetDatabase.AddObjectToAsset(meshes[i], path);
            }

            AssetDatabase.SaveAssets();
        }

        private static void CreateFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(folder)!.Replace('\\', '/');
            CreateFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(folder));
        }
    }
}
