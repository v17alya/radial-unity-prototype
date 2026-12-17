using System;
using System.Collections.Generic;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Decides what a level number plays: a hand-made level while there are any, then a generated one. A
    /// generated level depends only on its number, so a retry or a restart of the game gets the same blocks.
    /// </summary>
    public sealed class LevelPlanner
    {
        private readonly LevelCatalog _catalog;

        public LevelPlanner(LevelCatalog catalog)
        {
            _catalog = catalog;
        }

        /// <param name="number">The level number, from 1.</param>
        public LevelPlan PlanFor(int number)
        {
            int index = number - 1;
            if (index >= 0 && index < _catalog.StaticLevels.Count)
            {
                LevelConfig level = _catalog.StaticLevels[index];
                var blocks = new List<PlannedBlock>(level.Blocks.Count);
                foreach (BlockConfig block in level.Blocks)
                {
                    blocks.Add(new PlannedBlock(block, false));
                }

                return new LevelPlan(level.RunUp, blocks);
            }

            return Generate(number);
        }

        private LevelPlan Generate(int seed)
        {
            var random = new Random(seed);
            var blocks = new List<PlannedBlock>();
            var used = new HashSet<BlockConfig>();
            IReadOnlyList<LevelTemplate> templates = _catalog.Templates;
            if (templates.Count == 0)
            {
                return new LevelPlan(_catalog.RunUp, blocks);
            }

            int template = random.Next(templates.Count);
            float length = 0f;
            int emptyPasses = 0;

            // A template whose slots find no blocks adds nothing; once every template has, stop.
            while (length < _catalog.GeneratedLength && emptyPasses < templates.Count)
            {
                float before = length;
                foreach (BlockDifficulty difficulty in templates[template].Slots)
                {
                    BlockConfig? block = Pick(difficulty, used, random);
                    if (block == null)
                    {
                        continue;
                    }

                    used.Add(block);
                    blocks.Add(new PlannedBlock(block, block.Mirrorable && random.Next(2) == 1));
                    length += block.Length;
                }

                emptyPasses = length > before ? 0 : emptyPasses + 1;
                template = (template + 1) % templates.Count;
            }

            return new LevelPlan(_catalog.RunUp, blocks);
        }

        // A block already in the level comes again only when its difficulty has no other.
        private BlockConfig? Pick(BlockDifficulty difficulty, HashSet<BlockConfig> used, Random random)
        {
            var fresh = new List<BlockConfig>();
            var any = new List<BlockConfig>();
            foreach (BlockConfig block in _catalog.Library)
            {
                if (block == null || block.Difficulty != difficulty)
                {
                    continue;
                }

                any.Add(block);
                if (!used.Contains(block))
                {
                    fresh.Add(block);
                }
            }

            List<BlockConfig> from = fresh.Count > 0 ? fresh : any;
            return from.Count == 0 ? null : from[random.Next(from.Count)];
        }
    }
}
