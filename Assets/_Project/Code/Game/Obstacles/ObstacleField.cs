using System.Collections.Generic;
using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// The obstacles of the current run and the run's clock. Moving obstacles take their pose from the clock on
    /// every physics step, so a retry that sets the clock to zero replays them exactly.
    /// </summary>
    public sealed class ObstacleField : IFixedTickable, IRestartable
    {
        private readonly List<Obstacle> _obstacles = new List<Obstacle>();
        private readonly List<Obstacle> _moving = new List<Obstacle>();

        public ObstacleField(SceneObstacles scene)
        {
            foreach (Obstacle obstacle in scene.Collect())
            {
                Add(obstacle);
            }
        }

        /// <summary>
        /// Seconds since the run started, counted on the physics step.
        /// </summary>
        public float Time { get; private set; }

        public void Add(Obstacle obstacle)
        {
            _obstacles.Add(obstacle);
            if (obstacle.IsMoving)
            {
                _moving.Add(obstacle);
            }
        }

        public void FixedTick(float deltaTime)
        {
            Time += deltaTime;
            for (int i = 0; i < _moving.Count; i++)
            {
                if (_moving[i].isActiveAndEnabled)
                {
                    _moving[i].Move(Time);
                }
            }
        }

        public void Restart()
        {
            Time = 0f;
            for (int i = 0; i < _obstacles.Count; i++)
            {
                _obstacles[i].Restart(Time);
            }
        }
    }
}
