using RadialPrototype.Game.Balloon;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Playfield
{
    /// <summary>
    /// Keeps the balloon and the camera at the flight's height after the frame's simulation.
    /// </summary>
    public sealed class FlightPresenter : ILateTickable
    {
        private readonly BalloonFlight _flight;
        private readonly BalloonView _balloon;
        private readonly CameraRig _rig;

        public FlightPresenter(BalloonFlight flight, BalloonView balloon, CameraRig rig)
        {
            _flight = flight;
            _balloon = balloon;
            _rig = rig;
        }

        public void LateTick(float deltaTime)
        {
            _balloon.SetHeight(_flight.Height);
            _balloon.SetVisible(!_flight.IsPopped);
            _rig.Follow(_flight.Height);
        }
    }
}
