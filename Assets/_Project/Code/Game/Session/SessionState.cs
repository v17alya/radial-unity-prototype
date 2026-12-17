namespace RadialPrototype.Game.Session
{
    public enum SessionState
    {
        Ready = 0,
        Playing = 1,
        Failed = 2,
        Won = 3,

        /// <summary>
        /// The screen closes between a finished run and the next one.
        /// </summary>
        Switching = 4,
    }
}
