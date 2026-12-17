using System;
using UnityEngine;

namespace RadialPrototype.Game.Scenery
{
    /// <summary>
    /// One level's colours: the sky from top to bottom and the vortex's rim.
    /// </summary>
    [Serializable]
    public struct SkyTheme
    {
        [Tooltip("The sky at the top of the screen.")]
        public Color Top;

        [Tooltip("The sky at the bottom of the screen.")]
        public Color Bottom;

        [Tooltip("The ring around the vortex.")]
        public Color VortexRim;

        public SkyTheme(Color top, Color bottom, Color vortexRim)
        {
            Top = top;
            Bottom = bottom;
            VortexRim = vortexRim;
        }
    }
}
