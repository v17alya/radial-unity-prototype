using System.Collections.Generic;
using RadialPrototype.Game.Obstacles;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Keeps obstacles between levels, one stack per kind, so a new level reuses them instead of creating more.
    /// </summary>
    public sealed class ObstaclePool
    {
        private readonly Transform _root;
        private readonly Dictionary<ObstacleConfig, Stack<Obstacle>> _free = new Dictionary<ObstacleConfig, Stack<Obstacle>>();
        private readonly Dictionary<Obstacle, ObstacleConfig> _kinds = new Dictionary<Obstacle, ObstacleConfig>();

        public ObstaclePool(LevelRoot root)
        {
            _root = root.transform;
        }

        public Obstacle Take(ObstacleConfig config)
        {
            if (_free.TryGetValue(config, out Stack<Obstacle> free) && free.Count > 0)
            {
                return free.Pop();
            }

            Obstacle obstacle = Object.Instantiate(config.Prefab, _root);
            _kinds.Add(obstacle, config);
            return obstacle;
        }

        public void Return(Obstacle obstacle)
        {
            obstacle.Store();
            ObstacleConfig config = _kinds[obstacle];
            if (!_free.TryGetValue(config, out Stack<Obstacle> free))
            {
                free = new Stack<Obstacle>();
                _free.Add(config, free);
            }

            free.Push(obstacle);
        }
    }
}
