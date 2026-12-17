namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// A short vibration, named by what it reports.
    /// </summary>
    public enum HapticPattern
    {
        /// <summary>A barely felt tick, for frequent small events.</summary>
        Tick = 0,

        /// <summary>A light tap, for a touch that starts something.</summary>
        Tap = 1,

        /// <summary>Two soft pulses, for a win.</summary>
        Success = 2,

        /// <summary>Two hard pulses, for a loss.</summary>
        Failure = 3,
    }
}
