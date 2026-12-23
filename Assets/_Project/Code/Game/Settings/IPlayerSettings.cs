namespace RadialPrototype.Game.Settings
{
    /// <summary>
    /// What the player set in the settings window, kept between launches. A change works at once and is kept by
    /// <see cref="Save"/>.
    /// </summary>
    public interface IPlayerSettings
    {
        /// <summary>
        /// The player's share of the music volume, from 0 to 1.
        /// </summary>
        float Music { get; set; }

        /// <summary>
        /// The player's share of the volume of every other sound, from 0 to 1.
        /// </summary>
        float Sfx { get; set; }

        bool IsVibrationOn { get; set; }

        void Save();
    }
}
