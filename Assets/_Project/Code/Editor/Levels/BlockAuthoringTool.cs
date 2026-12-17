using System.Collections.Generic;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Levels
{
    /// <summary>
    /// Moves a block between its asset and a scene: Load puts its obstacles under the authoring object as prefab
    /// instances, Save writes the children back. An obstacle's kind is the ObstacleConfig that holds its prefab.
    /// </summary>
    public static class BlockAuthoringTool
    {
        public static void Load(BlockAuthoring authoring)
        {
            BlockConfig block = authoring.Block;
            Transform root = authoring.transform;
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Undo.DestroyObjectImmediate(root.GetChild(i).gameObject);
            }

            foreach (ObstaclePlacement placement in block.Placements)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(placement.Obstacle.Prefab.gameObject, root);
                Undo.RegisterCreatedObjectUndo(instance, "Load Block");
                instance.transform.SetLocalPositionAndRotation(placement.Position, Quaternion.Euler(0f, 0f, placement.Angle));
                var obstacle = new SerializedObject(instance.GetComponent<Obstacle>());
                SerializedProperty behaviours = obstacle.FindProperty("_behaviours");
                behaviours.arraySize = placement.Behaviours.Count;
                for (int i = 0; i < placement.Behaviours.Count; i++)
                {
                    behaviours.GetArrayElementAtIndex(i).managedReferenceValue = Copy(placement.Behaviours[i]);
                }

                obstacle.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>
        /// Writes the authoring object's obstacles into its block.
        /// </summary>
        /// <returns>The names of children it skipped: no prefab, or a prefab no ObstacleConfig holds.</returns>
        public static List<string> Save(BlockAuthoring authoring)
        {
            BlockConfig block = authoring.Block;
            Dictionary<GameObject, ObstacleConfig> kinds = Kinds();
            var placements = new List<ObstaclePlacement>();
            var skipped = new List<string>();
            foreach (Transform child in authoring.transform)
            {
                GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(child.gameObject);
                if (!child.TryGetComponent(out Obstacle obstacle) || source == null || !kinds.TryGetValue(source, out ObstacleConfig kind))
                {
                    skipped.Add(child.name);
                    continue;
                }

                var behaviours = new List<ObstacleBehaviour>();
                foreach (ObstacleBehaviour behaviour in obstacle.Behaviours)
                {
                    if (behaviour != null)
                    {
                        behaviours.Add(Copy(behaviour));
                    }
                }

                Vector3 position = child.localPosition;
                float angle = Mathf.DeltaAngle(0f, child.localEulerAngles.z);
                placements.Add(new ObstaclePlacement(kind, new Vector2(position.x, position.y), angle, behaviours));
            }

            Undo.RecordObject(block, "Save Block");
            block.SetPlacements(placements);
            EditorUtility.SetDirty(block);
            AssetDatabase.SaveAssetIfDirty(block);
            return skipped;
        }

        // A behaviour is copied whenever it crosses between the asset and the scene, so editing one never
        // changes the other through a shared reference.
        private static ObstacleBehaviour Copy(ObstacleBehaviour behaviour)
        {
            return (ObstacleBehaviour)JsonUtility.FromJson(JsonUtility.ToJson(behaviour), behaviour.GetType());
        }

        private static Dictionary<GameObject, ObstacleConfig> Kinds()
        {
            var kinds = new Dictionary<GameObject, ObstacleConfig>();
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(ObstacleConfig)}"))
            {
                ObstacleConfig kind = AssetDatabase.LoadAssetAtPath<ObstacleConfig>(AssetDatabase.GUIDToAssetPath(guid));
                if (kind != null && kind.Prefab != null)
                {
                    kinds[kind.Prefab.gameObject] = kind;
                }
            }

            return kinds;
        }
    }
}
