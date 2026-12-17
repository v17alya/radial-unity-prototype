using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// A hand-made level: blocks in climbing order after a clear run-up, and the finish where the last ends.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Level Config", fileName = nameof(LevelConfig))]
    public sealed class LevelConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Clear climb before the first block, world units, so the player has the vortex in hand first.")]
        private float _runUp = 10f;

        [SerializeField]
        private List<BlockConfig> _blocks = new List<BlockConfig>();

        public float RunUp => _runUp;

        public IReadOnlyList<BlockConfig> Blocks => _blocks;

        internal void Set(float runUp, IEnumerable<BlockConfig> blocks)
        {
            _runUp = runUp;
            _blocks.Clear();
            _blocks.AddRange(blocks);
        }
    }
}
