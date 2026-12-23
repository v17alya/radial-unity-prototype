using System.Collections.Generic;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// Pieces broken off their obstacles. The vortex pulls them in faster and faster; one it leaves behind keeps
    /// its speed, drifts a little and settles, still in the balloon's way, until the vortex comes back for it.
    /// They move by this code, not by physics, so they never fly off far.
    /// </summary>
    public sealed class LoosePieces : IRestartable
    {
        // The pull at the pull radius, as a share of the pull at the core's edge.
        private const float EdgePull = 0.25f;

        // How fast a piece left behind stops turning, as a share of how fast it starts, per second.
        private const float DriftSpinLoss = 1f;
        private const float PullSpinGain = 4f;

        private readonly VortexConfig _config;
        private readonly List<Piece> _pieces = new List<Piece>(256);

        public LoosePieces(VortexConfig config)
        {
            _config = config;
        }

        public int Count => _pieces.Count;

        public void Add(Transform transform, Collider collider, Vector3 velocity)
        {
            _pieces.Add(new Piece(transform, collider, velocity));
        }

        /// <summary>
        /// Moves every piece one physics step. A swallowed piece (its collider off) leaves the list.
        /// </summary>
        /// <param name="power">The vortex's power; 0 lets every piece drift to rest.</param>
        public void Advance(Vector3 center, float power, float deltaTime)
        {
            float swirlKept = Mathf.Exp(-_config.SwirlDamping * deltaTime);
            float driftKept = Mathf.Exp(-_config.DriftDamping * deltaTime);
            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                Piece piece = _pieces[i];
                if (!piece.Collider.enabled)
                {
                    _pieces[i] = _pieces[_pieces.Count - 1];
                    _pieces.RemoveAt(_pieces.Count - 1);
                    continue;
                }

                Vector3 position = piece.Transform.position;
                Vector3 offset = center - position;
                offset.z = 0f;
                float distance = offset.magnitude;
                if (power > 0f && distance <= _config.PullRadius)
                {
                    float strength = power * Strength(distance);
                    Vector3 inward = offset.normalized;
                    Vector3 along = inward * Vector3.Dot(piece.Velocity, inward);
                    Vector3 sideways = (piece.Velocity - along) * swirlKept;
                    Vector3 pulled = along + sideways + (inward * (_config.PullAcceleration * strength * deltaTime));
                    piece.Velocity = Vector3.ClampMagnitude(pulled, _config.MaxPieceSpeed);
                    piece.Spin = Mathf.MoveTowards(piece.Spin, _config.SpinSpeed * strength, _config.SpinSpeed * PullSpinGain * deltaTime);
                }
                else
                {
                    piece.Velocity *= piece.Velocity.magnitude > _config.DriftSpeed ? swirlKept : driftKept;
                    piece.Spin = Mathf.MoveTowards(piece.Spin, 0f, _config.SpinSpeed * DriftSpinLoss * deltaTime);
                }

                piece.Transform.SetPositionAndRotation(position + (piece.Velocity * deltaTime), Quaternion.AngleAxis(piece.Spin * deltaTime, Vector3.forward) * piece.Transform.rotation);
                _pieces[i] = piece;
            }
        }

        public void Restart()
        {
            _pieces.Clear();
        }

        // 1 at the core's edge and inside it, weaker towards the pull radius.
        private float Strength(float distance)
        {
            return Mathf.Lerp(1f, EdgePull, Mathf.InverseLerp(_config.CoreRadius, _config.PullRadius, distance));
        }

        private struct Piece
        {
            public readonly Transform Transform;
            public readonly Collider Collider;
            public Vector3 Velocity;
            public float Spin;

            public Piece(Transform transform, Collider collider, Vector3 velocity)
            {
                Transform = transform;
                Collider = collider;
                Velocity = velocity;
                Spin = 0f;
            }
        }
    }
}
