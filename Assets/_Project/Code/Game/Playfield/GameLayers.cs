namespace RadialPrototype.Game.Playfield
{
    /// <summary>
    /// The physics layers, as the Tags and Layers settings number them. Only obstacles collide with obstacles;
    /// swallowed fragments have no colliders at all, so they can never hit the balloon.
    /// </summary>
    public static class GameLayers
    {
        public const int Obstacle = 8;
        public const int ObstacleMask = 1 << Obstacle;
    }
}
