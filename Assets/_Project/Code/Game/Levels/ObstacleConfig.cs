using RadialPrototype.Game.Obstacles;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// One kind of obstacle a block can place. The prefab carries the model, its baked pieces and its body;
    /// settings shared by every obstacle of the kind belong here.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Obstacle Config", fileName = nameof(ObstacleConfig))]
    public sealed class ObstacleConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("The obstacle's prefab: an Obstacle at its root, Fracturable for one the vortex can eat.")]
        private Obstacle _prefab = null!;

        public Obstacle Prefab => _prefab;

        internal void SetPrefab(Obstacle prefab)
        {
            _prefab = prefab;
        }
    }
}
