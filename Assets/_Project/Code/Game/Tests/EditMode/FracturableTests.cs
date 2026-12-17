using System;
using NUnit.Framework;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Playfield;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RadialPrototype.Game.Tests
{
    public sealed class FracturableTests
    {
        private GameObject _root = null!;
        private Fracturable _fracturable = null!;
        private MeshRenderer _whole = null!;
        private MeshRenderer[] _renderers = Array.Empty<MeshRenderer>();
        private BoxCollider[] _colliders = Array.Empty<BoxCollider>();

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Obstacle");
            _fracturable = _root.AddComponent<Fracturable>();
            _whole = new GameObject("Model").AddComponent<MeshRenderer>();
            _whole.transform.SetParent(_root.transform, false);
            var filters = new MeshFilter[3];
            _renderers = new MeshRenderer[3];
            _colliders = new BoxCollider[3];
            for (int i = 0; i < 3; i++)
            {
                var piece = new GameObject($"Piece_{i}");
                piece.transform.SetParent(_root.transform, false);
                piece.transform.localPosition = new Vector3(i * 0.5f, 0f, 0f);
                filters[i] = piece.AddComponent<MeshFilter>();
                _renderers[i] = piece.AddComponent<MeshRenderer>();
                _renderers[i].enabled = false;
                _colliders[i] = piece.AddComponent<BoxCollider>();
            }

            _fracturable.SetBakedPieces(new Renderer[] { _whole }, filters, _renderers, _colliders);
            _fracturable.Restore();
        }

        [TearDown]
        public void TearDown()
        {
            // A detached piece has left the root, so it goes on its own.
            foreach (BoxCollider collider in _colliders)
            {
                Object.DestroyImmediate(collider.gameObject);
            }

            Object.DestroyImmediate(_root);
        }

        [Test]
        public void TheWholeModelShowsUntilTheFirstCapture()
        {
            Assert.That(_whole.enabled, Is.True);
            Assert.That(_renderers, Has.All.Property(nameof(Renderer.enabled)).False);
            Assert.That(_fracturable.TryGetPiece(_colliders[1], out int piece), Is.True);
            Assert.That(piece, Is.EqualTo(1));
        }

        [Test]
        public void ACapturedPieceLeavesAndTheRestShowInstead()
        {
            Matrix4x4 world = _fracturable.Capture(1);

            Assert.That(_fracturable.AliveCount, Is.EqualTo(2));
            Assert.That(_fracturable.IsBroken, Is.True);
            Assert.That(_whole.enabled, Is.False);
            Assert.That(_renderers[0].enabled && _renderers[2].enabled, Is.True);
            Assert.That(_renderers[1].enabled || _colliders[1].enabled, Is.False);
            Assert.That(_fracturable.TryGetPiece(_colliders[1], out _), Is.False);
            Assert.That(world.GetPosition(), Is.EqualTo(new Vector3(0.5f, 0f, 0f)));
        }

        [Test]
        public void TheLastPieceClearsTheObstacle()
        {
            int cleared = 0;
            _fracturable.Cleared += _ => cleared++;

            _fracturable.Capture(0);
            _fracturable.Capture(1);
            _fracturable.Capture(2);

            Assert.That(cleared, Is.EqualTo(1));
            Assert.That(_root.activeSelf, Is.False);
        }

        [Test]
        public void RestorePutsEveryPieceBack()
        {
            _fracturable.Capture(0);
            _fracturable.Capture(2);

            _fracturable.Restore();

            Assert.That(_fracturable.AliveCount, Is.EqualTo(3));
            Assert.That(_fracturable.IsBroken, Is.False);
            Assert.That(_whole.enabled, Is.True);
            Assert.That(_colliders, Has.All.Property(nameof(Collider.enabled)).True);
            Assert.That(_renderers, Has.All.Property(nameof(Renderer.enabled)).False);
        }

        [Test]
        public void ADetachedPieceLeavesTheObstacleButStaysAlive()
        {
            _root.transform.position = new Vector3(0f, 3f, 0f);

            Transform piece = _fracturable.Detach(1);

            Assert.That(piece.parent, Is.Null);
            Assert.That(piece.position, Is.EqualTo(new Vector3(0.5f, 3f, 0f)));
            Assert.That(piece.gameObject.layer, Is.EqualTo(GameLayers.LoosePiece));
            Assert.That(_fracturable.IsDetached(1), Is.True);
            Assert.That(_fracturable.TryGetPiece(_colliders[1], out _), Is.True);
            Assert.That(_fracturable.AliveCount, Is.EqualTo(3));
            Assert.That(_whole.enabled, Is.False);
            Assert.That(_renderers, Has.All.Property(nameof(Renderer.enabled)).True);
        }

        [Test]
        public void RestoreBringsADetachedPieceHome()
        {
            Transform piece = _fracturable.Detach(2);
            piece.SetPositionAndRotation(new Vector3(9f, 9f, 0f), Quaternion.Euler(0f, 0f, 45f));
            _fracturable.Capture(2);

            _fracturable.Restore();

            Assert.That(piece.parent, Is.EqualTo(_root.transform));
            Assert.That(piece.localPosition, Is.EqualTo(new Vector3(1f, 0f, 0f)));
            Assert.That(piece.localRotation, Is.EqualTo(Quaternion.identity));
            Assert.That(piece.gameObject.layer, Is.EqualTo(GameLayers.Obstacle));
            Assert.That(_fracturable.IsDetached(2), Is.False);
        }
    }
}
