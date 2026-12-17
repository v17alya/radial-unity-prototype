using PrimeTween;
using UnityEngine;

namespace RadialPrototype.Game.Effects
{
    /// <summary>
    /// The end-of-run effects: a dark veil over the world under the end screens, stars sprayed in from the screen's
    /// sides on a win and confetti on a loss. The veil sits in front of the level and behind the particles, so the
    /// particles stay bright.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Effects View")]
    public sealed class EffectsView : MonoBehaviour
    {
        private static readonly int s_baseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField]
        private Camera _camera = null!;

        [SerializeField]
        [Tooltip("A quad, child of the camera, between the level and the particles.")]
        private Renderer _veil = null!;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The veil's opacity once it has faded in.")]
        private float _veilAlpha = 0.8f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How long the veil takes to fade in, seconds.")]
        private float _veilFade = 0.3f;

        [SerializeField]
        private ParticleSystem _starsLeft = null!;

        [SerializeField]
        private ParticleSystem _starsRight = null!;

        [SerializeField]
        private ParticleSystem _confettiLeft = null!;

        [SerializeField]
        private ParticleSystem _confettiRight = null!;

        private MaterialPropertyBlock? _block;

        /// <summary>
        /// Fades the veil in after the given pause, seconds.
        /// </summary>
        public void Veil(float delay)
        {
            FitVeil();
            PaintVeil(0f);
            _veil.enabled = true;
            Tween.Custom(this, 0f, _veilAlpha, _veilFade, static (view, alpha) => view.PaintVeil(alpha), startDelay: delay);
        }

        /// <summary>
        /// Sprays stars in from the sides of the screen whose centre and half size, in the world, are given.
        /// </summary>
        public void SprayStars(Vector3 centre, Vector2 halfSize)
        {
            Spray(_starsLeft, _starsRight, centre, halfSize);
        }

        /// <summary>
        /// Sprays confetti in from the sides of the screen whose centre and half size, in the world, are given.
        /// </summary>
        public void SprayConfetti(Vector3 centre, Vector2 halfSize)
        {
            Spray(_confettiLeft, _confettiRight, centre, halfSize);
        }

        /// <summary>
        /// Clears every effect for a new run.
        /// </summary>
        public void Clear()
        {
            Tween.StopAll(this);
            _veil.enabled = false;
            _starsLeft.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _starsRight.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _confettiLeft.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _confettiRight.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private static void Spray(ParticleSystem left, ParticleSystem right, Vector3 centre, Vector2 halfSize)
        {
            PlaceOnEdge(left, centre + new Vector3(-halfSize.x, 0f, 0f), halfSize.y);
            PlaceOnEdge(right, centre + new Vector3(halfSize.x, 0f, 0f), halfSize.y);
            left.Play();
            right.Play();
        }

        // Each side is a flat cone as tall as the screen: particles near its middle fly straight in, those near its
        // ends fan up and down, so together they fill the screen.
        private static void PlaceOnEdge(ParticleSystem system, Vector3 position, float halfHeight)
        {
            system.transform.position = position;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.radius = halfHeight;
        }

        // The veil covers the view at its distance, with a margin.
        private void FitVeil()
        {
            float distance = _veil.transform.localPosition.z;
            float height = 2.2f * distance * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            _veil.transform.localScale = new Vector3(height * _camera.aspect, height, 1f);
        }

        private void PaintVeil(float alpha)
        {
            _block ??= new MaterialPropertyBlock();
            _veil.GetPropertyBlock(_block);
            _block.SetColor(s_baseColor, new Color(0f, 0f, 0f, alpha));
            _veil.SetPropertyBlock(_block);
        }
    }
}
