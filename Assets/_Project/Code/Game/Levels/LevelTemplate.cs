using System;
using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// The shape of a generated level: which difficulty each block slot asks for, in climbing order.
    /// </summary>
    [Serializable]
    public sealed class LevelTemplate
    {
        [SerializeField]
        [Tooltip("Only for telling templates apart in the Inspector.")]
        private string _name = string.Empty;

        [SerializeField]
        [Tooltip("One slot per block, in climbing order.")]
        private List<BlockDifficulty> _slots = new List<BlockDifficulty>();

        public LevelTemplate(string name, IEnumerable<BlockDifficulty> slots)
        {
            _name = name;
            _slots.AddRange(slots);
        }

        public string Name => _name;

        public IReadOnlyList<BlockDifficulty> Slots => _slots;
    }
}
