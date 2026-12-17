using System;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// A "+1" appears where a piece is swallowed, drifts up the screen and fades, at most once per the config's
    /// interval. It moves in screen space, so the climbing world does not carry it away. The labels are made
    /// once; when all are in the air, the oldest is taken for the newest point.
    /// </summary>
    public sealed class ScorePopups : ILateTickable, IDisposable
    {
        private readonly ScorePopupConfig _config;
        private readonly RunScore _score;
        private readonly Camera _camera;
        private readonly UIDocument _document;
        private readonly Label[] _labels;
        private readonly Vector2[] _starts;
        private readonly float[] _ages;
        private int _next;
        private float _sinceLast;

        public ScorePopups(ScorePopupConfig config, UIDocument document, RunScore score, CameraRig rig)
        {
            _config = config;
            _score = score;
            _labels = new Label[config.Capacity];
            _starts = new Vector2[config.Capacity];
            _ages = new float[config.Capacity];
            _sinceLast = config.Interval;
            _camera = rig.Camera;
            _document = document;
            for (int i = 0; i < _ages.Length; i++)
            {
                _ages[i] = config.Lifetime;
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

            _sinceLast += deltaTime;
            float lifetime = _config.Lifetime;
            for (int i = 0; i < _labels.Length; i++)
            {
                if (_ages[i] >= lifetime)
                {
                    continue;
                }

                _ages[i] += deltaTime;
                Label label = _labels[i];
                if (_ages[i] >= lifetime)
                {
                    label.visible = false;
                    continue;
                }

                float t = _ages[i] / lifetime;
                Vector2 start = _starts[i];
                label.style.translate = new Translate(start.x, start.y - (_config.RiseSpeed * _ages[i]));
                // Full strength for the first half, then a fade.
                label.style.opacity = Mathf.Clamp01(2f - (2f * t));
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

            for (int i = 0; i < _labels.Length; i++)
            {
                var label = new Label("+1") { pickingMode = PickingMode.Ignore };
                label.AddToClassList("popup");
                Color[] colors = _config.Colors;
                label.style.color = colors.Length > 0 ? colors[i % colors.Length] : Color.white;
                label.visible = false;
                layer.Add(label);
                _labels[i] = label;
            }

            return true;
        }

        private void OnScoreGained(int points, Vector3 position)
        {
            if (_labels[0] == null || _sinceLast < _config.Interval)
            {
                return;
            }

            _sinceLast = 0f;
            int i = _next;
            _next = (_next + 1) % _labels.Length;
            Label label = _labels[i];
            Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(label.panel, position, _camera);

            // A fixed scatter per label keeps labels close in time from stacking.
            float side = ((((i * 37) % 9) - 4) / 4f) * _config.Spread;
            _starts[i] = point + new Vector2(side, -_config.Lift);
            label.style.translate = new Translate(_starts[i].x, _starts[i].y);
            _ages[i] = 0f;
            _labels[i].style.opacity = 1f;
            _labels[i].visible = true;
        }

        private void OnScoreReset()
        {
            for (int i = 0; i < _labels.Length; i++)
            {
                _ages[i] = _config.Lifetime;
                if (_labels[i] != null)
                {
                    _labels[i].visible = false;
                }
            }
        }
    }
}
