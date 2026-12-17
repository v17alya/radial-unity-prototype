using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Vortex;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Scenery
{
    /// <summary>
    /// Paints the sky and the vortex's rim in the current level's theme and keeps the sky over the camera's view.
    /// </summary>
    public sealed class SceneryPresenter : ILateTickable
    {
        private readonly SceneryConfig _config;
        private readonly LevelRun _level;
        private readonly SkyView _sky;
        private readonly VortexView _vortex;
        private int _shownLevel;

        public SceneryPresenter(SceneryConfig config, LevelRun level, SkyView sky, VortexView vortex)
        {
            _config = config;
            _level = level;
            _sky = sky;
            _vortex = vortex;
        }

        public void LateTick(float deltaTime)
        {
            _sky.Fit();
            if (_shownLevel == _level.Number)
            {
                return;
            }

            _shownLevel = _level.Number;
            SkyTheme theme = _config.ThemeFor(_shownLevel);
            _sky.SetColors(theme.Top, theme.Bottom);
            _vortex.SetRimColor(theme.VortexRim);
        }
    }
}
