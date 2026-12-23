using RadialPrototype.Game.Audio;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Debris;
using RadialPrototype.Game.Effects;
using RadialPrototype.Game.Haptics;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scenery;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Settings;
using RadialPrototype.Game.Vortex;
using RadialPrototype.Shared.Ticking;
using RadialPrototype.UI.Screens;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UIElements;
using Resolution = Reflex.Enums.Resolution;

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// The game scene's composition root: configs and scene views in, plain classes built by the container.
    /// </summary>
    [AddComponentMenu(AppMenus.Root + "Game Installer")]
    public sealed class GameInstaller : MonoBehaviour, IInstaller
    {
        private const int TargetFrameRate = 60;

        [SerializeField]
        private BalloonConfig _balloonConfig = null!;

        [SerializeField]
        private VortexConfig _vortexConfig = null!;

        [SerializeField]
        private BalloonView _balloonView = null!;

        [SerializeField]
        private VortexView _vortexView = null!;

        [SerializeField]
        private CameraRig _cameraRig = null!;

        [SerializeField]
        private LevelCatalog _levelCatalog = null!;

        [SerializeField]
        private LevelRoot _levelRoot = null!;

        [SerializeField]
        private SceneryConfig _sceneryConfig = null!;

        [SerializeField]
        private SkyView _skyView = null!;

        [SerializeField]
        private EffectsView _effectsView = null!;

        [SerializeField]
        private AudioConfig _audioConfig = null!;

        [SerializeField]
        private AudioView _audioView = null!;

        [SerializeField]
        private HapticsConfig _hapticsConfig = null!;

        [SerializeField]
        [Tooltip("The GPU pipelines traced on Android (Vulkan); warmed up at launch. Empty: no warm-up.")]
        private GraphicsStateCollection _pipelines = null!;

        [SerializeField]
        private UIDocument _screens = null!;

        [SerializeField]
        private ScorePopupConfig _scorePopupConfig = null!;

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            // Phones cap a game at 30 fps unless it asks for more.
            Application.targetFrameRate = TargetFrameRate;
            PipelineWarmUp.Run(_pipelines, this);

            containerBuilder.RegisterValue(_balloonConfig);
            containerBuilder.RegisterValue(_vortexConfig);
            containerBuilder.RegisterValue(_balloonView, new[] { typeof(BalloonView), typeof(IBalloonContact) });
            containerBuilder.RegisterValue(_vortexView);
            containerBuilder.RegisterValue(_cameraRig);
            containerBuilder.RegisterValue(_levelCatalog);
            containerBuilder.RegisterValue(_levelRoot);
            containerBuilder.RegisterValue(_sceneryConfig);
            containerBuilder.RegisterValue(_skyView);
            containerBuilder.RegisterValue(_effectsView);
            containerBuilder.RegisterValue(_audioConfig);
            containerBuilder.RegisterValue(_hapticsConfig);
            containerBuilder.RegisterValue(_audioView, new[] { typeof(IAudioOutput) });
            containerBuilder.RegisterValue(_screens);
            containerBuilder.RegisterValue(_scorePopupConfig);

            // The ticker runs in registration order: input, then the climb, then what reads both.
            containerBuilder.RegisterType(typeof(PressFilters), new[] { typeof(PressFilters) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(PointerDrag), new[] { typeof(IDragInput), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(BalloonFlight), new[] { typeof(BalloonFlight), typeof(ITickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexController), new[] { typeof(VortexController), typeof(ITickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(DebrisSystem), new[] { typeof(DebrisSystem), typeof(ITickable), typeof(ILateTickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(FlightPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);

            // Physics order: obstacles move first, then the vortex eats from where they are.
            containerBuilder.RegisterType(typeof(ObstacleField), new[] { typeof(ObstacleField), typeof(IFixedTickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LoosePieces), new[] { typeof(LoosePieces), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(RunScore), new[] { typeof(RunScore), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexAttractor), new[] { typeof(VortexAttractor), typeof(IFixedTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ObstaclePool), new[] { typeof(ObstaclePool) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(PlayerPrefsProgress), new[] { typeof(IPlayerProgress) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(PlayerPrefsSettings), new[] { typeof(IPlayerSettings) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LevelPlanner), new[] { typeof(LevelPlanner) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LevelRun), new[] { typeof(LevelRun) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(GameSession), new[] { typeof(GameSession), typeof(ITickable) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(GamePause), new[] { typeof(GamePause) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ScoreTotals), new[] { typeof(ScoreTotals) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(BestProgress), new[] { typeof(BestProgress) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(SceneryPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(EffectsPresenter), new[] { typeof(EffectsPresenter) }, Lifetime.Singleton, Resolution.Eager);
#if UNITY_ANDROID && !UNITY_EDITOR
            containerBuilder.RegisterType(typeof(AndroidHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#elif UNITY_WEBGL && !UNITY_EDITOR
            containerBuilder.RegisterType(typeof(WebHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#else
            containerBuilder.RegisterType(typeof(SilentHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#endif
            containerBuilder.RegisterType(typeof(HapticsPresenter), new[] { typeof(HapticsPresenter), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(AudioPresenter), new[] { typeof(AudioPresenter), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LaunchSplashRelease), new[] { typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);

            // Screens read the game after it has ticked.
            containerBuilder.RegisterType(typeof(ScreenRouter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(SettingsPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(HudPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ScorePopups), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
        }
    }
}
