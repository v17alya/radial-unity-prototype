using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Debris;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Vortex;
using RadialPrototype.Shared.Ticking;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// The game scene's composition root: configs and scene views in, plain classes built by the container.
    /// </summary>
    [AddComponentMenu(AppMenus.Root + "Game Installer")]
    public sealed class GameInstaller : MonoBehaviour, IInstaller
    {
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

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(_balloonConfig);
            containerBuilder.RegisterValue(_vortexConfig);
            containerBuilder.RegisterValue(_balloonView, new[] { typeof(BalloonView), typeof(IBalloonContact) });
            containerBuilder.RegisterValue(_vortexView);
            containerBuilder.RegisterValue(_cameraRig);
            containerBuilder.RegisterValue(_levelCatalog);
            containerBuilder.RegisterValue(_levelRoot);

            // The ticker runs in registration order: input, then the climb, then what reads both.
            containerBuilder.RegisterType(typeof(PointerDrag), new[] { typeof(IDragInput), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(BalloonFlight), new[] { typeof(BalloonFlight), typeof(ITickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexController), new[] { typeof(VortexController), typeof(ITickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(DebrisSystem), new[] { typeof(DebrisSystem), typeof(ITickable), typeof(ILateTickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(FlightPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);

            // Physics order: obstacles move first, then the vortex eats from where they are.
            containerBuilder.RegisterType(typeof(ObstacleField), new[] { typeof(ObstacleField), typeof(IFixedTickable), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LoosePieces), new[] { typeof(LoosePieces), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexAttractor), new[] { typeof(VortexAttractor), typeof(IFixedTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(RunScore), new[] { typeof(RunScore), typeof(IRestartable) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(ObstaclePool), new[] { typeof(ObstaclePool) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(PlayerPrefsLevelProgress), new[] { typeof(ILevelProgress) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LevelPlanner), new[] { typeof(LevelPlanner) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LevelRun), new[] { typeof(LevelRun) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(GameSession), new[] { typeof(GameSession), typeof(ITickable) }, Lifetime.Singleton, Resolution.Eager);
        }
    }
}
