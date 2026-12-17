using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RadialPrototype.Game.Levels;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class LevelPlannerTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        [Test]
        public void HandMadeLevelsComeFirstAsTheyAre()
        {
            BlockConfig first = Block(BlockDifficulty.Easy);
            BlockConfig second = Block(BlockDifficulty.Hard);
            LevelConfig level = Create<LevelConfig>();
            level.Set(7f, new[] { first, second });
            LevelPlanner planner = Planner(new[] { level }, new[] { Block(BlockDifficulty.Easy) }, 90f, Template(BlockDifficulty.Easy));

            LevelPlan plan = planner.PlanFor(1);

            Assert.That(plan.RunUp, Is.EqualTo(7f));
            Assert.That(plan.Blocks.Select(b => b.Block), Is.EqualTo(new[] { first, second }));
            Assert.That(plan.Blocks.Any(b => b.Mirrored), Is.False);
        }

        [Test]
        public void TheSameNumberAlwaysPlansTheSameLevel()
        {
            LevelPlanner planner = Planner(Library(), 90f, Template(BlockDifficulty.Easy, BlockDifficulty.Medium, BlockDifficulty.Hard));

            for (int number = 1; number <= 20; number++)
            {
                Assert.That(Describe(planner.PlanFor(number)), Is.EqualTo(Describe(planner.PlanFor(number))));
            }
        }

        [Test]
        public void DifferentNumbersPlanDifferentLevels()
        {
            LevelPlanner planner = Planner(Library(), 90f, Template(BlockDifficulty.Easy, BlockDifficulty.Medium, BlockDifficulty.Hard));

            int distinct = Enumerable.Range(1, 20).Select(n => Describe(planner.PlanFor(n))).Distinct().Count();

            Assert.That(distinct, Is.GreaterThan(5));
        }

        [Test]
        public void EachSlotGetsAFreshBlockOfItsDifficulty()
        {
            LevelPlanner planner = Planner(Library(), 90f, Template(BlockDifficulty.Easy, BlockDifficulty.Hard, BlockDifficulty.Easy));

            for (int number = 1; number <= 20; number++)
            {
                IReadOnlyList<PlannedBlock> blocks = planner.PlanFor(number).Blocks;

                Assert.That(blocks.Select(b => b.Block.Difficulty), Is.EqualTo(new[] { BlockDifficulty.Easy, BlockDifficulty.Hard, BlockDifficulty.Easy }));
                Assert.That(blocks[0].Block, Is.Not.SameAs(blocks[2].Block));
            }
        }

        [Test]
        public void AShortTemplateIsFollowedByTheNext()
        {
            LevelPlanner planner = Planner(Library(), 50f, Template(BlockDifficulty.Easy), Template(BlockDifficulty.Hard));

            for (int number = 1; number <= 20; number++)
            {
                IReadOnlyList<PlannedBlock> blocks = planner.PlanFor(number).Blocks;

                Assert.That(blocks, Has.Count.EqualTo(2));
                Assert.That(blocks[0].Block.Difficulty, Is.Not.EqualTo(blocks[1].Block.Difficulty));
            }
        }

        [Test]
        public void ABlockThatReadsOneWayIsNeverMirrored()
        {
            BlockConfig oneWay = Block(BlockDifficulty.Easy);
            oneWay.SetMirrorable(false);
            LevelPlanner planner = Planner(new[] { oneWay }, 30f, Template(BlockDifficulty.Easy));

            Assert.That(Enumerable.Range(1, 20).Any(n => planner.PlanFor(n).Blocks[0].Mirrored), Is.False);
        }

        [Test]
        public void SlotsWithNoBlocksEndTheLevelInsteadOfLooping()
        {
            LevelPlanner planner = Planner(new[] { Block(BlockDifficulty.Easy) }, 90f, Template(BlockDifficulty.Hard));

            Assert.That(planner.PlanFor(3).Blocks, Is.Empty);
        }

        private static LevelTemplate Template(params BlockDifficulty[] slots)
        {
            return new LevelTemplate("Test", slots);
        }

        private static string Describe(LevelPlan plan)
        {
            return string.Join(",", plan.Blocks.Select(b => b.Block.name + (b.Mirrored ? "~" : string.Empty)));
        }

        private BlockConfig[] Library()
        {
            return new[]
            {
                Block(BlockDifficulty.Easy), Block(BlockDifficulty.Easy),
                Block(BlockDifficulty.Medium), Block(BlockDifficulty.Medium),
                Block(BlockDifficulty.Hard), Block(BlockDifficulty.Hard),
            };
        }

        private LevelPlanner Planner(BlockConfig[] library, float length, params LevelTemplate[] templates)
        {
            return Planner(new LevelConfig[0], library, length, templates);
        }

        private LevelPlanner Planner(LevelConfig[] staticLevels, BlockConfig[] library, float length, params LevelTemplate[] templates)
        {
            LevelCatalog catalog = Create<LevelCatalog>();
            catalog.Set(staticLevels, library, templates, 10f, length);
            return new LevelPlanner(catalog);
        }

        private BlockConfig Block(BlockDifficulty difficulty)
        {
            BlockConfig block = Create<BlockConfig>();
            block.name = difficulty + "-" + _created.Count;
            block.Set(difficulty, 30f, new ObstaclePlacement[0]);
            return block;
        }

        private T Create<T>()
            where T : ScriptableObject
        {
            T created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }
    }
}
