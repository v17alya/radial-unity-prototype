namespace RadialPrototype.Shared.Ticking
{
    /// <summary>
    /// Runs on the physics step: forces and physics queries.
    /// </summary>
    public interface IFixedTickable
    {
        /// <param name="deltaTime">The fixed physics step, in seconds.</param>
        void FixedTick(float deltaTime);
    }
}
