using UnityEngine;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// How the floating "+1" behaves. Every swallowed piece scores; the label shows for only some of them, so a
    /// big swallow reads as a stream of points instead of a blot.
    /// </summary>
    [CreateAssetMenu(menuName = UiMenus.Root + "Score Popup Config", fileName = nameof(ScorePopupConfig))]
    public sealed class ScorePopupConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("The shortest time between two labels, seconds. 0 shows a label for every piece.")]
        private float _interval = 0.12f;

        [SerializeField]
        [Min(1)]
        [Tooltip("Labels made up front. When all are in the air, the oldest is taken for the newest.")]
        private int _capacity = 12;

        [SerializeField]
        [Min(0.1f)]
        [Tooltip("How long a label floats before it is gone, seconds.")]
        private float _lifetime = 0.7f;

        [SerializeField]
        [Tooltip("How fast a label drifts up the screen, UI units per second (the screen is 1080 wide).")]
        private float _riseSpeed = 240f;

        [SerializeField]
        [Tooltip("How far above the swallowed piece a label appears, UI units.")]
        private float _lift = 110f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How far to either side labels scatter, UI units, so labels close in time do not stack.")]
        private float _spread = 60f;

        [SerializeField]
        [Tooltip("Labels take these colours in turn.")]
        private Color[] _colors =
        {
            new Color(0.93f, 0.27f, 0.27f),
            new Color(1f, 0.58f, 0.26f),
            new Color(1f, 0.86f, 0.55f),
            new Color(0.42f, 0.73f, 1f),
            new Color(0.62f, 0.9f, 0.26f),
            new Color(0.45f, 0.42f, 0.6f),
            new Color(0.1f, 0.1f, 0.14f),
        };

        public float Interval => _interval;

        public int Capacity => _capacity;

        public float Lifetime => _lifetime;

        public float RiseSpeed => _riseSpeed;

        public float Lift => _lift;

        public float Spread => _spread;

        public Color[] Colors => _colors;
    }
}
