using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// How the vortex answers the finger and where on screen it may go.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Vortex Config", fileName = nameof(VortexConfig))]
    public sealed class VortexConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0.1f)]
        [Tooltip("How fast the vortex catches up with the finger, 1/s. Higher is snappier; it never overshoots.")]
        private float _followRate = 16f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Finger travel to vortex travel. 1 moves the vortex exactly under the finger.")]
        private float _dragScale = 1.2f;

        [SerializeField]
        [Tooltip("Where the vortex may go, as a viewport rectangle (0..1 from the bottom left).")]
        private Rect _viewportArea = new Rect(0.06f, 0.3f, 0.88f, 0.62f);

        [SerializeField]
        [Tooltip("Where the vortex starts, as a viewport point.")]
        private Vector2 _viewportStart = new Vector2(0.5f, 0.55f);

        [Header("Pull")]
        [SerializeField]
        [Min(0.05f)]
        [Tooltip("A piece that touches this circle is swallowed, world units. Keep it inside the funnel's rim.")]
        private float _coreRadius = 0.85f;

        [SerializeField]
        [Min(0.05f)]
        [Tooltip("A piece that touches this circle breaks off its obstacle and starts to slide in, world units. Keep it just outside the core.")]
        private float _detachRadius = 1.15f;

        [SerializeField]
        [Min(0.05f)]
        [Tooltip("Broken-off pieces inside this circle slide towards the centre, world units.")]
        private float _pullRadius = 1.8f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How hard broken-off pieces are pulled in at the core's edge, units/s². It weakens towards the pull radius.")]
        private float _pullAcceleration = 90f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("The fastest a broken-off piece flies, world units per second.")]
        private float _maxPieceSpeed = 14f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How fast a pulled piece loses its sideways speed, 1/s. Higher flies straighter in; lower circles the vortex.")]
        private float _swirlDamping = 10f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("The speed a piece the vortex left behind quickly slows to and drifts on at, world units per second.")]
        private float _driftSpeed = 1.5f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How fast a drifting piece slows down, 1/s. Lower drifts farther.")]
        private float _driftDamping = 1.2f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Free obstacles inside this circle are drawn to the vortex as a whole, world units.")]
        private float _bodyPullRadius = 2f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How hard a free obstacle is drawn in where it is closest, units/s². 0 leaves whole obstacles alone.")]
        private float _bodyPullAcceleration = 7f;

        [SerializeField]
        [Tooltip("Spin given to broken-off pieces near the core, degrees per second. Positive turns counter-clockwise.")]
        private float _spinSpeed = 360f;

        [Header("Power")]
        [SerializeField]
        [Tooltip("Makes a vortex swept fast weaker and smaller until it slows down. Off: always at full power, and the rest of this section does nothing.")]
        private bool _weakensWhenFast;

        [SerializeField]
        [Min(0f)]
        [Tooltip("At or below this speed against the balloon the vortex works at full power, world units per second.")]
        private float _fullPowerSpeed = 6f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("At or above this speed the vortex drops to its minimum power, world units per second.")]
        private float _noPowerSpeed = 20f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The weakest the vortex gets. It scales the core, the pull and the funnel's look.")]
        private float _minPower = 0.25f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("How fast power drains while moving fast, per second.")]
        private float _powerDropRate = 6f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("How fast power comes back while moving slowly, per second.")]
        private float _powerRecoverRate = 0.8f;

        [Header("Swallow")]
        [SerializeField]
        [Min(0.05f)]
        [Tooltip("How long a swallowed piece takes to spiral down the funnel, seconds.")]
        private float _swallowDuration = 0.22f;

        [SerializeField]
        [Min(0.1f)]
        [Tooltip("The funnel's radius at its rim, world units. The funnel model is built at this size.")]
        private float _funnelRadius = 1.2f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How deep the funnel goes away from the camera, world units. Swallowed pieces end at its bottom.")]
        private float _funnelDepth = 2.5f;

        [SerializeField]
        [Tooltip("Turns a swallowed piece makes around the centre on its way down.")]
        private float _swallowTurns = 0.35f;

        [SerializeField]
        [Min(16)]
        [Tooltip("Piece meshes spiralling at once; a capture beyond this still counts but shows nothing.")]
        private int _maxSwallowed = 1024;

        public float FollowRate => _followRate;

        public float DragScale => _dragScale;

        public Rect ViewportArea => _viewportArea;

        public Vector2 ViewportStart => _viewportStart;

        public float CoreRadius => _coreRadius;

        public float DetachRadius => _detachRadius;

        public float PullRadius => _pullRadius;

        public float PullAcceleration => _pullAcceleration;

        public float MaxPieceSpeed => _maxPieceSpeed;

        public float SwirlDamping => _swirlDamping;

        public float DriftSpeed => _driftSpeed;

        public float DriftDamping => _driftDamping;

        public float BodyPullRadius => _bodyPullRadius;

        public float BodyPullAcceleration => _bodyPullAcceleration;

        public float SpinSpeed => _spinSpeed;

        public float SwallowDuration => _swallowDuration;

        public bool WeakensWhenFast => _weakensWhenFast;

        public float FullPowerSpeed => _fullPowerSpeed;

        public float NoPowerSpeed => _noPowerSpeed;

        public float MinPower => _minPower;

        public float PowerDropRate => _powerDropRate;

        public float PowerRecoverRate => _powerRecoverRate;

        public float FunnelRadius => _funnelRadius;

        public float FunnelDepth => _funnelDepth;

        public float SwallowTurns => _swallowTurns;

        public int MaxSwallowed => _maxSwallowed;

        internal void SetWeakensWhenFast(bool weakens)
        {
            _weakensWhenFast = weakens;
        }
    }
}
