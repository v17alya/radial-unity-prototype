using UnityEngine;

namespace RadialPrototype.Game.Playfield
{
    /// <summary>
    /// The rig rides at the balloon's height; the camera is its child at a fixed offset and tilt. Gameplay happens
    /// on the plane z = 0, and the rig answers where screen points land on it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Camera Rig")]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField]
        private Camera _camera = null!;

        public Camera Camera => _camera;

        public void Follow(float height)
        {
            transform.position = new Vector3(0f, height, 0f);
        }

        /// <summary>
        /// A viewport point on the play plane, relative to the rig.
        /// </summary>
        public Vector2 PlanePoint(Vector2 viewportPoint)
        {
            Ray ray = _camera.ViewportPointToRay(viewportPoint);
            float distance = -ray.origin.z / ray.direction.z;
            Vector3 point = ray.GetPoint(distance) - transform.position;
            return new Vector2(point.x, point.y);
        }

        /// <summary>
        /// A viewport rectangle on the play plane, relative to the rig. A tilted camera sees the plane as a
        /// trapezoid, so the narrower edge sets the width and the whole rectangle stays on screen.
        /// </summary>
        public Rect PlaneArea(Rect viewport)
        {
            float left = Mathf.Max(PlanePoint(new Vector2(viewport.xMin, viewport.yMin)).x, PlanePoint(new Vector2(viewport.xMin, viewport.yMax)).x);
            float right = Mathf.Min(PlanePoint(new Vector2(viewport.xMax, viewport.yMin)).x, PlanePoint(new Vector2(viewport.xMax, viewport.yMax)).x);
            float bottom = PlanePoint(new Vector2(viewport.center.x, viewport.yMin)).y;
            float top = PlanePoint(new Vector2(viewport.center.x, viewport.yMax)).y;
            return Rect.MinMaxRect(left, bottom, right, top);
        }
    }
}
