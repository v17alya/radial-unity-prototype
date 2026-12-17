using System.Collections.Generic;
using RadialPrototype.Game.Obstacles;
using RadialPrototype.Game.Progress;
using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// The level being played: built whole from its plan as soon as it is chosen, with the finish at the top.
    /// A retry plays the same build again; the next level returns everything to the pool, builds anew and is
    /// remembered for the next launch.
    /// </summary>
    public sealed class LevelRun
    {
        private readonly LevelPlanner _planner;
        private readonly IPlayerProgress _progress;
        private readonly ObstaclePool _pool;
        private readonly ObstacleField _field;
        private readonly LevelRoot _root;
        private readonly List<Obstacle> _built = new List<Obstacle>();

        public LevelRun(LevelPlanner planner, IPlayerProgress progress, ObstaclePool pool, ObstacleField field, LevelRoot root)
        {
            _planner = planner;
            _progress = progress;
            _pool = pool;
            _field = field;
            _root = root;
            Number = progress.Level;
            Build();
        }

        /// <summary>
        /// Counts from 1.
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// The height the balloon wins at, world units.
        /// </summary>
        public float FinishHeight { get; private set; }

        public void Next()
        {
            Number++;
            _progress.Level = Number;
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
            LevelPlan plan = _planner.PlanFor(Number);
            float start = plan.RunUp;
            foreach (PlannedBlock planned in plan.Blocks)
            {
                float side = planned.Mirrored ? -1f : 1f;
                foreach (ObstaclePlacement placement in planned.Block.Placements)
                {
                    Obstacle obstacle = _pool.Take(placement.Obstacle);
                    var position = new Vector3(origin.x + (side * placement.Position.x), origin.y + start + placement.Position.y, origin.z);
                    obstacle.Place(position, Quaternion.Euler(0f, 0f, side * placement.Angle), placement.Behaviours, planned.Mirrored);
                    _field.Add(obstacle);
                    _built.Add(obstacle);
                }

                start += planned.Block.Length;
            }

            FinishHeight = origin.y + start;
            _root.ShowFinish(FinishHeight);
        }
    }
}
