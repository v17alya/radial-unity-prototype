using RadialPrototype.Game.Fracture;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Fracture
{
    /// <summary>
    /// Adds the bake button and the cell count to a Fracturable's Inspector.
    /// </summary>
    [CustomEditor(typeof(Fracturable))]
    public sealed class FracturableInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var fracturable = (Fracturable)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Baked pieces", fracturable.PieceCount.ToString(System.Globalization.CultureInfo.InvariantCulture));
            string prefabPath = PrefabPath(fracturable);
            using (new EditorGUI.DisabledScope(prefabPath.Length == 0))
            {
                if (GUILayout.Button("Bake Fracture"))
                {
                    FractureBaker.BakePrefab(prefabPath);
                }
            }
        }

        // The bake writes the prefab asset, so the button works on the asset or on any of its instances.
        private static string PrefabPath(Fracturable fracturable)
        {
            if (PrefabUtility.IsPartOfPrefabAsset(fracturable))
            {
                return AssetDatabase.GetAssetPath(fracturable);
            }

            return PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(fracturable) ?? string.Empty;
        }
    }
}
