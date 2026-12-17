namespace RadialPrototype.Game.Session
{
    /// <summary>
    /// A part of the run that a retry puts back to its start, without reloading the scene.
    /// </summary>
    public interface IRestartable
    {
        void Restart();
    }
}
