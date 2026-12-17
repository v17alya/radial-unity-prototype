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
    /// What the vortex does to obstacles on each physics step: every piece that touches the core is swallowed,
    /// and loose obstacles within the pull radius are drawn in and spun, so they tilt before they touch.
    /// </summary>
    public sealed class VortexAttractor : IFixedTickable
    {
        private const int MaxHits = 512;

        private readonly VortexConfig _config;
        private readonly VortexController _vortex;
        private readonly DebrisSystem _debris;
        private readonly Collider[] _hits = new Collider[MaxHits];
        private readonly Dictionary<Collider, Fracturable?> _owners = new Dictionary<Collider, Fracturable?>();
        private readonly HashSet<Rigidbody> _pulled = new HashSet<Rigidbody>();
        private readonly List<Material> _materials = new List<Material>(4);


        private readonly BalloonFlight _flight;

        public VortexAttractor(VortexConfig config, VortexController vortex, DebrisSystem debris, BalloonFlight flight)
        {
            _flight = flight;
            _config = config;
            _vortex = vortex;
            _debris = debris;
        }

        /// <summary>
        /// Raised for every swallowed piece, with the piece's world position at that moment.
        /// </summary>
        public event Action<Vector3>? FragmentSwallowed;

        public void FixedTick(float deltaTime)
        {
            // A popped balloon ends the run: nothing more is eaten or scored until the retry.
            if (_flight.IsPopped)
            {
                return;
            }

            Vector3 center = _vortex.WorldPosition;
            Swallow(center);
            Pull(center);
        }

        private void Swallow(Vector3 center)
        {
            int count = Physics.OverlapSphereNonAlloc(center, _config.CoreRadius * _vortex.Power, _hits, GameLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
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

        private void Pull(Vector3 center)
        {
            float radius = _config.PullRadius;
            int count = Physics.OverlapSphereNonAlloc(center, radius, _hits, GameLayers.ObstacleMask, QueryTriggerInteraction.Ignore);
            _pulled.Clear();
            for (int i = 0; i < count; i++)
            {
                Rigidbody? body = _hits[i].attachedRigidbody;
                if (body == null || body.isKinematic || !_pulled.Add(body))
                {
                    continue;
                }

                Vector3 offset = center - body.worldCenterOfMass;
                offset.z = 0f;
                float distance = offset.magnitude;
                if (distance < 0.001f || distance > radius)
                {
                    continue;
                }

                float strength = 1f - Mathf.InverseLerp(_config.CoreRadius, radius, distance);
                Vector3 inward = offset / distance;
                var around = new Vector3(-inward.y, inward.x, 0f);

                // The pull holds on from the rim; the swirl only takes over close to the core.
                float power = _vortex.Power;
                Vector3 acceleration = (inward * (_config.PullAcceleration * power * Mathf.Sqrt(strength))) + (around * (_config.SwirlAcceleration * power * strength));

                // Inside the pull the vortex is all the body feels: gravity fades out, and any speed away from the
                // centre, relative to the moving vortex, is taken back, so the swirl never flings it clear.
                Vector3 relative = body.linearVelocity - _vortex.Velocity;
                float outward = -Vector3.Dot(relative, inward);
                if (outward > 0f)
                {
                    acceleration += inward * (outward * _config.OutwardDamping * strength);
                }

                body.AddForce(acceleration - (Physics.gravity * strength), ForceMode.Acceleration);
                body.AddTorque(Vector3.forward * (_config.SpinAcceleration * strength), ForceMode.Acceleration);
            }
        }

        // A collider's owner is looked up once and cached: pooled obstacles keep their colliders for good.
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
