using RadialPrototype.Game.Levels;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Levels
{
    /// <summary>
    /// Sends the saved progress back to level 1, so the hand-made level can be played again.
    /// </summary>
    public static class LevelProgressMenu
    {
        [MenuItem(MenuPaths.Root + "Reset Level Progress")]
        public static void Reset()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsLevelProgress.Key);
            PlayerPrefs.Save();
        }
    }
}
