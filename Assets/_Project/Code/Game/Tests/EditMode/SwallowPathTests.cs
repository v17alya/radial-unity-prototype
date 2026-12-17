using NUnit.Framework;
using RadialPrototype.Game.Debris;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class SwallowPathTests
    {
        private const float Turns = 1.25f;
        private const float Radius = 1.2f;
        private const float Depth = 2.5f;
        private static readonly Vector3 s_start = new Vector3(0.6f, 0.2f, 0.1f);

        [Test]
        public void APieceStartsWhereItWasSwallowed()
        {
            Assert.That(SwallowPath.Offset(s_start, 0f, Turns, Radius, Depth), Is.EqualTo(s_start));
            Assert.That(SwallowPath.Scale(0f), Is.EqualTo(1f));
        }

        [Test]
        public void APieceEndsAtTheFunnelsBottomAndGone()
        {
            Vector3 end = SwallowPath.Offset(s_start, 1f, Turns, Radius, Depth);

            Assert.That(new Vector2(end.x, end.y).magnitude, Is.LessThan(1e-5f));
            Assert.That(end.z, Is.EqualTo(Depth).Within(1e-5f));
            Assert.That(SwallowPath.Scale(1f), Is.Zero);
        }

        [Test]
        public void APieceOnlyClosesInAndNeverRisesBack()
        {
            float previousRadius = float.MaxValue;
            float previousDepth = float.MinValue;
            for (int step = 1; step <= 40; step++)
            {
                Vector3 offset = SwallowPath.Offset(s_start, step / 40f, Turns, Radius, Depth);
                float radius = new Vector2(offset.x, offset.y).magnitude;
                Assert.That(radius, Is.LessThanOrEqualTo(previousRadius + 1e-5f));
                Assert.That(offset.z, Is.GreaterThanOrEqualTo(previousDepth - 1e-5f));
                previousRadius = radius;
                previousDepth = offset.z;
            }
        }

        [Test]
        public void APieceStaysInFrontOfTheWall()
        {
            for (int step = 0; step <= 40; step++)
            {
                Vector3 offset = SwallowPath.Offset(s_start, step / 40f, Turns, Radius, Depth);
                float wall = SwallowPath.WallDepth(new Vector2(offset.x, offset.y).magnitude, Radius, Depth);
                Assert.That(offset.z, Is.LessThanOrEqualTo(wall + 1e-4f));
            }
        }
    }
}
