namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Where the player got to, kept between launches.
    /// </summary>
    public interface ILevelProgress
    {
        /// <summary>
        /// The level to play, from 1.
        /// </summary>
        int Level { get; set; }
    }
}
