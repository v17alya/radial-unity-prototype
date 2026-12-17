using System;
using UnityEngine;

namespace RadialPrototype.Game.Balloon
{
    /// <summary>
    /// The balloon in the scene: it shows the flight's height and reports what touches it. Its trigger sits on
    /// the balloon's own layer, which meets only obstacles, so swallowed pieces never count.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Balloon View")]
    public sealed class BalloonView : MonoBehaviour, IBalloonContact
    {
        [SerializeField]
        [Tooltip("The balloon's model, hidden while it is popped.")]
        private GameObject _model = null!;

        public event Action? Hit;

        public void SetHeight(float height)
        {
            transform.position = new Vector3(0f, height, 0f);
        }

        public void SetVisible(bool isVisible)
        {
            if (_model.activeSelf != isVisible)
            {
                _model.SetActive(isVisible);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Hit?.Invoke();
        }
    }
}
