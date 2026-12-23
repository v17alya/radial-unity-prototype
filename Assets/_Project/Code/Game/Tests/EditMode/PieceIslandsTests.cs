using System.Collections.Generic;
using NUnit.Framework;
using RadialPrototype.Game.Fracture;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class PieceIslandsTests
    {
        private const float Cell = 0.2f;

        private readonly List<int> _sizes = new List<int>();

        [Test]
        public void ARowCutInTheMiddleIsTwoIslands()
        {
            PieceIslands islands = Row(5);

            IReadOnlyList<int> found = islands.Find(new[] { 0, 0, -1, 0, 0 }, _sizes);

            Assert.That(_sizes, Is.EqualTo(new[] { 2, 2 }));
            Assert.That(found, Is.EqualTo(new[] { 0, 0, -1, 1, 1 }));
        }

        [Test]
        public void PiecesThatMeetAtACornerHoldTogether()
        {
            var islands = new PieceIslands(new[] { Vector3.zero, new Vector3(Cell, Cell, 0f) }, Cell);

            islands.Find(new[] { 0, 0 }, _sizes);

            Assert.That(_sizes, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void NeighboursOnDifferentBodiesStayApart()
        {
            PieceIslands islands = Row(3);

            islands.Find(new[] { 0, 1, 1 }, _sizes);

            Assert.That(_sizes, Is.EqualTo(new[] { 1, 2 }));
        }

        private static PieceIslands Row(int count)
        {
            var centers = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                centers[i] = new Vector3(i * Cell, 0f, 0f);
            }

            return new PieceIslands(centers, Cell);
        }
    }
}
