using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Editor.Levels;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Obstacles;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Tests
{
    public sealed class BlockAuthoringTests
    {
        private const string BlockPath = "Assets/_Project/BlockAuthoringTests.asset";

        private GameObject _scene;

        [SetUp]
        public void SetUp()
        {
            _scene = new GameObject("Authoring");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_scene);
            AssetDatabase.DeleteAsset(BlockPath);
        }

        [Test]
        public void ABlockSurvivesTheTripThroughTheScene()
        {
            ObstacleConfig kind = AnyKind();
            BlockConfig block = ScriptableObject.CreateInstance<BlockConfig>();
            block.Set(BlockDifficulty.Medium, 20f, new[]
            {
                new ObstaclePlacement(kind, new Vector2(1.5f, 4f), 30f, new List<ObstacleBehaviour> { new Rotate(45f, 10f) }),
                new ObstaclePlacement(kind, new Vector2(-1f, 12f), -90f, new List<ObstacleBehaviour>()),
            });
            AssetDatabase.CreateAsset(block, BlockPath);
            BlockAuthoring authoring = _scene.AddComponent<BlockAuthoring>();
            authoring.SetBlock(block);

            BlockAuthoringTool.Load(authoring);
            block.SetPlacements(new ObstaclePlacement[0]);
            List<string> skipped = BlockAuthoringTool.Save(authoring);

            Assert.That(skipped, Is.Empty);
            Assert.That(block.Placements, Has.Count.EqualTo(2));
            Assert.That(block.Placements[0].Obstacle, Is.SameAs(kind));
            Assert.That(block.Placements[0].Position, Is.EqualTo(new Vector2(1.5f, 4f)));
            Assert.That(block.Placements[0].Angle, Is.EqualTo(30f).Within(1e-3f));
            Assert.That(block.Placements[0].Behaviours, Has.Count.EqualTo(1).And.All.InstanceOf<Rotate>());
            Assert.That(block.Placements[1].Angle, Is.EqualTo(-90f).Within(1e-3f));
            Assert.That(block.Placements[1].Behaviours, Is.Empty);
        }

        private static ObstacleConfig AnyKind()
        {
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(ObstacleConfig)}"))
            {
                ObstacleConfig kind = AssetDatabase.LoadAssetAtPath<ObstacleConfig>(AssetDatabase.GUIDToAssetPath(guid));
                if (kind != null && kind.Prefab != null)
                {
                    return kind;
                }
            }

            Assert.Inconclusive("No ObstacleConfig asset with a prefab in the project.");
            return null;
        }
    }
}
