namespace RadialPrototype.Game.Progress
{
    /// <summary>
    /// What the player has reached, kept between launches.
    /// </summary>
    public interface IPlayerProgress
    {
        /// <summary>
        /// The level to play, from 1.
        /// </summary>
        int Level { get; set; }

        /// <summary>
        /// Points banked by won levels.
        /// </summary>
        int Score { get; set; }

        int Best { get; set; }
    }
}
