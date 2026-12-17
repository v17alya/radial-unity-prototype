using System;
using System.Collections.Generic;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Debris;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Shared.Ticking;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// What the vortex does to obstacles on each physics step: pieces at its edge break off and slide into it,
    /// and every piece that reaches the core is swallowed. It never pulls a whole obstacle, so falling ones
    /// keep falling while they lose pieces.
    /// </summary>
    public sealed class VortexAttractor : IFixedTickable
    {
        private const int MaxHits = 512;

        private readonly VortexConfig _config;
        private readonly VortexController _vortex;
        private readonly DebrisSystem _debris;
        private readonly LoosePieces _loose;
        private readonly BalloonFlight _flight;
        private readonly Collider[] _hits = new Collider[MaxHits];
        private readonly Dictionary<Collider, Fracturable?> _owners = new Dictionary<Collider, Fracturable?>();
        private readonly List<Material> _materials = new List<Material>(4);

        public VortexAttractor(VortexConfig config, VortexController vortex, DebrisSystem debris, LoosePieces loose, BalloonFlight flight)
        {
            _config = config;
            _vortex = vortex;
            _debris = debris;
            _loose = loose;
            _flight = flight;
        }

        /// <summary>
        /// Raised for every swallowed piece, with the piece's world position at that moment.
        /// </summary>
        public event Action<Vector3>? FragmentSwallowed;

        public void FixedTick(float deltaTime)
        {
            Vector3 center = _vortex.WorldPosition;

            // The vortex works only while the balloon climbs: before the launch, after a pop and past the finish
            // nothing breaks off or is eaten, and what already broke off comes to rest.
            float power = _flight.IsFlying ? _vortex.Power : 0f;
            if (power > 0f)
            {
                Detach(center, power);
                Swallow(center, power);
            }

            _loose.Advance(center, power, deltaTime);
        }

        private void Detach(Vector3 center, float power)
        {
            int count = Physics.OverlapSphereNonAlloc(center, _config.DetachRadius * power, _hits, GameLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = _hits[i];
                if (TryGetOwner(hit, out Fracturable? owner) && owner!.TryGetPiece(hit, out int piece) && !owner.IsDetached(piece))
                {
                    _loose.Add(owner.Detach(piece), hit);
                }
            }
        }

        private void Swallow(Vector3 center, float power)
        {
            int count = Physics.OverlapSphereNonAlloc(center, _config.CoreRadius * power, _hits, GameLayers.PieceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = _hits[i];
                if (!TryGetOwner(hit, out Fracturable? owner) || !owner!.TryGetPiece(hit, out int piece))
                {
                    continue;
                }

                Matrix4x4 world = owner.Capture(piece);
                Mesh mesh = owner.PieceMesh(piece);
                owner.GetPieceMaterials(piece, _materials);
                for (int submesh = 0; submesh < _materials.Count; submesh++)
                {
                    _debris.Spawn(world, mesh, submesh, _materials[submesh]);
                }

                FragmentSwallowed?.Invoke(world.GetPosition());
            }
        }

        // A collider's owner is looked up once and cached, while the piece still sits in its obstacle: a broken-off
        // piece has left the obstacle's hierarchy, and pooled obstacles keep their colliders for good.
        private bool TryGetOwner(Collider collider, out Fracturable? owner)
        {
            if (!_owners.TryGetValue(collider, out owner))
            {
                owner = collider.GetComponentInParent<Fracturable>();
                _owners.Add(collider, owner);
            }

            return owner != null;
        }
    }
}
