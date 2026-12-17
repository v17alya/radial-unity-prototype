using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon's tuning.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Balloon Config", fileName = nameof(BalloonConfig))]
    public sealed class BalloonConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Climb speed, world units per second.")]
        private float _riseSpeed = 4f;

        public float RiseSpeed => _riseSpeed;
    }
}
