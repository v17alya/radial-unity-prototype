using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// Where the level is built in the scene: obstacles, pooled or in play, live under it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Level Root")]
    public sealed class LevelRoot : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Moved to the finish height whenever a level is built.")]
        private Transform? _finishLine;

        public void ShowFinish(float height)
        {
            if (_finishLine != null)
            {
                _finishLine.position = new Vector3(0f, height, 0f);
            }
        }
    }
}
