using UnityEngine;

namespace RadialPrototype.Game.Settings
{
    /// <summary>
    /// Keeps the player's settings in PlayerPrefs, read once at launch.
    /// </summary>
    public sealed class PlayerPrefsSettings : IPlayerSettings
    {
        public const string MusicKey = "musicVolume";
        public const string SfxKey = "sfxVolume";
        public const string VibrationKey = "vibration";

        public float Music { get; set; } = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 1f));

        public float Sfx { get; set; } = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, 1f));

        public bool IsVibrationOn { get; set; } = PlayerPrefs.GetInt(VibrationKey, 1) != 0;

        public void Save()
        {
            PlayerPrefs.SetFloat(MusicKey, Music);
            PlayerPrefs.SetFloat(SfxKey, Sfx);
            PlayerPrefs.SetInt(VibrationKey, IsVibrationOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
