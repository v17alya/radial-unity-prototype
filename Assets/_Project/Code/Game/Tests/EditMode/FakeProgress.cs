using RadialPrototype.Game.Progress;

namespace RadialPrototype.Game.Tests
{
    public sealed class FakeProgress : IPlayerProgress
    {
        public FakeProgress(int level)
        {
            Level = level;
        }

        public int Level { get; set; }

        public int Score { get; set; }

        public int Best { get; set; }

        public float LevelBest { get; set; }
    }
}
