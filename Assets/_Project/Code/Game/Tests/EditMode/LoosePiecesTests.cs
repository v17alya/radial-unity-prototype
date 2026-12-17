using NUnit.Framework;
using RadialPrototype.Game.Vortex;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class LoosePiecesTests
    {
        private const float Step = 0.02f;

        private VortexConfig _config = null!;
        private LoosePieces _loose = null!;
        private GameObject _piece = null!;
        private BoxCollider _collider = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<VortexConfig>();
            _loose = new LoosePieces(_config);
            _piece = new GameObject("Piece");
            _collider = _piece.AddComponent<BoxCollider>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_piece);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void APieceInThePullDriftsTowardsTheVortex()
        {
            _piece.transform.position = new Vector3(_config.DetachRadius, 0f, 0f);
            _loose.Add(_piece.transform, _collider);

            Run(Vector3.zero, 1f, 10);

            Assert.That(_piece.transform.position.x, Is.LessThan(_config.DetachRadius - 0.1f));
        }

        [Test]
        public void APieceOutsideThePullStaysPut()
        {
            _piece.transform.position = new Vector3(_config.PullRadius + 1f, 0f, 0f);
            _loose.Add(_piece.transform, _collider);

            Run(Vector3.zero, 1f, 10);

            Assert.That(_piece.transform.position, Is.EqualTo(new Vector3(_config.PullRadius + 1f, 0f, 0f)));
        }

        [Test]
        public void APieceLeftBehindStopsWithinAShortWay()
        {
            _piece.transform.position = new Vector3(_config.DetachRadius, 0f, 0f);
            _loose.Add(_piece.transform, _collider);
            Run(Vector3.zero, 1f, 5);
            Vector3 left = _piece.transform.position;

            Run(Vector3.zero, 0f, 50);
            Vector3 rest = _piece.transform.position;
            Run(Vector3.zero, 0f, 10);

            Assert.That(Vector3.Distance(rest, left), Is.LessThan(0.3f));
            Assert.That(_piece.transform.position, Is.EqualTo(rest));
        }

        [Test]
        public void ASwallowedPieceLeavesTheList()
        {
            _loose.Add(_piece.transform, _collider);
            _collider.enabled = false;

            Run(Vector3.zero, 1f, 1);

            Assert.That(_loose.Count, Is.Zero);
        }

        private void Run(Vector3 center, float power, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                _loose.Advance(center, power, Step);
            }
        }
    }
}
