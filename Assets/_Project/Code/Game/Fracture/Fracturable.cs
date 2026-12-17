using System;
using System.Collections.Generic;
using RadialPrototype.Game.Playfield;
using UnityEngine;

namespace RadialPrototype.Game.Fracture
{
    /// <summary>
    /// An obstacle that comes apart piece by piece. The Editor cuts the model into pieces that tile it exactly;
    /// the whole model shows until the first piece goes, then the pieces that are left show in its place. Each
    /// piece has a box collider on the obstacle's body, so a falling obstacle falls and turns as one while it
    /// loses pieces. A piece can break off and drift on its own before it is swallowed; it still counts as
    /// part of the obstacle until then.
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
        private bool[] _isPieceDetached = Array.Empty<bool>();
        private Transform[] _pieceHomes = Array.Empty<Transform>();
        private Vector3[] _pieceHomePositions = Array.Empty<Vector3>();
        private Quaternion[] _pieceHomeRotations = Array.Empty<Quaternion>();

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

        public bool IsDetached(int piece)
        {
            EnsureLookup();
            return _isPieceDetached[piece];
        }

        /// <summary>
        /// Breaks a piece off the obstacle: it leaves the obstacle's transform and body, shows on its own and
        /// moves to the loose layer, where nothing but the balloon touches it. It stays a live piece until
        /// <see cref="Capture"/> takes it.
        /// </summary>
        /// <returns>The piece's transform, now at the scene root, for whatever moves it.</returns>
        public Transform Detach(int piece)
        {
            EnsureLookup();
            _isPieceDetached[piece] = true;
            Break();
            Transform transform = _pieceColliders[piece].transform;
            transform.SetParent(null, true);
            transform.gameObject.layer = GameLayers.LoosePiece;
            _pieceRenderers[piece].enabled = true;
            return transform;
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
            Break();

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
                if (_isPieceDetached[i])
                {
                    _isPieceDetached[i] = false;
                    Transform transform = _pieceColliders[i].transform;
                    transform.SetParent(_pieceHomes[i], false);
                    transform.SetLocalPositionAndRotation(_pieceHomePositions[i], _pieceHomeRotations[i]);
                    transform.gameObject.layer = GameLayers.Obstacle;
                }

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

        private void Break()
        {
            if (IsBroken)
            {
                return;
            }

            IsBroken = true;
            for (int i = 0; i < _wholeRenderers.Length; i++)
            {
                _wholeRenderers[i].enabled = false;
            }

            for (int i = 0; i < _pieceRenderers.Length; i++)
            {
                _pieceRenderers[i].enabled = _isPieceAlive[i];
            }
        }

        // The lookup is made once per instance, before anything moves a piece, so it also records where each
        // piece belongs; a pool pays for it only while prewarming.
        private void EnsureLookup()
        {
            if (_pieceByCollider != null)
            {
                return;
            }

            int count = _pieceColliders.Length;
            _pieceByCollider = new Dictionary<Collider, int>(count);
            _isPieceAlive = new bool[count];
            _isPieceDetached = new bool[count];
            _pieceHomes = new Transform[count];
            _pieceHomePositions = new Vector3[count];
            _pieceHomeRotations = new Quaternion[count];
            AliveCount = 0;
            for (int i = 0; i < count; i++)
            {
                Transform transform = _pieceColliders[i].transform;
                _pieceHomes[i] = transform.parent;
                transform.GetLocalPositionAndRotation(out _pieceHomePositions[i], out _pieceHomeRotations[i]);
                _pieceByCollider.Add(_pieceColliders[i], i);
                _isPieceAlive[i] = _pieceColliders[i].enabled;
                AliveCount += _isPieceAlive[i] ? 1 : 0;
            }
        }
    }
}
