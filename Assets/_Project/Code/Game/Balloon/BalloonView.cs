using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon in the scene; it only shows the flight's height.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Balloon View")]
    public sealed class BalloonView : MonoBehaviour
    {
        public void SetHeight(float height)
        {
            transform.position = new Vector3(0f, height, 0f);
        }
    }
}
