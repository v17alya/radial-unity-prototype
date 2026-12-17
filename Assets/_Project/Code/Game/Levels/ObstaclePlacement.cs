using System;
using System.Collections.Generic;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Shared.Inspector;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// One obstacle in a block: which kind, where from the block's start, at what angle and how it moves.
    /// </summary>
    [Serializable]
    public sealed class ObstaclePlacement
    {
        [SerializeField]
        private ObstacleConfig _obstacle = null!;

        [SerializeField]
        [Tooltip("Across the play area and up from the block's start, world units.")]
        private Vector2 _position;

        [SerializeField]
        [Tooltip("Degrees around the camera's axis; positive turns counter-clockwise.")]
        private float _angle;

        [SerializeReference]
        [SubclassPicker]
        [Tooltip("How the obstacle moves; their shares add up.")]
        private List<ObstacleBehaviour> _behaviours = new List<ObstacleBehaviour>();

        public ObstaclePlacement(ObstacleConfig obstacle, Vector2 position, float angle, List<ObstacleBehaviour> behaviours)
        {
            _obstacle = obstacle;
            _position = position;
            _angle = angle;
            _behaviours = behaviours;
        }

        public ObstacleConfig Obstacle => _obstacle;

        public Vector2 Position => _position;

        public float Angle => _angle;

        public IReadOnlyList<ObstacleBehaviour> Behaviours => _behaviours;
    }
}
