using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Every level the game has: the hand-made ones first, then generated ones built from the block library by
    /// the templates.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Level Catalog", fileName = nameof(LevelCatalog))]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Played in this order before any generated level.")]
        private List<LevelConfig> _staticLevels = new List<LevelConfig>();

        [SerializeField]
        [Tooltip("The blocks generated levels pick from, by difficulty.")]
        private List<BlockConfig> _library = new List<BlockConfig>();

        [SerializeField]
        [Tooltip("The seed picks one to start with; the next one follows while the level is still too short.")]
        private List<LevelTemplate> _templates = new List<LevelTemplate>();

        [SerializeField]
        [Min(0f)]
        [Tooltip("Clear climb before the first block of a generated level, world units.")]
        private float _runUp = 10f;

        [SerializeField]
        [Min(1f)]
        [Tooltip("The blocks of a generated level add up to at least this much climb, world units.")]
        private float _generatedLength = 90f;

        public IReadOnlyList<LevelConfig> StaticLevels => _staticLevels;

        public IReadOnlyList<BlockConfig> Library => _library;

        public IReadOnlyList<LevelTemplate> Templates => _templates;

        public float RunUp => _runUp;

        public float GeneratedLength => _generatedLength;

        internal void Set(IEnumerable<LevelConfig> staticLevels, IEnumerable<BlockConfig> library, IEnumerable<LevelTemplate> templates, float runUp, float generatedLength)
        {
            _staticLevels.Clear();
            _staticLevels.AddRange(staticLevels);
            _library.Clear();
            _library.AddRange(library);
            _templates.Clear();
            _templates.AddRange(templates);
            _runUp = runUp;
            _generatedLength = generatedLength;
        }
    }
}
