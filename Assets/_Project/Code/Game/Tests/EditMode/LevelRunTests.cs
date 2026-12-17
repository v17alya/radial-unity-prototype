using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Game.Progress;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class LevelRunTests
    {
        private readonly List<Object> _created = new List<Object>();
        private ObstacleConfig _kind = null!;
        private LevelRoot _root = null!;
        private ObstacleField _field = null!;
        private FakeProgress _progress = null!;

        [SetUp]
        public void SetUp()
        {
            var template = new GameObject("Template");
            _created.Add(template);
            _kind = Create<ObstacleConfig>();
            _kind.SetPrefab(template.AddComponent<Obstacle>());
            var root = new GameObject("Level");
            _created.Add(root);
            _root = root.AddComponent<LevelRoot>();
            _field = new ObstacleField();
            _progress = new FakeProgress(1);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Obstacle obstacle in _root.GetComponentsInChildren<Obstacle>(true))
            {
                Object.DestroyImmediate(obstacle.gameObject);
            }

            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [Test]
        public void BlocksFollowTheRunUpOneAfterAnother()
        {
            LevelRun run = Run(Block(12f, new Vector2(1f, 2f)), Block(8f, new Vector2(-1f, 3f)));

            Obstacle[] built = _root.GetComponentsInChildren<Obstacle>();

            Assert.That(built, Has.Length.EqualTo(2));
            Assert.That(built[0].transform.position, Is.EqualTo(new Vector3(1f, 12f, 0f)));
            Assert.That(built[1].transform.position, Is.EqualTo(new Vector3(-1f, 25f, 0f)));
            Assert.That(run.FinishHeight, Is.EqualTo(30f));
        }

        [Test]
        public void TheNextLevelReusesThePooledObstacles()
        {
            LevelRun run = Run(Block(10f, new Vector2(0f, 1f), new Vector2(0f, 4f)));

            run.Next();

            Assert.That(_root.GetComponentsInChildren<Obstacle>(true), Has.Length.EqualTo(2));
            Assert.That(_root.GetComponentsInChildren<Obstacle>(false), Has.Length.EqualTo(2));
            Assert.That(run.Number, Is.EqualTo(2));
            Assert.That(_progress.Level, Is.EqualTo(2));
        }

        [Test]
        public void ARunStartsAtTheSavedLevel()
        {
            _progress.Level = 2;

            LevelRun run = Run(Block(10f, new Vector2(0f, 1f)));

            Assert.That(run.Number, Is.EqualTo(2));
        }

        [Test]
        public void AMirroredBlockIsBuiltFlipped()
        {
            BlockConfig block = Block(10f, new Vector2(1.5f, 2f));
            LevelCatalog catalog = Create<LevelCatalog>();
            catalog.Set(new LevelConfig[0], new[] { block }, new[] { new LevelTemplate("One", new[] { BlockDifficulty.Easy }) }, 10f, 5f);
            var planner = new LevelPlanner(catalog);
            int mirroredLevel = Enumerable.Range(1, 50).First(n => planner.PlanFor(n).Blocks[0].Mirrored);
            _progress.Level = mirroredLevel;

            new LevelRun(planner, _progress, new ObstaclePool(_root), _field, _root);

            Assert.That(_root.GetComponentInChildren<Obstacle>().transform.position.x, Is.EqualTo(-1.5f));
        }

        private LevelRun Run(params BlockConfig[] blocks)
        {
            LevelConfig level = Create<LevelConfig>();
            level.Set(10f, blocks);
            LevelCatalog catalog = Create<LevelCatalog>();
            catalog.Set(new[] { level, level }, new BlockConfig[0], new LevelTemplate[0], 10f, 1f);
            return new LevelRun(new LevelPlanner(catalog), _progress, new ObstaclePool(_root), _field, _root);
        }

        private BlockConfig Block(float length, params Vector2[] positions)
        {
            BlockConfig block = Create<BlockConfig>();
            var placements = new List<ObstaclePlacement>();
            foreach (Vector2 position in positions)
            {
                placements.Add(new ObstaclePlacement(_kind, position, 0f, new List<ObstacleBehaviour>()));
            }

            block.Set(BlockDifficulty.Easy, length, placements);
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
