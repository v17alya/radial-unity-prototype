using RadialPrototype.Game.Progress;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Levels
{
    /// <summary>
    /// Clears the saved progress: back to level 1 with no points, so the hand-made level can be played again.
    /// </summary>
    public static class ProgressMenu
    {
        [MenuItem(MenuPaths.Root + "Reset Progress")]
        public static void Reset()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsProgress.LevelKey);
            PlayerPrefs.DeleteKey(PlayerPrefsProgress.ScoreKey);
            PlayerPrefs.DeleteKey(PlayerPrefsProgress.BestKey);
            PlayerPrefs.DeleteKey(PlayerPrefsProgress.LevelBestKey);
            PlayerPrefs.Save();
        }
    }
}
