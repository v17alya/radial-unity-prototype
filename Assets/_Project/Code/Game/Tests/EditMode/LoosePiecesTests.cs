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
            _loose.Add(_piece.transform, _collider, Vector3.zero);

            Run(Vector3.zero, 1f, 10);

            Assert.That(_piece.transform.position.x, Is.LessThan(_config.DetachRadius - 0.1f));
        }

        [Test]
        public void APieceOutsideThePullStaysPut()
        {
            _piece.transform.position = new Vector3(_config.PullRadius + 1f, 0f, 0f);
            _loose.Add(_piece.transform, _collider, Vector3.zero);

            Run(Vector3.zero, 1f, 10);

            Assert.That(_piece.transform.position, Is.EqualTo(new Vector3(_config.PullRadius + 1f, 0f, 0f)));
        }

        [Test]
        public void ThePullSpeedsAPieceUp()
        {
            _piece.transform.position = new Vector3(_config.DetachRadius, 0f, 0f);
            _loose.Add(_piece.transform, _collider, Vector3.zero);

            Run(Vector3.zero, 1f, 1);
            float first = _config.DetachRadius - _piece.transform.position.x;
            float before = _piece.transform.position.x;
            Run(Vector3.zero, 1f, 1);

            Assert.That(before - _piece.transform.position.x, Is.GreaterThan(first));
        }

        [Test]
        public void APieceLeftBehindDriftsOnAndSettles()
        {
            _piece.transform.position = new Vector3(_config.DetachRadius, 0f, 0f);
            _loose.Add(_piece.transform, _collider, Vector3.zero);
            Run(Vector3.zero, 1f, 3);
            Vector3 left = _piece.transform.position;

            Run(Vector3.zero, 0f, 500);
            Vector3 rest = _piece.transform.position;
            Run(Vector3.zero, 0f, 10);

            Assert.That(Vector3.Distance(rest, left), Is.InRange(0.1f, 2.5f));
            Assert.That(Vector3.Distance(_piece.transform.position, rest), Is.LessThan(1e-3f));
        }

        [Test]
        public void ASwallowedPieceLeavesTheList()
        {
            _loose.Add(_piece.transform, _collider, Vector3.zero);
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
