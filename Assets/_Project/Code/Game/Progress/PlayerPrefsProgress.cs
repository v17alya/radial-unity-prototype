using UnityEngine;

namespace RadialPrototype.Game.Progress
{
    /// <summary>
    /// Keeps the player's progress in PlayerPrefs.
    /// </summary>
    public sealed class PlayerPrefsProgress : IPlayerProgress
    {
        public const string LevelKey = "level";
        public const string ScoreKey = "score";
        public const string BestKey = "best";
        public const string LevelBestKey = "levelBest";

        public int Level
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
            set => Save(LevelKey, value);
        }

        public int Score
        {
            get => PlayerPrefs.GetInt(ScoreKey, 0);
            set => Save(ScoreKey, value);
        }

        public int Best
        {
            get => PlayerPrefs.GetInt(BestKey, 0);
            set => Save(BestKey, value);
        }

        public float LevelBest
        {
            get => PlayerPrefs.GetFloat(LevelBestKey, 0f);
            set
            {
                PlayerPrefs.SetFloat(LevelBestKey, value);
                PlayerPrefs.Save();
            }
        }

        private static void Save(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}
