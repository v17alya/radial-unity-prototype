using NUnit.Framework;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Obstacles;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class ObstacleTests
    {
        private static readonly Vector3 s_placed = new Vector3(1f, 5f, 0f);
        private static readonly Quaternion s_placedRotation = Quaternion.Euler(0f, 0f, 10f);

        private GameObject _root = null!;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Obstacle");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void APoseIsThePlacementPlusTheBehaviours()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();
            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[] { new Rotate(20f, 0f), new Slide(new Vector2(0f, 2f), 2f, 0f) }, false);

            (Vector3 position, Quaternion rotation) = obstacle.PoseAt(1f);

            Assert.That(Vector3.Distance(position, new Vector3(1f, 7f, 0f)), Is.LessThan(1e-4f));
            Assert.That(Quaternion.Angle(rotation, Quaternion.Euler(0f, 0f, 30f)), Is.LessThan(1e-3f));
        }

        [Test]
        public void AMovingObstacleGetsAKinematicBody()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();

            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[] { new Rotate() }, false);

            Assert.That(obstacle.IsMoving, Is.True);
            Assert.That(_root.GetComponent<Rigidbody>().isKinematic, Is.True);
        }

        [Test]
        public void AnEdibleObstacleFloatsFreeUntilSomethingMovesIt()
        {
            _root.AddComponent<Fracturable>();
            Obstacle obstacle = _root.AddComponent<Obstacle>();

            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[0], false);
            Rigidbody body = _root.GetComponent<Rigidbody>();

            Assert.That(body.isKinematic, Is.False);
            Assert.That(body.useGravity, Is.False);

            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[] { new Rotate() }, false);

            Assert.That(body.isKinematic, Is.True);
        }

        [Test]
        public void ADarkObstacleStandsStill()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();

            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[0], false);

            Assert.That(_root.TryGetComponent(out Rigidbody _), Is.False);
        }

        [Test]
        public void RestartPutsAKnockedObstacleBack()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();
            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[0], false);
            _root.transform.SetPositionAndRotation(new Vector3(-4f, 0f, 0f), Quaternion.identity);
            _root.SetActive(false);

            obstacle.Restart(0f);

            Assert.That(_root.activeSelf, Is.True);
            Assert.That(_root.transform.position, Is.EqualTo(new Vector3(1f, 5f, 0f)));
            Assert.That(Quaternion.Angle(_root.transform.rotation, Quaternion.Euler(0f, 0f, 10f)), Is.LessThan(1e-3f));
        }

        [Test]
        public void StoreTakesTheObstacleOutOfPlay()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();
            obstacle.Place(s_placed, s_placedRotation, new ObstacleBehaviour[0], false);

            obstacle.Store();

            Assert.That(_root.activeSelf, Is.False);
        }

        [Test]
        public void AMirroredObstacleMovesTheOtherWay()
        {
            Obstacle obstacle = _root.AddComponent<Obstacle>();
            obstacle.Place(s_placed, Quaternion.identity, new ObstacleBehaviour[] { new Rotate(20f, 0f), new Slide(new Vector2(2f, 1f), 2f, 0f) }, true);

            (Vector3 position, Quaternion rotation) = obstacle.PoseAt(1f);

            Assert.That(position, Is.EqualTo(s_placed + new Vector3(-2f, 1f, 0f)));
            Assert.That(Mathf.DeltaAngle(rotation.eulerAngles.z, -20f), Is.EqualTo(0f).Within(1e-3f));
        }
    }
}
