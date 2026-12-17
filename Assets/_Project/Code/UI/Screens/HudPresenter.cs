using System.Globalization;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// The HUD: the climb's progress to the finish between this level's number and the next, and the score
    /// under the balloon.
    /// </summary>
    public sealed class HudPresenter : ILateTickable
    {
        private static readonly Vector3 s_scoreOffset = new Vector3(0f, -1.7f, 0f);

        private readonly BalloonFlight _flight;
        private readonly BalloonView _balloon;
        private readonly LevelRun _level;
        private readonly ScoreTotals _score;
        private readonly Camera _camera;
        private readonly UIDocument _document;
        private VisualElement _fill;
        private Label _levelLabel;
        private Label _nextLabel;
        private Label _scoreLabel;
        private int _shownLevel = -1;
        private int _shownScore = -1;

        public HudPresenter(UIDocument document, BalloonFlight flight, BalloonView balloon, LevelRun level, ScoreTotals score, CameraRig rig)
        {
            _flight = flight;
            _balloon = balloon;
            _level = level;
            _score = score;
            _camera = rig.Camera;
            _document = document;
        }

        public void LateTick(float deltaTime)
        {
            if (_fill == null)
            {
                VisualElement root = _document.rootVisualElement;
                if (root == null)
                {
                    return;
                }

                _fill = root.Q("hud-fill");
                _levelLabel = root.Q<Label>("hud-level");
                _nextLabel = root.Q<Label>("hud-next");
                _scoreLabel = root.Q<Label>("balloon-score");
            }

            _fill.style.width = Length.Percent(100f * Mathf.Clamp01(_flight.Height / _level.FinishHeight));
            if (_shownLevel != _level.Number)
            {
                _shownLevel = _level.Number;
                _levelLabel.text = _shownLevel.ToString(CultureInfo.InvariantCulture);
                _nextLabel.text = (_shownLevel + 1).ToString(CultureInfo.InvariantCulture);
            }

            // The number changes only when a piece is swallowed, so the string is built only then.
            if (_shownScore != _score.Total)
            {
                _shownScore = _score.Total;
                _scoreLabel.text = _shownScore.ToString(CultureInfo.InvariantCulture);
            }

            // The menu and the end screens show the score themselves.
            _scoreLabel.EnableInClassList("balloon-score--hidden", !_flight.IsFlying);
            Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(_scoreLabel.panel, _balloon.transform.position + s_scoreOffset, _camera);
            _scoreLabel.style.translate = new Translate(point.x, point.y);
        }
    }
}
