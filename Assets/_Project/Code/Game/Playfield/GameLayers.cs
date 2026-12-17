namespace RadialPrototype.Game.Playfield
{
    /// <summary>
    /// The physics layers, as the Tags and Layers settings number them. Obstacles meet obstacles and the
    /// balloon; pieces broken off meet only the balloon, so they drift through everything else; swallowed
    /// pieces have no colliders at all, so they can never hit the balloon.
    /// </summary>
    public static class GameLayers
    {
        public const int Obstacle = 8;
        public const int Balloon = 9;
        public const int LoosePiece = 10;
        public const int ObstacleMask = 1 << Obstacle;
        public const int PieceMask = (1 << Obstacle) | (1 << LoosePiece);
    }
}
