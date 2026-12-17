using NUnit.Framework;
using RadialPrototype.Game.Obstacles;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class ObstacleBehaviourTests
    {
        [Test]
        public void RotateTurnsAtItsSpeedFromItsPhase()
        {
            var pose = default(ObstaclePose);

            new Rotate(90f, 30f).Apply(2f, ref pose);

            Assert.That(pose.Angle, Is.EqualTo(210f).Within(1e-4f));
        }

        [Test]
        public void SlideReachesItsOffsetHalfwayAndComesBack()
        {
            var slide = new Slide(new Vector2(2f, 1f), 4f, 0f);

            Assert.That(PoseOf(slide, 0f).Offset, Is.EqualTo(Vector2.zero));
            Assert.That(Vector2.Distance(PoseOf(slide, 2f).Offset, new Vector2(2f, 1f)), Is.LessThan(1e-4f));
            Assert.That(PoseOf(slide, 4f).Offset.magnitude, Is.LessThan(1e-4f));
        }

        [Test]
        public void SwingStaysWithinItsAmplitude()
        {
            var swing = new Swing(30f, 2f, 0f);

            for (float t = 0f; t < 4f; t += 0.05f)
            {
                Assert.That(Mathf.Abs(PoseOf(swing, t).Angle), Is.LessThanOrEqualTo(30f + 1e-4f));
            }

            Assert.That(PoseOf(swing, 0.5f).Angle, Is.EqualTo(30f).Within(1e-4f));
        }

        [Test]
        public void BehavioursAddUp()
        {
            var pose = default(ObstaclePose);

            new Rotate(10f, 0f).Apply(1f, ref pose);
            new Swing(30f, 2f, 0f).Apply(0.5f, ref pose);

            Assert.That(pose.Angle, Is.EqualTo(40f).Within(1e-4f));
        }

        private static ObstaclePose PoseOf(ObstacleBehaviour behaviour, float time)
        {
            var pose = default(ObstaclePose);
            behaviour.Apply(time, ref pose);
            return pose;
        }
    }
}
