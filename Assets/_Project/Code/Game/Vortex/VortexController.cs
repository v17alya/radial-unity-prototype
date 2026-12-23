using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// Turns the drag into the vortex's motion. The vortex lives in the balloon's frame, so it stays on screen
    /// while the world scrolls; its area comes from the camera every frame and follows any screen shape.
    /// </summary>
    public sealed class VortexController : ITickable, IRestartable
    {
        private static readonly Rect s_screen = new Rect(0f, 0f, 1f, 1f);

        // How long the vortex takes to vanish once the balloon reaches the finish, seconds.
        private const float HideTime = 0.25f;

        private readonly VortexConfig _config;
        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;
        private readonly CameraRig _rig;
        private readonly VortexView _view;
        private readonly VortexMotion _motion;
        private readonly VortexPower _power;
        private bool _isPlaced;
        private bool _isMoving;
        private float _visibility = 1f;

        public VortexController(VortexConfig config, IDragInput input, BalloonFlight flight, CameraRig rig, VortexView view)
        {
            _config = config;
            _input = input;
            _flight = flight;
            _rig = rig;
            _view = view;
            _motion = new VortexMotion(config.FollowRate);
            _power = new VortexPower(config);
        }

        /// <summary>
        /// False from a restart until the next tick, while <see cref="WorldPosition"/> is still the last run's.
        /// </summary>
        public bool IsPlaced => _isPlaced;

        /// <summary>
        /// The vortex's centre in the world, as of this frame's tick.
        /// </summary>
        public Vector3 WorldPosition { get; private set; }

        /// <summary>
        /// How fast the vortex moved over the last frame, world units per second.
        /// </summary>
        public Vector3 Velocity { get; private set; }

        /// <summary>
        /// The vortex's strength this frame, up to 1; it scales everything the vortex reaches.
        /// </summary>
        public float Power => _power.Value;

        public void Restart()
        {
            _isPlaced = false;
            _isMoving = false;
            Velocity = Vector3.zero;
            _visibility = 1f;
            _power.Refill();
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

            // The finger steers only during a climb: on the end screens it is just waiting to tap.
            if (_input.IsHeld && _flight.IsFlying)
            {
                float screenHeight = _rig.PlaneArea(s_screen).height;
                _motion.Drag(_input.Delta * (screenHeight * _config.DragScale));
            }

            Vector2 before = _motion.Position;
            _motion.Tick(deltaTime);
            if (deltaTime > 0f)
            {
                _power.Tick((_motion.Position - before).magnitude / deltaTime, deltaTime);
            }

            var position = new Vector3(_motion.Position.x, _flight.Height + _motion.Position.y, 0f);
            Velocity = _isMoving && deltaTime > 0f ? (position - WorldPosition) / deltaTime : Vector3.zero;
            WorldPosition = position;
            _isMoving = true;
            _view.SetPosition(WorldPosition);
            _visibility = Mathf.MoveTowards(_visibility, _flight.IsFinished ? 0f : 1f, deltaTime / HideTime);
            _view.Show(_power.Value, _visibility, deltaTime);
        }
    }
}
