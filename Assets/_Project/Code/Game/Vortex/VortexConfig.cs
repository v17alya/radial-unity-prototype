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

        public float FollowRate => _followRate;

        public float DragScale => _dragScale;

        public Rect ViewportArea => _viewportArea;

        public Vector2 ViewportStart => _viewportStart;
    }
}
