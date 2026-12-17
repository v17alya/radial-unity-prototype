using System.Collections.Generic;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// Pieces broken off their obstacles. Near the vortex they slide straight into it and spin; one the vortex
    /// leaves behind stops within a short way and stays there, still in the balloon's way, until the vortex
    /// comes back for it. They move by this code, not by physics, so they never fly off far.
    /// </summary>
    public sealed class LoosePieces : IRestartable
    {
        private readonly VortexConfig _config;
        private readonly List<Piece> _pieces = new List<Piece>(256);

        public LoosePieces(VortexConfig config)
        {
            _config = config;
        }

        public int Count => _pieces.Count;

        public void Add(Transform transform, Collider collider)
        {
            _pieces.Add(new Piece(transform, collider));
        }

        /// <summary>
        /// Moves every piece one physics step. A swallowed piece (its collider off) leaves the list.
        /// </summary>
        /// <param name="power">The vortex's power; 0 lets every piece come to rest.</param>
        public void Advance(Vector3 center, float power, float deltaTime)
        {
            float response = _config.SuckResponse * deltaTime;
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
                float strength = power > 0f ? Strength(offset.magnitude) : 0f;
                Vector3 slide = strength > 0f ? offset.normalized * (_config.SuckSpeed * power * strength) : Vector3.zero;
                piece.Velocity = Vector3.MoveTowards(piece.Velocity, slide, response);
                piece.Spin = Mathf.MoveTowards(piece.Spin, _config.SpinSpeed * strength, _config.SpinSpeed * 4f * deltaTime);
                piece.Transform.SetPositionAndRotation(position + (piece.Velocity * deltaTime), Quaternion.AngleAxis(piece.Spin * deltaTime, Vector3.forward) * piece.Transform.rotation);
                _pieces[i] = piece;
            }
        }

        public void Restart()
        {
            _pieces.Clear();
        }

        // 1 at the core's edge and inside it, fading to 0 at the pull radius.
        private float Strength(float distance)
        {
            return distance > _config.PullRadius ? 0f : 1f - Mathf.InverseLerp(_config.CoreRadius, _config.PullRadius, distance);
        }

        private struct Piece
        {
            public readonly Transform Transform;
            public readonly Collider Collider;
            public Vector3 Velocity;
            public float Spin;

            public Piece(Transform transform, Collider collider)
            {
                Transform = transform;
                Collider = collider;
                Velocity = Vector3.zero;
                Spin = 0f;
            }
        }
    }
}
