using System;
using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Fracture
{
    /// <summary>
    /// An obstacle that comes apart piece by piece. The Editor cuts the model into pieces that tile it exactly;
    /// the whole model shows until the first piece goes, then the pieces that are left show in its place. Each
    /// piece has a box collider on the obstacle's body, so a loose obstacle falls and turns as one while it
    /// loses pieces.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Fracturable")]
    public sealed class Fracturable : MonoBehaviour
    {
        [SerializeField]
        [Min(0.05f)]
        [Tooltip("The grid step the next bake cuts at, world units. Smaller pieces chip finer and cost more colliders.")]
        private float _cellSizeToBake = 0.3f;

        [SerializeField]
        [Tooltip("The model shown until the first piece is swallowed.")]
        private Renderer[] _wholeRenderers = Array.Empty<Renderer>();

        [SerializeField]
        [HideInInspector]
        private MeshFilter[] _pieceFilters = Array.Empty<MeshFilter>();

        [SerializeField]
        [HideInInspector]
        private MeshRenderer[] _pieceRenderers = Array.Empty<MeshRenderer>();

        [SerializeField]
        [HideInInspector]
        private Collider[] _pieceColliders = Array.Empty<Collider>();

        private Dictionary<Collider, int>? _pieceByCollider;
        private bool[] _isPieceAlive = Array.Empty<bool>();

        /// <summary>
        /// Raised when the last piece goes; the obstacle has switched itself off by then.
        /// </summary>
        public event Action<Fracturable>? Cleared;

        public int PieceCount => _pieceColliders.Length;

        public int AliveCount { get; private set; }

        public bool IsBroken { get; private set; }

        internal float CellSizeToBake => _cellSizeToBake;

        public bool TryGetPiece(Collider collider, out int piece)
        {
            EnsureLookup();
            return _pieceByCollider!.TryGetValue(collider, out piece) && _isPieceAlive[piece];
        }

        public Mesh PieceMesh(int piece)
        {
            return _pieceFilters[piece].sharedMesh;
        }

        /// <summary>
        /// The piece's materials, one per submesh, written into <paramref name="materials"/> without allocating.
        /// </summary>
        public void GetPieceMaterials(int piece, List<Material> materials)
        {
            _pieceRenderers[piece].GetSharedMaterials(materials);
        }

        /// <summary>
        /// Takes a piece out of the obstacle.
        /// </summary>
        /// <returns>The piece's world matrix at the moment it left, for whatever shows it leaving.</returns>
        public Matrix4x4 Capture(int piece)
        {
            EnsureLookup();
            _isPieceAlive[piece] = false;
            _pieceColliders[piece].enabled = false;
            _pieceRenderers[piece].enabled = false;
            AliveCount--;
            if (!IsBroken)
            {
                IsBroken = true;
                ShowPieces();
            }

            Matrix4x4 world = _pieceRenderers[piece].localToWorldMatrix;
            if (AliveCount == 0)
            {
                gameObject.SetActive(false);
                Cleared?.Invoke(this);
            }

            return world;
        }

        /// <summary>
        /// Puts every piece back, for a pooled obstacle that is used again or a level that restarts.
        /// </summary>
        public void Restore()
        {
            EnsureLookup();
            for (int i = 0; i < _pieceColliders.Length; i++)
            {
                _isPieceAlive[i] = true;
                _pieceColliders[i].enabled = true;
                _pieceRenderers[i].enabled = false;
            }

            AliveCount = _pieceColliders.Length;
            IsBroken = false;
            for (int i = 0; i < _wholeRenderers.Length; i++)
            {
                _wholeRenderers[i].enabled = true;
            }
        }

        internal void SetBakedPieces(Renderer[] wholeRenderers, MeshFilter[] filters, MeshRenderer[] renderers, Collider[] colliders)
        {
            _wholeRenderers = wholeRenderers;
            _pieceFilters = filters;
            _pieceRenderers = renderers;
            _pieceColliders = colliders;
            _pieceByCollider = null;
        }

        private void Awake()
        {
            EnsureLookup();
        }

        // The lookup is made once per instance, so a pool pays for it only while prewarming.
        private void EnsureLookup()
        {
            if (_pieceByCollider != null)
            {
                return;
            }

            int count = _pieceColliders.Length;
            _pieceByCollider = new Dictionary<Collider, int>(count);
            _isPieceAlive = new bool[count];
            AliveCount = 0;
            for (int i = 0; i < count; i++)
            {
                _pieceByCollider.Add(_pieceColliders[i], i);
                _isPieceAlive[i] = _pieceColliders[i].enabled;
                AliveCount += _isPieceAlive[i] ? 1 : 0;
            }
        }

        private void ShowPieces()
        {
            for (int i = 0; i < _wholeRenderers.Length; i++)
            {
                _wholeRenderers[i].enabled = false;
            }

            for (int i = 0; i < _pieceRenderers.Length; i++)
            {
                _pieceRenderers[i].enabled = _isPieceAlive[i];
            }
        }
    }
}
