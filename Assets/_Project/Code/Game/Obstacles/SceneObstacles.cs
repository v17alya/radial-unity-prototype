using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Obstacles
{
    /// <summary>
    /// The obstacles placed under it in the scene, handed to the run as they are.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Scene Obstacles")]
    public sealed class SceneObstacles : MonoBehaviour
    {
        public IReadOnlyList<Obstacle> Collect()
        {
            return GetComponentsInChildren<Obstacle>(true);
        }
    }
}
