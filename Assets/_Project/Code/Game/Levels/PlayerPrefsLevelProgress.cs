using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Keeps the level number in PlayerPrefs.
    /// </summary>
    public sealed class PlayerPrefsLevelProgress : ILevelProgress
    {
        public const string Key = "level";

        public int Level
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(Key, 1));

            set
            {
                PlayerPrefs.SetInt(Key, value);
                PlayerPrefs.Save();
            }
        }
    }
}
