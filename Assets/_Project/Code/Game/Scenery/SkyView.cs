using UnityEngine;

namespace RadialPrototype.Game.Scenery
{
    /// <summary>
    /// The sky: a quad far behind everything, held by the camera and stretched to fill its view, painted with a
    /// gradient from top to bottom.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Sky View")]
    public sealed class SkyView : MonoBehaviour
    {
        private static readonly int s_topColor = Shader.PropertyToID("_TopColor");
        private static readonly int s_bottomColor = Shader.PropertyToID("_BottomColor");

        [SerializeField]
        private Camera _camera = null!;

        [SerializeField]
        private Renderer _renderer = null!;

        [SerializeField]
        [Tooltip("How far in front of the camera the sky sits, world units. Keep it inside the far clip plane.")]
        private float _distance = 200f;

        private MaterialPropertyBlock? _block;
        private float _fittedAspect;

        public void SetColors(Color top, Color bottom)
        {
            _block ??= new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(_block);
            _block.SetColor(s_topColor, top);
            _block.SetColor(s_bottomColor, bottom);
            _renderer.SetPropertyBlock(_block);
        }

        /// <summary>
        /// Stretches the quad over the camera's view; does nothing while the aspect stays the same.
        /// </summary>
        public void Fit()
        {
            if (Mathf.Approximately(_fittedAspect, _camera.aspect))
            {
                return;
            }

            _fittedAspect = _camera.aspect;
            float height = 2f * _distance * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

            // A little extra on each side hides the edges at any aspect rounding.
            transform.SetLocalPositionAndRotation(new Vector3(0f, 0f, _distance), Quaternion.identity);
            transform.localScale = new Vector3(height * _camera.aspect * 1.1f, height * 1.1f, 1f);
        }
    }
}
