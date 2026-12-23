using System;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RadialPrototype.Editor.Builds
{
    /// <summary>
    /// Builds a Build Profile asset to <c>Builds/&lt;Platform&gt;/&lt;profile&gt;/</c>.
    /// </summary>
    public static class ProfileBuilds
    {
        public const string ProfilesFolder = "Assets/_Project/Content/Configs/Editor/BuildProfiles/";
        private const string MenuRoot = MenuPaths.Root + "Build/";

        [MenuItem(MenuRoot + "Web Release")]
        public static void BuildWebRelease()
        {
            BuildReport report = Build("Web_Release");
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        public static BuildReport Build(string profileName)
        {
            BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(ProfilesFolder + profileName + ".asset");
            if (profile == null)
            {
                throw new ArgumentException($"No Build Profile {profileName} in {ProfilesFolder}", nameof(profileName));
            }

            var target = (BuildTarget)new SerializedObject(profile).FindProperty("m_BuildTarget").intValue;
            var options = new BuildPlayerWithProfileOptions
            {
                buildProfile = profile,
                locationPathName = $"Builds/{target}/{profileName}",
            };

            // During a build Input System adds its settings to Preloaded Assets; the list goes back afterwards.
            UnityEngine.Object[] preloaded = PlayerSettings.GetPreloadedAssets();
            try
            {
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;
                Debug.Log($"{profileName}: {summary.result}, {summary.totalSize} bytes, {summary.totalTime}, {summary.outputPath}");
                return report;
            }
            finally
            {
                PlayerSettings.SetPreloadedAssets(preloaded);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
