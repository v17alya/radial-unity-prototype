using System.Collections.Generic;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Debris;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// What the vortex does to obstacles on each physics step: pieces at its edge break off and fly into it,
    /// and every piece that reaches the core is swallowed. Free obstacles nearby are drawn in and turned as a whole. It works along the whole way it made since the last
    /// step, so the fastest swipe clears a lane as wide as the vortex. What it cuts off floats on by itself.
    /// </summary>
    public sealed class VortexAttractor : IFixedTickable
    {
        private const int MaxHits = 1024;

        private readonly VortexConfig _config;
        private readonly VortexController _vortex;
        private readonly DebrisSystem _debris;
        private readonly LoosePieces _loose;
        private readonly BalloonFlight _flight;
        private readonly RunScore _score;
        private readonly Collider[] _hits = new Collider[MaxHits];
        private readonly PieceOwners _owners = new PieceOwners();
        private readonly List<Material> _materials = new List<Material>(4);
        private readonly List<Fracturable> _cut = new List<Fracturable>();
        private readonly List<int> _alone = new List<int>();
        private Vector3 _previousCenter;
        private bool _isPulling;

        public VortexAttractor(VortexConfig config, VortexController vortex, DebrisSystem debris, LoosePieces loose, BalloonFlight flight, RunScore score)
        {
            _config = config;
            _vortex = vortex;
            _debris = debris;
            _loose = loose;
            _flight = flight;
            _score = score;
        }

        public void FixedTick(float deltaTime)
        {
            Vector3 center = _vortex.WorldPosition;

            // The vortex works only while the balloon climbs: before the launch, after a pop and past the finish
            // nothing breaks off or is eaten, and what already broke off comes to rest.
            bool wasPulling = _isPulling;
            _isPulling = _flight.IsFlying && _vortex.IsPlaced;
            if (_isPulling)
            {
                Vector3 from = wasPulling ? _previousCenter : center;
                float power = _vortex.Power;
                Detach(from, center, power);
                Swallow(from, center, power);
                Split();
                PullBodies(center, power);
            }

            _previousCenter = center;
            _loose.Advance(center, _isPulling ? _vortex.Power : 0f, deltaTime);
        }

        private void Detach(Vector3 from, Vector3 to, float power)
        {
            int count = Physics.OverlapCapsuleNonAlloc(from, to, _config.DetachRadius * power, _hits, GameLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = _hits[i];
                if (_owners.TryGet(hit, out Fracturable? owner) && owner!.TryGetPiece(hit, out int piece) && !owner.IsDetached(piece))
                {
                    Loosen(owner, piece, hit);
                    NoteCut(owner);
                }
            }
        }

        private void Swallow(Vector3 from, Vector3 to, float power)
        {
            int count = Physics.OverlapCapsuleNonAlloc(from, to, _config.CoreRadius * power, _hits, GameLayers.PieceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = _hits[i];
                if (!_owners.TryGet(hit, out Fracturable? owner) || !owner!.TryGetPiece(hit, out int piece))
                {
                    continue;
                }

                Matrix4x4 world = owner.Capture(piece);
                NoteCut(owner);
                Mesh mesh = owner.PieceMesh(piece);
                owner.GetPieceMaterials(piece, _materials);
                for (int submesh = 0; submesh < _materials.Count; submesh++)
                {
                    _debris.Spawn(world, mesh, submesh, _materials[submesh]);
                }

                _score.Add(world.GetPosition());
            }
        }

        private void NoteCut(Fracturable owner)
        {
            if (!_cut.Contains(owner))
            {
                _cut.Add(owner);
            }
        }

        private void Split()
        {
            for (int i = 0; i < _cut.Count; i++)
            {
                _cut[i].SplitChunks(_alone);
                for (int j = 0; j < _alone.Count; j++)
                {
                    Loosen(_cut[i], _alone[j], _cut[i].PieceCollider(_alone[j]));
                }
            }

            _cut.Clear();
        }

        // A piece leaves with the speed its obstacle had there.
        private void Loosen(Fracturable owner, int piece, Collider collider)
        {
            Rigidbody body = collider.attachedRigidbody;
            Vector3 velocity = body != null ? body.GetPointVelocity(collider.transform.position) : Vector3.zero;
            _loose.Add(owner.Detach(piece), collider, velocity);
        }

        // Each piece in reach is pulled where it is, so an obstacle turns its near side to the vortex, and a heavy
        // one that is mostly out of reach hardly moves.
        private void PullBodies(Vector3 center, float power)
        {
            int count = Physics.OverlapSphereNonAlloc(center, _config.BodyPullRadius, _hits, GameLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Rigidbody body = _hits[i].attachedRigidbody;
                if (body == null || body.isKinematic)
                {
                    continue;
                }

                Vector3 position = _hits[i].transform.position;
                Vector3 offset = center - position;
                offset.z = 0f;
                float strength = 1f - Mathf.InverseLerp(_config.DetachRadius, _config.BodyPullRadius, offset.magnitude);
                body.AddForceAtPosition(offset.normalized * (_config.BodyPullAcceleration * power * strength * Fracturable.PieceMass), position);
            }
        }
    }
}
