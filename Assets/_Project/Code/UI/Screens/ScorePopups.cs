using System;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// A "+1" floats up from every swallowed piece and fades. The labels are made once; when all are in the air,
    /// the oldest is taken for the newest point.
    /// </summary>
    public sealed class ScorePopups : ILateTickable, IDisposable
    {
        private const int Capacity = 48;
        private const float Lifetime = 0.6f;
        private const float RiseSpeed = 3.2f;

        private static readonly Color[] s_colors =
        {
            new Color(1f, 0.62f, 0.25f),
            new Color(1f, 0.83f, 0.3f),
            new Color(1f, 0.5f, 0.45f),
        };

        private readonly RunScore _score;
        private readonly Camera _camera;
        private readonly UIDocument _document;
        private readonly Label[] _labels = new Label[Capacity];
        private readonly Vector3[] _origins = new Vector3[Capacity];
        private readonly float[] _ages = new float[Capacity];
        private int _next;

        public ScorePopups(UIDocument document, RunScore score, CameraRig rig)
        {
            _score = score;
            _camera = rig.Camera;
            _document = document;
            for (int i = 0; i < Capacity; i++)
            {
                _ages[i] = Lifetime;
            }

            _score.Gained += OnScoreGained;
            _score.Reset += OnScoreReset;
        }

        public void Dispose()
        {
            _score.Gained -= OnScoreGained;
            _score.Reset -= OnScoreReset;
        }

        public void LateTick(float deltaTime)
        {
            if (_labels[0] == null && !Build())
            {
                return;
            }

            for (int i = 0; i < Capacity; i++)
            {
                if (_ages[i] >= Lifetime)
                {
                    continue;
                }

                _ages[i] += deltaTime;
                Label label = _labels[i];
                if (_ages[i] >= Lifetime)
                {
                    label.visible = false;
                    continue;
                }

                float t = _ages[i] / Lifetime;
                Vector3 world = _origins[i] + new Vector3(0f, RiseSpeed * _ages[i], 0f);
                Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(label.panel, world, _camera);
                label.style.translate = new Translate(point.x, point.y);
                label.style.opacity = 1f - (t * t);
            }
        }

        // The document builds its tree when it is enabled, which may come after the container builds this.
        private bool Build()
        {
            VisualElement layer = _document.rootVisualElement?.Q("popups");
            if (layer == null)
            {
                return false;
            }

            for (int i = 0; i < Capacity; i++)
            {
                var label = new Label("+1") { pickingMode = PickingMode.Ignore };
                label.AddToClassList("popup");
                label.style.color = s_colors[i % s_colors.Length];
                label.visible = false;
                layer.Add(label);
                _labels[i] = label;
            }

            return true;
        }

        private void OnScoreGained(int points, Vector3 position)
        {
            if (_labels[0] == null)
            {
                return;
            }

            int i = _next;
            _next = (_next + 1) % Capacity;
            // A fixed spread per label keeps a burst from stacking into one blot.
            _origins[i] = position + new Vector3((((i * 37) % 9) - 4) * 0.12f, 0.4f, 0f);
            _ages[i] = 0f;
            _labels[i].style.opacity = 1f;
            _labels[i].visible = true;
        }

        private void OnScoreReset()
        {
            for (int i = 0; i < Capacity; i++)
            {
                _ages[i] = Lifetime;
                if (_labels[i] != null)
                {
                    _labels[i].visible = false;
                }
            }
        }
    }
}
