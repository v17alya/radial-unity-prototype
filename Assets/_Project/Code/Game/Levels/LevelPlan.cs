using System.Collections.Generic;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// What one level is made of: the run-up and the blocks in climbing order.
    /// </summary>
    public sealed class LevelPlan
    {
        public LevelPlan(float runUp, IReadOnlyList<PlannedBlock> blocks)
        {
            RunUp = runUp;
            Blocks = blocks;
        }

        public float RunUp { get; }

        public IReadOnlyList<PlannedBlock> Blocks { get; }
    }
}
