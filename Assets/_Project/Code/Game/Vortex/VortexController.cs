using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// Turns the drag into the vortex's motion. The vortex lives in the balloon's frame, so it stays on screen
    /// while the world scrolls; its area comes from the camera every frame and follows any screen shape.
    /// </summary>
    public sealed class VortexController : ITickable
    {
        private static readonly Rect s_screen = new Rect(0f, 0f, 1f, 1f);

        private readonly VortexConfig _config;
        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;
        private readonly CameraRig _rig;
        private readonly VortexView _view;
        private readonly VortexMotion _motion;
        private bool _isPlaced;

        public VortexController(VortexConfig config, IDragInput input, BalloonFlight flight, CameraRig rig, VortexView view)
        {
            _config = config;
            _input = input;
            _flight = flight;
            _rig = rig;
            _view = view;
            _motion = new VortexMotion(config.FollowRate);
        }

        public void Tick(float deltaTime)
        {
            Rect area = _rig.PlaneArea(_config.ViewportArea);
            if (_isPlaced)
            {
                _motion.SetArea(area);
            }
            else
            {
                _motion.Place(_rig.PlanePoint(_config.ViewportStart), area);
                _isPlaced = true;
            }

            if (_input.IsHeld)
            {
                float screenHeight = _rig.PlaneArea(s_screen).height;
                _motion.Drag(_input.Delta * (screenHeight * _config.DragScale));
            }

            _motion.Tick(deltaTime);
            _view.SetPosition(new Vector3(_motion.Position.x, _flight.Height + _motion.Position.y, 0f));
        }
    }
}
