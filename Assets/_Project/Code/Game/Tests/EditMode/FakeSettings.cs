using RadialPrototype.Game.Settings;

namespace RadialPrototype.Game.Tests
{
    public sealed class FakeSettings : IPlayerSettings
    {
        public float Music { get; set; } = 1f;

        public float Sfx { get; set; } = 1f;

        public bool IsVibrationOn { get; set; } = true;

        public void Save()
        {
        }
    }
}
