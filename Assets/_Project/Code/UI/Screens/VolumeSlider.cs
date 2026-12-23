using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// A slider from 0 to 1: a thin line with a glowing dot, like the progress line. The whole element takes the press, so its height
    /// is the touch area however thin the track.
    /// </summary>
    [UxmlElement]
    public partial class VolumeSlider : VisualElement
    {
        private const int NoPointer = -1;
        private const float Step = 0.05f;

        private readonly VisualElement _fill = new VisualElement();
        private int _pointerId = NoPointer;

        public VolumeSlider()
        {
            AddToClassList("volume");
            var track = new VisualElement { pickingMode = PickingMode.Ignore };
            var knob = new VisualElement { pickingMode = PickingMode.Ignore };
            _fill.pickingMode = PickingMode.Ignore;
            track.AddToClassList("volume__track");
            _fill.AddToClassList("volume__fill");
            knob.AddToClassList("volume__knob");
            var glow = new VisualElement { pickingMode = PickingMode.Ignore };
            glow.AddToClassList("volume__glow");
            _fill.Add(glow);
            _fill.Add(knob);
            track.Add(_fill);
            Add(track);
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            RegisterCallback<PointerCaptureOutEvent>(_ => _pointerId = NoPointer);
        }

        /// <summary>
        /// The player moved the knob to another step.
        /// </summary>
        public event Action<float> Changed;

        /// <summary>
        /// The player let the knob go.
        /// </summary>
        public event Action Released;

        public float Value { get; private set; }

        public void SetValueWithoutNotify(float value)
        {
            Value = Mathf.Clamp01(value);
            _fill.style.width = Length.Percent(Value * 100f);
        }

        private void OnPointerDown(PointerDownEvent pressed)
        {
            if (_pointerId != NoPointer)
            {
                return;
            }

            _pointerId = pressed.pointerId;
            this.CapturePointer(_pointerId);
            MoveTo(pressed.position);
            pressed.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent moved)
        {
            if (moved.pointerId == _pointerId)
            {
                MoveTo(moved.position);
            }
        }

        private void OnPointerUp(PointerUpEvent released)
        {
            if (released.pointerId != _pointerId)
            {
                return;
            }

            this.ReleasePointer(_pointerId);
            _pointerId = NoPointer;
            Released?.Invoke();
        }

        private void MoveTo(Vector2 position)
        {
            Rect box = contentRect;
            float value = Mathf.InverseLerp(box.xMin, box.xMax, this.WorldToLocal(position).x);
            value = Mathf.Round(value / Step) * Step;
            if (Mathf.Approximately(value, Value))
            {
                return;
            }

            SetValueWithoutNotify(value);
            Changed?.Invoke(Value);
        }
    }
}
