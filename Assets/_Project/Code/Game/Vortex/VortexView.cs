using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// The vortex in the scene: a funnel that spins. The controller places it.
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

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        /// <summary>
        /// Spins the funnel and shows the vortex's power: a weak vortex shrinks, fades and turns slower.
        /// </summary>
        public void Show(float power, float deltaTime)
        {
            float strength = Mathf.Clamp01(power);
            _funnel.Rotate(0f, 0f, _spinSpeed * Mathf.Lerp(0.3f, 1f, strength) * deltaTime, Space.Self);
            _funnel.localScale = Vector3.one * Mathf.Lerp(_weakScale, 1f, strength);
            _block ??= new MaterialPropertyBlock();
            _funnelRenderer.GetPropertyBlock(_block);
            _block.SetColor(s_baseColor, new Color(1f, 1f, 1f, Mathf.Lerp(_weakAlpha, 1f, strength)));
            _funnelRenderer.SetPropertyBlock(_block);
        }
    }
}
