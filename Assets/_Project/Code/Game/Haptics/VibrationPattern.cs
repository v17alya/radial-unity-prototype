using System.Collections.Generic;

namespace RadialPrototype.Game.Haptics
{
    /// <summary>
    /// A waveform as the browser's navigator.vibrate takes it: milliseconds of vibration and pause in turn, starting
    /// with a vibration. A browser can't set the strength, so any pulse with a non-zero amplitude is simply on.
    /// </summary>
    public static class VibrationPattern
    {
        public static int[] ToOnOffMilliseconds(HapticWaveform waveform)
        {
            if (!waveform.IsOn)
            {
                return System.Array.Empty<int>();
            }

            (long[] timings, int[] amplitudes) = waveform.ToTimings();
            var result = new List<int>(timings.Length);
            long off = 0;
            for (int i = 0; i < timings.Length; i++)
            {
                if (amplitudes[i] <= 0)
                {
                    off += timings[i];
                    continue;
                }

                // A pattern that starts with a pause starts with an empty vibration.
                if (result.Count > 0 || off > 0)
                {
                    if (result.Count == 0)
                    {
                        result.Add(0);
                    }

                    result.Add((int)off);
                }

                result.Add((int)timings[i]);
                off = 0;
            }

            return result.ToArray();
        }
    }
}
