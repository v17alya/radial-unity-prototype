namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// The haptics of a player with no vibrator to drive: the Editor and every platform but Android and
    /// the web.
    /// </summary>
    public sealed class SilentHaptics : IHaptics
    {
        public void Play(HapticPattern pattern)
        {
        }
    }
}
