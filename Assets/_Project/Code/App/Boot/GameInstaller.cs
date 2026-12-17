using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Debris;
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

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(_balloonConfig);
            containerBuilder.RegisterValue(_vortexConfig);
            containerBuilder.RegisterValue(_balloonView);
            containerBuilder.RegisterValue(_vortexView);
            containerBuilder.RegisterValue(_cameraRig);

            // The ticker runs in registration order: input, then the climb, then what reads both.
            containerBuilder.RegisterType(typeof(PointerDrag), new[] { typeof(IDragInput), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(BalloonFlight), new[] { typeof(BalloonFlight), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexController), new[] { typeof(VortexController), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(DebrisSystem), new[] { typeof(DebrisSystem), typeof(ITickable), typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(FlightPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(VortexAttractor), new[] { typeof(VortexAttractor), typeof(IFixedTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(RunScore), Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(GameSession), Lifetime.Singleton, Resolution.Eager);
        }
    }
}
