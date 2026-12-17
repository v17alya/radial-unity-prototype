namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// Plays vibrations on the device. A pattern asked for while another is still on its way replaces it.
    /// </summary>
    public interface IHaptics
    {
        void Play(HapticPattern pattern);
    }
}
