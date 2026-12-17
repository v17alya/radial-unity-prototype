using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// The vortex in the scene: a funnel that spins inside a coloured rim. The controller places it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Vortex View")]
    public sealed class VortexView : MonoBehaviour
    {
        private static readonly int s_baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField]
        private Transform _funnel = null!;

        [SerializeField]
        private Renderer _funnelRenderer = null!;

        [SerializeField]
        [Tooltip("The ring around the funnel; it takes the level's colour and fades with the funnel.")]
        private Renderer _rim = null!;

        [SerializeField]
        [Tooltip("How fast the funnel's spiral turns at full power, degrees per second. Negative turns clockwise.")]
        private float _spinSpeed = 220f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The funnel's size at no power, as a share of its full size.")]
        private float _weakScale = 0.55f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The funnel's opacity at no power.")]
        private float _weakAlpha = 0.35f;

        private MaterialPropertyBlock? _block;
        private Color _rimColor = Color.white;
        private Vector3 _baseScale = Vector3.one;

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetRimColor(Color color)
        {
            _rimColor = color;
        }

        /// <summary>
        /// Spins the funnel and shows the vortex's power: a weak vortex shrinks, fades and turns slower. Visibility
        /// from 1 to 0 shrinks and fades the whole vortex away.
        /// </summary>
        public void Show(float power, float visibility, float deltaTime)
        {
            float strength = Mathf.Clamp01(power);
            float shown = Mathf.Clamp01(visibility);
            _funnel.Rotate(0f, 0f, _spinSpeed * Mathf.Lerp(0.3f, 1f, strength) * deltaTime, Space.Self);
            _funnel.localScale = Vector3.one * Mathf.Lerp(_weakScale, 1f, strength);
            transform.localScale = _baseScale * Mathf.Lerp(0.5f, 1f, shown);
            _block ??= new MaterialPropertyBlock();
            _funnelRenderer.GetPropertyBlock(_block);
            float alpha = Mathf.Lerp(_weakAlpha, 1f, strength) * shown;
            _block.SetColor(s_baseColor, new Color(1f, 1f, 1f, alpha));
            _funnelRenderer.SetPropertyBlock(_block);
            Paint(_rim, new Color(_rimColor.r, _rimColor.g, _rimColor.b, alpha));
        }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Paint(Renderer target, Color color)
        {
            _block ??= new MaterialPropertyBlock();
            target.GetPropertyBlock(_block);
            _block.SetColor(s_baseColor, color);
            target.SetPropertyBlock(_block);
        }
    }
}
