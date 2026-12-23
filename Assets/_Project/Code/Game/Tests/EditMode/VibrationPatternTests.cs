using RadialPrototype.Game.Haptics;
using NUnit.Framework;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class VibrationPatternTests
    {
        [Test]
        public void OnePulseIsOneVibration()
        {
            var waveform = new HapticWaveform(new HapticPulse(25, 120));

            Assert.That(VibrationPattern.ToOnOffMilliseconds(waveform), Is.EqualTo(new[] { 25 }));
        }

        [Test]
        public void APauseBetweenPulsesBecomesAnOffStep()
        {
            var waveform = new HapticWaveform(new HapticPulse(80, 140), new HapticPulse(120, 200, 60));

            Assert.That(VibrationPattern.ToOnOffMilliseconds(waveform), Is.EqualTo(new[] { 80, 60, 120 }));
        }

        [Test]
        public void ALeadingPauseStartsWithAnEmptyVibration()
        {
            var waveform = new HapticWaveform(new HapticPulse(30, 100, 40));

            Assert.That(VibrationPattern.ToOnOffMilliseconds(waveform), Is.EqualTo(new[] { 0, 40, 30 }));
        }

        [Test]
        public void AWaveformWithoutPulsesIsSilent()
        {
            Assert.That(VibrationPattern.ToOnOffMilliseconds(new HapticWaveform()), Is.Empty);
        }

        [TestCase(HapticPattern.Tap)]
        [TestCase(HapticPattern.Success)]
        [TestCase(HapticPattern.Failure)]
        [TestCase(HapticPattern.Tick)]
        public void EveryGamePatternStartsAndEndsWithAVibration(HapticPattern pattern)
        {
            HapticsConfig config = ScriptableObject.CreateInstance<HapticsConfig>();
            try
            {
                int[] milliseconds = VibrationPattern.ToOnOffMilliseconds(config.For(pattern));

                Assert.That(milliseconds.Length % 2, Is.EqualTo(1));
                Assert.That(milliseconds[milliseconds.Length - 1], Is.Positive);
                Assert.That(milliseconds, Is.All.GreaterThanOrEqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}
