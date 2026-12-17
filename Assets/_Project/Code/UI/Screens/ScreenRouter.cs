using System;
using System.Globalization;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// Shows the screen that matches the session: the menu before the first launch, the HUD while playing, and
    /// the fail or win screen at the end of a run. Screens fade in and out (the timing is in the style sheet).
    /// Every screen lets touches through: a tap anywhere is read by the game's input, not by the UI.
    /// </summary>
    public sealed class ScreenRouter : ILateTickable, IDisposable
    {
        private const string HiddenClass = "screen--hidden";

        private readonly GameSession _session;
        private readonly LevelRun _level;
        private readonly ScoreTotals _score;
        private readonly UIDocument _document;
        private VisualElement _menu;
        private VisualElement _hud;
        private VisualElement _fail;
        private VisualElement _win;
        private Label _menuScore;
        private Label _menuBest;
        private Label _menuLevel;
        private Label _winTitle;
        private Label _winScore;
        private Label _winBest;

        public ScreenRouter(UIDocument document, GameSession session, LevelRun level, ScoreTotals score)
        {
            _session = session;
            _level = level;
            _score = score;
            _document = document;
            _session.StateChanged += Show;
        }

        public void LateTick(float deltaTime)
        {
            // The document builds its tree when it is enabled, which may come after the container builds this.
            if (_menu != null || _document.rootVisualElement == null)
            {
                return;
            }

            VisualElement root = _document.rootVisualElement;
            _menu = root.Q("menu");
            _hud = root.Q("hud");
            _fail = root.Q("fail");
            _win = root.Q("win");
            _menuScore = root.Q<Label>("menu-score");
            _menuBest = root.Q<Label>("menu-best");
            _menuLevel = root.Q<Label>("menu-level");
            _winTitle = root.Q<Label>("win-title");
            _winScore = root.Q<Label>("win-score");
            _winBest = root.Q<Label>("win-best");
            // Every screen starts out of the layout; the session's screen then fades in.
            foreach (VisualElement screen in new[] { _menu, _hud, _fail, _win })
            {
                screen.style.display = DisplayStyle.None;
                screen.AddToClassList(HiddenClass);
                screen.RegisterCallback<TransitionEndEvent>(OnScreenFaded);
            }

            VisualElement safeArea = root.Q("safe-area");
            root.RegisterCallback<GeometryChangedEvent>(_ => FitSafeArea(safeArea));
            Show(_session.State);
        }

        public void Dispose()
        {
            _session.StateChanged -= Show;
        }

        private static string Text(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static void SetShown(VisualElement screen, bool isShown)
        {
            bool isHidden = screen.ClassListContains(HiddenClass);
            if (isShown && (isHidden || screen.resolvedStyle.display == DisplayStyle.None))
            {
                // The screen enters the layout transparent, and the fade starts on the next frame.
                screen.style.display = DisplayStyle.Flex;
                screen.AddToClassList(HiddenClass);
                screen.schedule.Execute(() => screen.RemoveFromClassList(HiddenClass));
            }
            else if (!isShown && !isHidden && screen.resolvedStyle.display != DisplayStyle.None)
            {
                screen.AddToClassList(HiddenClass);
            }
        }

        // A faded-out screen leaves the layout.
        private static void OnScreenFaded(TransitionEndEvent faded)
        {
            if (faded.target is VisualElement screen && screen.ClassListContains(HiddenClass))
            {
                screen.style.display = DisplayStyle.None;
            }
        }

        // Notches and home indicators cut into the screen edges: the screens keep clear of them.
        private static void FitSafeArea(VisualElement area)
        {
            Rect safe = Screen.safeArea;
            IPanel panel = area.panel;
            Vector2 topLeft = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMin, Screen.height - safe.yMax));
            Vector2 bottomRight = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(Screen.width - safe.xMax, safe.yMin));
            area.style.paddingLeft = topLeft.x;
            area.style.paddingTop = topLeft.y;
            area.style.paddingRight = bottomRight.x;
            area.style.paddingBottom = bottomRight.y;
        }

        private void Show(SessionState state)
        {
            if (_menu == null)
            {
                return;
            }

            SetShown(_menu, state == SessionState.Ready);
            SetShown(_hud, state == SessionState.Playing);
            SetShown(_fail, state == SessionState.Failed);
            SetShown(_win, state == SessionState.Won);
            if (state == SessionState.Ready)
            {
                _menuScore.text = Text(_score.Total);
                _menuBest.text = Text(_score.Best);
                _menuLevel.text = Text(_level.Number);
            }
            else if (state == SessionState.Won)
            {
                _winTitle.text = "LEVEL " + Text(_level.Number) + "\nCOMPLETE";
                _winScore.text = Text(_score.Total);
                _winBest.text = "BEST: " + Text(_score.Best);
            }
        }
    }
}
