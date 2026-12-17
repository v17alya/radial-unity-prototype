using System.Collections.Generic;
using RadialPrototype.Game.Levels;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Levels
{
    /// <summary>
    /// The Load and Save buttons of Block Authoring.
    /// </summary>
    [CustomEditor(typeof(BlockAuthoring))]
    public sealed class BlockAuthoringInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var authoring = (BlockAuthoring)target;
            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(authoring.Block == null))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Load Block Into Scene") && Confirm(authoring))
                    {
                        BlockAuthoringTool.Load(authoring);
                    }

                    if (GUILayout.Button("Save Scene Into Block"))
                    {
                        List<string> skipped = BlockAuthoringTool.Save(authoring);
                        if (skipped.Count > 0)
                        {
                            EditorUtility.DisplayDialog("Some obstacles were not saved", "These children are not instances of a prefab an ObstacleConfig holds:\n" + string.Join("\n", skipped), "OK");
                        }
                    }
                }
            }
        }

        private static bool Confirm(BlockAuthoring authoring)
        {
            return authoring.transform.childCount == 0 || EditorUtility.DisplayDialog("Load block", "Loading replaces the obstacles under this object. Unsaved changes are lost (Undo brings them back).", "Load", "Cancel");
        }
    }
}
