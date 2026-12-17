using System.Collections.Generic;
using RadialPrototype.Game.Obstacles;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// The level being played: built whole from its blocks as soon as it is chosen, with the finish at the
    /// top. A retry plays the same build again; the next level returns everything to the pool and builds anew.
    /// </summary>
    public sealed class LevelRun
    {
        private readonly LevelConfig _config;
        private readonly ObstaclePool _pool;
        private readonly ObstacleField _field;
        private readonly LevelRoot _root;
        private readonly List<Obstacle> _built = new List<Obstacle>();

        public LevelRun(LevelConfig config, ObstaclePool pool, ObstacleField field, LevelRoot root)
        {
            _config = config;
            _pool = pool;
            _field = field;
            _root = root;
            Build();
        }

        /// <summary>
        /// Counts from 1.
        /// </summary>
        public int Number { get; private set; } = 1;

        /// <summary>
        /// The height the balloon wins at, world units.
        /// </summary>
        public float FinishHeight { get; private set; }

        public void Next()
        {
            Number++;
            Build();
        }

        private void Build()
        {
            for (int i = 0; i < _built.Count; i++)
            {
                _pool.Return(_built[i]);
            }

            _built.Clear();
            _field.Clear();
            Vector3 origin = _root.transform.position;
            float start = _config.RunUp;
            foreach (BlockConfig block in _config.Blocks)
            {
                foreach (ObstaclePlacement placement in block.Placements)
                {
                    Obstacle obstacle = _pool.Take(placement.Obstacle);
                    var position = new Vector3(origin.x + placement.Position.x, origin.y + start + placement.Position.y, origin.z);
                    obstacle.Place(position, Quaternion.Euler(0f, 0f, placement.Angle), placement.Behaviours);
                    _field.Add(obstacle);
                    _built.Add(obstacle);
                }

                start += block.Length;
            }

            FinishHeight = origin.y + start;
            _root.ShowFinish(FinishHeight);
        }
    }
}
