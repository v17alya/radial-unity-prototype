namespace RadialPrototype.Shared.Ticking
{
    /// <summary>
    /// A plain class that runs every frame. The ticker calls the registered ones in registration order.
    /// </summary>
    public interface ITickable
    {
        /// <param name="deltaTime">Seconds since the last frame, scaled by the game's time scale.</param>
        void Tick(float deltaTime);
    }
}
