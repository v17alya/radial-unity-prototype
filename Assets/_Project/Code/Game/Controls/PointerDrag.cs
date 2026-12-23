using System;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace RadialPrototype.Game.Controls
{
    /// <summary>
    /// The one place that reads touch and mouse devices. Touches come through EnhancedTouch, which keeps finger ids
    /// stable; the mouse stands in for a finger in the Editor and on desktop.
    /// </summary>
    public sealed class PointerDrag : IDragInput, ITickable, IDisposable
    {
        private const int MouseFingerId = int.MaxValue;

        private readonly DragTracker _tracker = new DragTracker();
        private readonly PressFilters _filters;

        public PointerDrag(PressFilters filters)
        {
            _filters = filters;
            EnhancedTouchSupport.Enable();
        }

        public event Action? Pressed;

        public bool IsHeld => _tracker.IsHeld;

        public Vector2 Delta => _tracker.Delta / Mathf.Max(1, Screen.height);

        public void Tick(float deltaTime)
        {
            _tracker.BeginFrame();
            if (_filters.IsModal)
            {
                _tracker.EndFrame();
                return;
            }

            bool isPressed = false;
            bool isTouched = false;
            foreach (UnityEngine.InputSystem.EnhancedTouch.Touch touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
            {
                if (touch.phase is TouchPhase.Ended or TouchPhase.Canceled)
                {
                    continue;
                }

                isTouched = true;
                isPressed |= _tracker.Sample(touch.finger.index, touch.screenPosition) && !_filters.Ignores(touch.screenPosition);
            }

            Mouse? mouse = Mouse.current;

            // A quick click can go down and up within one frame.
            if (!isTouched && mouse != null && (mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame))
            {
                Vector2 position = mouse.position.ReadValue();
                isPressed |= _tracker.Sample(MouseFingerId, position) && !_filters.Ignores(position);
            }

            _tracker.EndFrame();
            if (isPressed)
            {
                Pressed?.Invoke();
            }
        }

        public void Dispose()
        {
            EnhancedTouchSupport.Disable();
        }
    }
}
