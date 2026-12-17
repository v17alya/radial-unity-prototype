using System;
using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon in the scene: it shows the flight's height and reports what touches it. Its trigger sits on
    /// the balloon's own layer, which meets only obstacles, so swallowed pieces never count.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Balloon View")]
    public sealed class BalloonView : MonoBehaviour, IBalloonContact
    {
        private static readonly int s_baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField]
        [Tooltip("The balloon's model, hidden while it is popped.")]
        private GameObject _model = null!;

        [SerializeField]
        [Tooltip("A soft shadow lying on the ground under the start; it shrinks and fades as the balloon climbs.")]
        private Renderer? _groundShadow;

        [SerializeField]
        [Min(0.1f)]
        [Tooltip("How high the balloon climbs before its ground shadow is gone, world units.")]
        private float _shadowFadeHeight = 3f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The ground shadow's opacity while the balloon stands at the start.")]
        private float _shadowAlpha = 0.35f;

        private MaterialPropertyBlock? _block;
        private Vector3 _shadowScale;
        private float _shownShadow = -1f;

        public event Action? Hit;

        public void SetHeight(float height)
        {
            transform.position = new Vector3(0f, height, 0f);
            ShowShadow(height);
        }

        public void SetVisible(bool isVisible)
        {
            if (_model.activeSelf != isVisible)
            {
                _model.SetActive(isVisible);
            }
        }

        private void ShowShadow(float height)
        {
            if (_groundShadow == null)
            {
                return;
            }

            float closeness = 1f - Mathf.Clamp01(height / _shadowFadeHeight);
            if (Mathf.Approximately(closeness, _shownShadow))
            {
                return;
            }

            if (_shownShadow < 0f)
            {
                _shadowScale = _groundShadow.transform.localScale;
            }

            _shownShadow = closeness;
            _groundShadow.enabled = closeness > 0f;
            _groundShadow.transform.localScale = _shadowScale * Mathf.Lerp(0.5f, 1f, closeness);
            _block ??= new MaterialPropertyBlock();
            _groundShadow.GetPropertyBlock(_block);
            _block.SetColor(s_baseColor, new Color(0f, 0f, 0f, _shadowAlpha * closeness));
            _groundShadow.SetPropertyBlock(_block);
        }

        private void OnTriggerEnter(Collider other)
        {
            Hit?.Invoke();
        }
    }
}
