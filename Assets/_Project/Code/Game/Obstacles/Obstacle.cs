using System.Collections.Generic;
using RadialPrototype.Game.Fracture;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Shared.Inspector;
using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// Anything the balloon must not touch. It remembers where it was placed so a retry puts it back. With
    /// behaviours it moves by them through a kinematic body, so it pushes free obstacles instead of passing
    /// through them. One the vortex can eat and nothing moves floats free: the vortex and other obstacles push it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Obstacle")]
    public sealed class Obstacle : MonoBehaviour
    {
        [SerializeReference]
        [SubclassPicker]
        [Tooltip("How the obstacle moves; their shares add up.")]
        private List<ObstacleBehaviour> _behaviours = new List<ObstacleBehaviour>();

        private Rigidbody? _body;
        private Fracturable? _fracturable;
        private Vector3 _placedPosition;
        private Quaternion _placedRotation;
        private bool _isPlaced;
        private bool _mirrored;

        /// <summary>
        /// True when behaviours move the obstacle.
        /// </summary>
        public bool IsMoving => _behaviours.Count > 0;

        internal IReadOnlyList<ObstacleBehaviour> Behaviours => _behaviours;

        /// <summary>
        /// Sets where the obstacle stands and how it moves, and puts it there whole, as at the start of a run.
        /// </summary>
        /// <param name="mirrored">Flips the motion left to right, for a block placed mirrored.</param>
        public void Place(Vector3 position, Quaternion rotation, IReadOnlyList<ObstacleBehaviour> behaviours, bool mirrored)
        {
            _behaviours.Clear();
            _behaviours.AddRange(behaviours);
            _mirrored = mirrored;
            Prepare();
            SetUpBody();
            _placedPosition = position;
            _placedRotation = rotation;
            Restart(0f);
        }

        /// <summary>
        /// Takes the obstacle out of play, whole, with every broken-off piece back in it.
        /// </summary>
        public void Store()
        {
            if (_fracturable != null)
            {
                _fracturable.Restore();
            }

            gameObject.SetActive(false);
        }

        /// <summary>
        /// Where the obstacle stands at <paramref name="time"/>: its placement plus what its behaviours add.
        /// </summary>
        public (Vector3 Position, Quaternion Rotation) PoseAt(float time)
        {
            Prepare();
            var pose = default(ObstaclePose);
            for (int i = 0; i < _behaviours.Count; i++)
            {
                _behaviours[i]?.Apply(time, ref pose);
            }

            // Mirroring the summed pose flips any behaviour, so none of them needs to know about it.
            if (_mirrored)
            {
                pose.Offset.x = -pose.Offset.x;
                pose.Angle = -pose.Angle;
            }

            Vector3 position = _placedPosition + new Vector3(pose.Offset.x, pose.Offset.y, 0f);
            return (position, _placedRotation * Quaternion.Euler(0f, 0f, pose.Angle));
        }

        /// <summary>
        /// Moves the obstacle to its pose at <paramref name="time"/>; call on the physics step.
        /// </summary>
        public void Move(float time)
        {
            (Vector3 position, Quaternion rotation) = PoseAt(time);
            _body!.MovePosition(position);
            _body.MoveRotation(rotation);
        }

        /// <summary>
        /// Puts the obstacle back as it was placed, whole, still and in its pose at <paramref name="time"/>.
        /// </summary>
        public void Restart(float time)
        {
            Prepare();
            gameObject.SetActive(true);
            (Vector3 position, Quaternion rotation) = IsMoving ? PoseAt(time) : (_placedPosition, _placedRotation);
            transform.SetPositionAndRotation(position, rotation);
            if (_body != null)
            {
                _body.position = position;
                _body.rotation = rotation;
                if (!_body.isKinematic)
                {
                    _body.linearVelocity = Vector3.zero;
                    _body.angularVelocity = Vector3.zero;
                }
            }

            if (_fracturable != null)
            {
                _fracturable.Restore();
            }
        }

        private void Awake()
        {
            Prepare();
        }

        // Runs once, before anything moves the obstacle: what it finds here is its placement until Place says
        // otherwise.
        private void Prepare()
        {
            if (!_isPlaced)
            {
                _isPlaced = true;
                foreach (Transform part in GetComponentsInChildren<Transform>(true))
                {
                    part.gameObject.layer = GameLayers.Obstacle;
                }

                _placedPosition = transform.position;
                _placedRotation = transform.rotation;
                TryGetComponent(out _fracturable);
                TryGetComponent(out _body);
                SetUpBody();
            }
        }

        // A pooled obstacle comes back with other behaviours, so its body is set up on every placement.
        private void SetUpBody()
        {
            bool isFree = !IsMoving && _fracturable != null;
            if (_body == null && (IsMoving || isFree))
            {
                _body = gameObject.AddComponent<Rigidbody>();
            }

            if (isFree)
            {
                _fracturable!.SetUpFreeBody(_body!);
            }
            else if (_body != null)
            {
                _body.isKinematic = true;
                _body.interpolation = RigidbodyInterpolation.Interpolate;
            }
        }
    }
}
