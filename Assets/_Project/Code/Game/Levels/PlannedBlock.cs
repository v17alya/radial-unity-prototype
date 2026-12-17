namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// A block in a level, maybe mirrored left to right.
    /// </summary>
    public readonly struct PlannedBlock
    {
        public PlannedBlock(BlockConfig block, bool mirrored)
        {
            Block = block;
            Mirrored = mirrored;
        }

        public BlockConfig Block { get; }

        public bool Mirrored { get; }
    }
}
