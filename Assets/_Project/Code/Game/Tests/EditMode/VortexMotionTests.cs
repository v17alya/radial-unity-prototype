using NUnit.Framework;
using RadialPrototype.Game.Vortex;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class VortexMotionTests
    {
        private const float Frame = 1f / 60f;
        private static readonly Rect s_area = new Rect(-2f, 0f, 4f, 6f);

        [Test]
        public void PlaceKeepsThePointInsideTheArea()
        {
            var motion = new VortexMotion(16f);

            motion.Place(new Vector2(10f, -3f), s_area);

            Assert.That(motion.Position, Is.EqualTo(new Vector2(2f, 0f)));
        }

        [Test]
        public void DragStopsTheTargetAtTheEdge()
        {
            var motion = new VortexMotion(16f);
            motion.Place(Vector2.one, s_area);

            motion.Drag(new Vector2(5f, 10f));

            Assert.That(motion.Target, Is.EqualTo(new Vector2(2f, 6f)));
        }

        [Test]
        public void TickReachesTheTargetWithoutOvershoot()
        {
            var motion = new VortexMotion(16f);
            motion.Place(new Vector2(-1f, 3f), s_area);
            motion.Drag(new Vector2(2f, 0f));

            float previous = motion.Position.x;
            for (int i = 0; i < 60; i++)
            {
                motion.Tick(Frame);
                Assert.That(motion.Position.x, Is.GreaterThanOrEqualTo(previous).And.LessThanOrEqualTo(1f));
                previous = motion.Position.x;
            }

            Assert.That(motion.Position.x, Is.EqualTo(1f).Within(0.01f));
        }

        [Test]
        public void ALongFrameDoesNotOvershoot()
        {
            var motion = new VortexMotion(16f);
            motion.Place(Vector2.zero, s_area);
            motion.Drag(new Vector2(1f, 2f));

            motion.Tick(1f);

            Assert.That(motion.Position.x, Is.LessThanOrEqualTo(1f));
            Assert.That(motion.Position.y, Is.LessThanOrEqualTo(2f));
        }
    }
}
