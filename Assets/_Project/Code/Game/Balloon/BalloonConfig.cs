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

        [SerializeField]
        [Min(0f)]
        [Tooltip("How long the balloon takes to reach its climb speed after a launch, seconds. 0 starts at full speed.")]
        private float _launchRamp = 0.6f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How far below the finish the balloon starts to slow down, world units. 0 stops it at full speed.")]
        private float _brakeDistance = 1.2f;

        public float RiseSpeed => _riseSpeed;

        public float BrakeDistance => _brakeDistance;

        public float LaunchRamp => _launchRamp;
    }
}
