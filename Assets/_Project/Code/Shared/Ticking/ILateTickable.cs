namespace RadialPrototype.Shared.Ticking
{
    /// <summary>
    /// Runs after every ITickable of the frame: views that follow what the simulation moved.
    /// </summary>
    public interface ILateTickable
    {
        /// <param name="deltaTime">Seconds since the last frame, scaled by the game's time scale.</param>
        void LateTick(float deltaTime);
    }
}
