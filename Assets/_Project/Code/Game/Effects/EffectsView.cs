using UnityEngine;

namespace RadialPrototype.Game.Effects
{
    /// <summary>
    /// The game's particle effects: shreds where the balloon pops and stars over the screen on a win.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Effects View")]
    public sealed class EffectsView : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem _pop = null!;

        [SerializeField]
        private ParticleSystem _stars = null!;

        public void Pop(Vector3 position)
        {
            _pop.transform.position = position;
            _pop.Play();
        }

        /// <summary>
        /// Starts stars over the screen around the given point, its centre.
        /// </summary>
        public void Celebrate(Vector3 screenCentre)
        {
            _stars.transform.position = screenCentre;
            _stars.Play();
        }

        /// <summary>
        /// Clears every effect for a new run.
        /// </summary>
        public void Clear()
        {
            _pop.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _stars.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
