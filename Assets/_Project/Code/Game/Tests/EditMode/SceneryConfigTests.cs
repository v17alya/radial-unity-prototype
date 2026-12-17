using NUnit.Framework;
using RadialPrototype.Game.Scenery;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class SceneryConfigTests
    {
        private static readonly SkyTheme s_first = new SkyTheme(Color.red, Color.red, Color.red);
        private static readonly SkyTheme s_second = new SkyTheme(Color.blue, Color.blue, Color.blue);

        [Test]
        public void ThemeFor_LevelsTakeThemesInTurnAndRepeat()
        {
            SceneryConfig config = ScriptableObject.CreateInstance<SceneryConfig>();
            config.SetThemes(new[] { s_first, s_second });

            Assert.That(config.ThemeFor(1).Top, Is.EqualTo(Color.red));
            Assert.That(config.ThemeFor(2).Top, Is.EqualTo(Color.blue));
            Assert.That(config.ThemeFor(3).Top, Is.EqualTo(Color.red));
            Object.DestroyImmediate(config);
        }
    }
}
