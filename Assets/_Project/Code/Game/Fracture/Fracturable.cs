using System;
using System.Collections.Generic;
using RadialPrototype.Game.Playfield;
using UnityEngine;

namespace RadialPrototype.Game.Fracture
{
    /// <summary>
    /// An obstacle that comes apart piece by piece. The Editor cuts the model into pieces that tile it exactly;
    /// the whole model shows until the first piece goes, then the pieces that are left show in its place. Each
    /// piece has a box collider on the obstacle's body, so the obstacle moves and turns as one while it loses
    /// pieces. Cut through, it falls into chunks that move on their own. A piece can also break off and drift
    /// alone before it is swallowed; it still counts as part of the obstacle until then.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Fracturable")]
    public sealed class Fracturable : MonoBehaviour
    {
        /// <summary>
        /// What one piece weighs; a body weighs as much as its pieces.
        /// </summary>
        public const float PieceMass = 0.1f;

        // Which body a piece is on: none once it is off on its own or gone, the obstacle's, or a chunk's, counted
        // from 1.
        private const int NoBody = -1;
        private const int OwnBody = 0;

        // The fastest physics pushes overlapping obstacles apart, world units per second.
        private const float MaxPushOut = 2f;

        [SerializeField]
        [Min(0.05f)]
        [Tooltip("The grid step the next bake cuts at, world units. Smaller pieces chip finer and cost more colliders.")]
        private float _cellSizeToBake = 0.2f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How fast a free obstacle or a chunk of it loses speed, 1/s. Lower drifts longer.")]
        private float _drag = 0.6f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How fast a free obstacle or a chunk of it stops turning, 1/s.")]
        private float _spinDrag = 0.8f;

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

        [SerializeField]
        [HideInInspector]
        private float _bakedCellSize = 0.2f;

        private readonly List<int> _islandSizes = new List<int>();
        private readonly List<int> _islandBodies = new List<int>();
        private readonly List<int> _keptIslands = new List<int>();
        private readonly List<Rigidbody> _chunks = new List<Rigidbody>();
        private PieceIslands? _islands;
        private int[] _pieceBodies = Array.Empty<int>();
        private int _usedChunks;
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
            _pieceBodies[piece] = NoBody;
            Break();
            Transform transform = _pieceColliders[piece].transform;
            transform.SetParent(null, true);
            transform.gameObject.layer = GameLayers.LoosePiece;
            _pieceRenderers[piece].enabled = true;
            return transform;
        }

        public Collider PieceCollider(int piece)
        {
            return _pieceColliders[piece];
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
            _pieceBodies[piece] = NoBody;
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
        /// Makes a body float freely on the play plane, as heavy as the pieces it carries.
        /// </summary>
        public void SetUpFreeBody(Rigidbody body)
        {
            SetUpFreeBody(body, PieceCount);
        }

        /// <summary>
        /// Looks at what the last captures left. Every part cut off from the rest becomes a chunk with a body of
        /// its own, moving on at the speed it had; the largest part stays with the obstacle. Call it once after a
        /// step's captures, not after each.
        /// </summary>
        /// <param name="alone">Filled with the pieces left with no neighbour, for the caller to detach.</param>
        public void SplitChunks(List<int> alone)
        {
            EnsureLookup();
            alone.Clear();
            IReadOnlyList<int> islands = _islands!.Find(_pieceBodies, _islandSizes);
            KeepLargestIslands(islands);
            for (int i = 0; i < _pieceBodies.Length; i++)
            {
                int island = islands[i];
                if (island < 0 || _islandBodies[island] == _pieceBodies[i])
                {
                    continue;
                }

                if (_islandSizes[island] == 1)
                {
                    alone.Add(i);
                    continue;
                }

                if (_islandBodies[island] == NoBody)
                {
                    _islandBodies[island] = AddChunk(BodyOf(_pieceBodies[i]), _islandSizes[island], _pieceColliders[i].transform.position);
                }

                _pieceBodies[i] = _islandBodies[island];
                _pieceColliders[i].transform.SetParent(_chunks[_pieceBodies[i] - 1].transform, true);
            }
        }

        /// <summary>
        /// Puts every piece back, for a pooled obstacle that is used again or a level that restarts.
        /// </summary>
        public void Restore()
        {
            EnsureLookup();
            for (int i = 0; i < _pieceColliders.Length; i++)
            {
                if (_isPieceDetached[i] || _pieceColliders[i].transform.parent != _pieceHomes[i])
                {
                    _isPieceDetached[i] = false;
                    Transform transform = _pieceColliders[i].transform;
                    transform.SetParent(_pieceHomes[i], false);
                    transform.SetLocalPositionAndRotation(_pieceHomePositions[i], _pieceHomeRotations[i]);
                    transform.gameObject.layer = GameLayers.Obstacle;
                }

                _pieceBodies[i] = OwnBody;
                _isPieceAlive[i] = true;
                _pieceColliders[i].enabled = true;
                _pieceRenderers[i].enabled = false;
            }

            for (int i = 0; i < _usedChunks; i++)
            {
                _chunks[i].gameObject.SetActive(false);
            }

            _usedChunks = 0;
            AliveCount = _pieceColliders.Length;
            IsBroken = false;
            for (int i = 0; i < _wholeRenderers.Length; i++)
            {
                _wholeRenderers[i].enabled = true;
            }
        }

        internal void SetBakedPieces(Renderer[] wholeRenderers, MeshFilter[] filters, MeshRenderer[] renderers, Collider[] colliders, float cellSize)
        {
            _wholeRenderers = wholeRenderers;
            _pieceFilters = filters;
            _pieceRenderers = renderers;
            _pieceColliders = colliders;
            _bakedCellSize = cellSize;
            _pieceByCollider = null;
        }

        private void Awake()
        {
            EnsureLookup();
        }

        private void OnDestroy()
        {
            // Chunks live beside the obstacle, so they don't go with it.
            foreach (Rigidbody chunk in _chunks)
            {
                if (chunk != null)
                {
                    Destroy(chunk.gameObject);
                }
            }
        }

        private void SetUpFreeBody(Rigidbody body, int pieces)
        {
            body.isKinematic = false;
            body.useGravity = false;
            body.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.mass = pieces * PieceMass;
            body.linearDamping = _drag;
            body.angularDamping = _spinDrag;
            body.maxDepenetrationVelocity = MaxPushOut;
        }

        // The largest island of each body stays on it; the others get no body yet.
        private void KeepLargestIslands(IReadOnlyList<int> islands)
        {
            _islandBodies.Clear();
            for (int island = 0; island < _islandSizes.Count; island++)
            {
                _islandBodies.Add(NoBody);
            }

            _keptIslands.Clear();
            for (int body = 0; body <= _usedChunks; body++)
            {
                _keptIslands.Add(-1);
            }

            for (int i = 0; i < _pieceBodies.Length; i++)
            {
                int body = _pieceBodies[i];
                if (body != NoBody && (_keptIslands[body] < 0 || _islandSizes[islands[i]] > _islandSizes[_keptIslands[body]]))
                {
                    _keptIslands[body] = islands[i];
                }
            }

            for (int body = 0; body < _keptIslands.Count; body++)
            {
                if (_keptIslands[body] >= 0)
                {
                    _islandBodies[_keptIslands[body]] = body;
                }
            }
        }

        private Rigidbody? BodyOf(int body)
        {
            return body == OwnBody ? GetComponent<Rigidbody>() : _chunks[body - 1];
        }

        private int AddChunk(Rigidbody? source, int pieces, Vector3 position)
        {
            if (_usedChunks == _chunks.Count)
            {
                var root = new GameObject("Chunk") { layer = GameLayers.Obstacle };
                root.transform.SetParent(transform.parent, false);
                _chunks.Add(root.AddComponent<Rigidbody>());
            }

            Rigidbody chunk = _chunks[_usedChunks++];
            chunk.transform.SetPositionAndRotation(position, transform.rotation);
            chunk.gameObject.SetActive(true);
            SetUpFreeBody(chunk, pieces);
            chunk.linearVelocity = source != null ? source.GetPointVelocity(position) : Vector3.zero;
            chunk.angularVelocity = source != null ? source.angularVelocity : Vector3.zero;
            return _usedChunks;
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
            _pieceBodies = new int[count];
            AliveCount = 0;
            for (int i = 0; i < count; i++)
            {
                Transform transform = _pieceColliders[i].transform;
                _pieceHomes[i] = transform.parent;
                transform.GetLocalPositionAndRotation(out _pieceHomePositions[i], out _pieceHomeRotations[i]);
                _pieceByCollider.Add(_pieceColliders[i], i);
                _isPieceAlive[i] = _pieceColliders[i].enabled;
                _pieceBodies[i] = _isPieceAlive[i] ? OwnBody : NoBody;
                AliveCount += _isPieceAlive[i] ? 1 : 0;
            }

            _islands = new PieceIslands(_pieceHomePositions, _bakedCellSize);
        }
    }
}
