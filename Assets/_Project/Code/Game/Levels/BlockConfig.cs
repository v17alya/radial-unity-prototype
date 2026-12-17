using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// A stretch of the climb designed as one piece. Levels string blocks together; the Block Authoring tool
    /// opens one in a scene and saves it back.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Block Config", fileName = nameof(BlockConfig))]
    public sealed class BlockConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("How hard the block plays; a level template asks for blocks by it.")]
        private BlockDifficulty _difficulty;

        [SerializeField]
        [Min(1f)]
        [Tooltip("How much of the climb the block takes, world units. The next block starts where this one ends.")]
        private float _length = 30f;

        [SerializeField]
        [Tooltip("Lets a generated level flip the block left to right. Off for a block that only reads one way.")]
        private bool _mirrorable = true;

        [SerializeField]
        private List<ObstaclePlacement> _placements = new List<ObstaclePlacement>();

        public BlockDifficulty Difficulty => _difficulty;

        public float Length => _length;

        public bool Mirrorable => _mirrorable;

        public IReadOnlyList<ObstaclePlacement> Placements => _placements;

        internal void Set(BlockDifficulty difficulty, float length, IEnumerable<ObstaclePlacement> placements)
        {
            _difficulty = difficulty;
            _length = length;
            SetPlacements(placements);
        }

        internal void SetMirrorable(bool mirrorable)
        {
            _mirrorable = mirrorable;
        }

        internal void SetPlacements(IEnumerable<ObstaclePlacement> placements)
        {
            _placements.Clear();
            _placements.AddRange(placements);
        }
    }
}
