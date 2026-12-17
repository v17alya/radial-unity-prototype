using System;
using System.Collections.Generic;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Vortex;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.Rendering;

namespace RadialPrototype.Game.Debris
{
    /// <summary>
    /// Swallowed pieces as plain data: no GameObjects and no colliders, so they can never hit the balloon, and
    /// one instanced draw per mesh and material. The piece and matrix arrays are sized once from the config, so a
    /// mass swallow allocates nothing; a batch is added the first time a mesh is seen.
    /// </summary>
    public sealed class DebrisSystem : ITickable, ILateTickable, IRestartable
    {
        private const int MaxPerDraw = 1023;

        private readonly VortexConfig _config;
        private readonly VortexController _vortex;
        private readonly SwallowedPiece[] _pieces;
        private readonly Matrix4x4[] _matrices;
        private readonly List<DebrisBatch> _batches = new List<DebrisBatch>();
        private readonly Matrix4x4[] _drawChunk = new Matrix4x4[MaxPerDraw];
        private int _count;

        public DebrisSystem(VortexConfig config, VortexController vortex)
        {
            _config = config;
            _vortex = vortex;
            _pieces = new SwallowedPiece[config.MaxSwallowed];
            _matrices = new Matrix4x4[config.MaxSwallowed];
        }

        public int Count => _count;

        /// <summary>
        /// Starts one submesh of a piece on its way down the vortex from where it was.
        /// </summary>
        /// <returns>False when the system is full; the piece then just vanishes.</returns>
        public bool Spawn(Matrix4x4 world, Mesh mesh, int submesh, Material material)
        {
            if (_count == _pieces.Length)
            {
                return false;
            }

            _pieces[_count++] = new SwallowedPiece
            {
                Start = world.GetPosition() - _vortex.WorldPosition,
                Rotation = world.rotation,
                Scale = world.lossyScale,
                Age = 0f,
                Batch = BatchOf(mesh, submesh, material),
            };
            return true;
        }

        public void Restart()
        {
            _count = 0;
        }

        public void Tick(float deltaTime)
        {
            float duration = _config.SwallowDuration;
            int i = 0;
            while (i < _count)
            {
                _pieces[i].Age += deltaTime;
                if (_pieces[i].Age >= duration)
                {
                    _pieces[i] = _pieces[--_count];
                }
                else
                {
                    i++;
                }
            }
        }

        public void LateTick(float deltaTime)
        {
            // Counting sort by batch: count, turn counts into starts, then write every matrix into its batch's run.
            for (int b = 0; b < _batches.Count; b++)
            {
                _batches[b].Count = 0;
            }

            for (int i = 0; i < _count; i++)
            {
                _batches[_pieces[i].Batch].Count++;
            }

            int start = 0;
            for (int b = 0; b < _batches.Count; b++)
            {
                _batches[b].Start = start;
                start += _batches[b].Count;
                _batches[b].Count = 0;
            }

            Vector3 center = _vortex.WorldPosition;
            float duration = _config.SwallowDuration;
            float turns = _config.SwallowTurns;
            for (int i = 0; i < _count; i++)
            {
                SwallowedPiece piece = _pieces[i];
                float progress = piece.Age / duration;
                Vector3 position = center + SwallowPath.Offset(piece.Start, progress, turns, _config.FunnelRadius, _config.FunnelDepth);
                Quaternion rotation = Quaternion.Euler(0f, 0f, SwallowPath.Spin(progress, turns)) * piece.Rotation;
                DebrisBatch batch = _batches[piece.Batch];
                _matrices[batch.Start + batch.Count++] = Matrix4x4.TRS(position, rotation, piece.Scale * SwallowPath.Scale(progress));
            }

            for (int b = 0; b < _batches.Count; b++)
            {
                Draw(_batches[b], center);
            }
        }

        private int BatchOf(Mesh mesh, int submesh, Material material)
        {
            for (int b = 0; b < _batches.Count; b++)
            {
                DebrisBatch batch = _batches[b];
                if (batch.Mesh == mesh && batch.Submesh == submesh && batch.Material == material)
                {
                    return b;
                }
            }

            _batches.Add(new DebrisBatch(mesh, submesh, material));
            return _batches.Count - 1;
        }

        private void Draw(DebrisBatch batch, Vector3 center)
        {
            if (batch.Count == 0)
            {
                return;
            }

            var renderParams = new RenderParams(batch.Material)
            {
                shadowCastingMode = ShadowCastingMode.Off,
                worldBounds = new Bounds(center, Vector3.one * 16f),
            };
            for (int offset = 0; offset < batch.Count; offset += MaxPerDraw)
            {
                int length = Mathf.Min(MaxPerDraw, batch.Count - offset);
                Array.Copy(_matrices, batch.Start + offset, _drawChunk, 0, length);
                Graphics.RenderMeshInstanced(renderParams, batch.Mesh, batch.Submesh, _drawChunk, length);
            }
        }
    }
}
