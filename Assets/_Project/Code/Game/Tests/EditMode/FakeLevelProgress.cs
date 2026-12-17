using RadialPrototype.Game.Levels;

namespace RadialPrototype.Game.Tests
{
    public sealed class FakeLevelProgress : ILevelProgress
    {
        public FakeLevelProgress(int level)
        {
            Level = level;
        }

        public int Level { get; set; }
    }
}
