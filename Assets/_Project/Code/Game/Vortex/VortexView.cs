using UnityEngine;

namespace RadialPrototype.Game.Vortex
{
    /// <summary>
    /// The vortex in the scene; the controller places it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Vortex View")]
    public sealed class VortexView : MonoBehaviour
    {
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }
    }
}
