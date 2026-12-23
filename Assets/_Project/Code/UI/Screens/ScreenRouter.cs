using System;
using System.Globalization;
using PrimeTween;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Levels;
using RadialPrototype.Game.Progress;
using RadialPrototype.Game.Scoring;
using RadialPrototype.Game.Session;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// Shows the screen that matches the session: the menu before a launch, the HUD while playing, and the fail or
    /// win screen over the dimmed HUD at the end of a run. Screens fade in and out (the timing is in the style
    /// sheet); between runs a black curtain closes, and the screens behind it change at once. Every screen lets
    /// touches through: a tap anywhere is read by the game's input, not by the UI.
    /// </summary>
    public sealed class ScreenRouter : ILateTickable, IPressFilter, IDisposable
    {
        private const string HiddenClass = "screen--hidden";
        private const string DimmedClass = "screen--dimmed";
        private const string CurtainShownClass = "curtain--shown";
        private const string SlidingClass = "carousel__row--sliding";
        private const string CurrentItemClass = "carousel__item--current";
        private const string FarItemClass = "carousel__item--far";
        private const string GoneItemClass = "carousel__item--gone";
        private const string HomeClass = "end__icon--right";
        private const string ChartClass = "end__icon--left";
        // The opacity of .carousel__item--far in Game.uss.
        private const float FarItemOpacity = 0.25f;
        private const int MiddleSlot = 2;
        private const float ButtonMargin = 24f;

        // A small carousel item with its side margins, in UI units: the row's step from one level to the next.
        private const float CarouselStep = 96f;

        // The menu's progress grows once the menu has begun to fade in, seconds.
        private const float GrowDelay = 0.25f;
        private const float GrowTime = 0.6f;

        // After a win the menu first shows the won level, then slides to the next one, milliseconds.
        private const long SlideDelay = 700;
        private const long SlideTime = 400;

        private readonly GameSession _session;
        private readonly LevelRun _level;
        private readonly ScoreTotals _score;
        private readonly BestProgress _best;
        private readonly UIDocument _document;
        private readonly Label[] _carousel = new Label[5];
        private VisualElement _menu;
        private VisualElement _gear;
        private VisualElement _hud;
        private VisualElement _fail;
        private VisualElement _win;
        private VisualElement _curtain;
        private VisualElement _carouselRow;
        private Label _menuScore;
        private Label _menuBest;
        private Label _menuBestCaption;
        private VisualElement _menuFill;
        private Label _menuPercent;
        private Label _winTitle;
        private Label _winScore;
        private Label _winBest;
        private Label _failScore;
        private Label _failBest;
        private SessionState _shownState;
        private bool _isAfterWin;
        private bool _hasShownMenu;
        private Tween _menuGrowth;

        public ScreenRouter(UIDocument document, GameSession session, LevelRun level, ScoreTotals score, BestProgress best, PressFilters pressFilters)
        {
            pressFilters.Add(this);
            _best = best;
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
            _gear = root.Q(className: "menu__gear");
            _hud = root.Q("hud");
            _fail = root.Q("fail");
            _win = root.Q("win");
            _curtain = root.Q("curtain");
            _menuScore = root.Q<Label>("menu-score");
            _menuBest = root.Q<Label>("menu-best");
            _menuBestCaption = root.Q<Label>("menu-best-caption");
            _menuFill = root.Q("menu-progress-fill");
            _menuPercent = root.Q<Label>("menu-progress-text");
            _carouselRow = root.Q("menu-carousel-row");
            _carousel[0] = root.Q<Label>("menu-level-before-2");
            _carousel[1] = root.Q<Label>("menu-level-before-1");
            _carousel[2] = root.Q<Label>("menu-level");
            _carousel[3] = root.Q<Label>("menu-level-after-1");
            _carousel[4] = root.Q<Label>("menu-level-after-2");
            _winTitle = root.Q<Label>("win-title");
            _winScore = root.Q<Label>("win-score");
            _winBest = root.Q<Label>("win-best");
            _failScore = root.Q<Label>("fail-score");
            _failBest = root.Q<Label>("fail-best");
            // Every screen starts out of the layout; the session's screen then fades in.
            foreach (VisualElement screen in new[] { _menu, _hud, _fail, _win })
            {
                screen.style.display = DisplayStyle.None;
                screen.AddToClassList(HiddenClass);
                screen.RegisterCallback<TransitionEndEvent>(OnScreenFaded);
            }

            VisualElement safeArea = root.Q("safe-area");
            root.RegisterCallback<GeometryChangedEvent>(_ => FitSafeArea(safeArea));
            _shownState = _session.State;
            Show(_session.State);
        }

        // A tap on a screen's own button is not a tap on the game: the gear opens the settings (SettingsPresenter), home
        // opens the menu, the chart is a stub.
        public bool Ignores(Vector2 screenPosition)
        {
            if (_shownState == SessionState.Ready)
            {
                return Hits(_gear, screenPosition);
            }

            if (_shownState is not (SessionState.Failed or SessionState.Won))
            {
                return false;
            }

            VisualElement screen = _shownState == SessionState.Failed ? _fail : _win;
            if (Hits(screen.Q(className: HomeClass), screenPosition))
            {
                _session.ToMenu();
                return true;
            }

            return Hits(screen.Q(className: ChartClass), screenPosition);
        }

        public void Dispose()
        {
            _session.StateChanged -= Show;
            _menuGrowth.Stop();
        }

        internal static void SetShown(VisualElement screen, bool isShown, bool isBehindCurtain)
        {
            bool isHidden = screen.ClassListContains(HiddenClass);
            if (!isShown && isBehindCurtain)
            {
                screen.AddToClassList(HiddenClass);
                screen.style.display = DisplayStyle.None;
                return;
            }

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
        internal static void OnScreenFaded(TransitionEndEvent faded)
        {
            if (faded.target is VisualElement screen && screen.ClassListContains(HiddenClass))
            {
                screen.style.display = DisplayStyle.None;
            }
        }

        private static bool Hits(VisualElement element, Vector2 screenPosition)
        {
            if (element == null || element.panel == null)
            {
                return false;
            }

            Vector2 point = RuntimePanelUtils.ScreenToPanel(element.panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));
            Rect area = element.worldBound;
            return Rect.MinMaxRect(area.xMin - ButtonMargin, area.yMin - ButtonMargin, area.xMax + ButtonMargin, area.yMax + ButtonMargin).Contains(point);
        }

        private static string Text(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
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

        // The current level sits in the middle, two before and two after it on the sides; there is no level 0.
        private void FillCarousel(int current)
        {
            for (int i = 0; i < _carousel.Length; i++)
            {
                int number = current + i - 2;
                _carousel[i].text = number >= 1 ? Text(number) : string.Empty;
                _carousel[i].visible = number >= 1;
            }
        }

        // Marks the item in the given slot as the current level and fades the others by their distance from it.
        private void MarkCarousel(int currentSlot)
        {
            for (int i = 0; i < _carousel.Length; i++)
            {
                int distance = Mathf.Abs(i - currentSlot);
                _carousel[i].EnableInClassList(CurrentItemClass, distance == 0);
                _carousel[i].EnableInClassList(FarItemClass, distance == 2);
                _carousel[i].EnableInClassList(GoneItemClass, distance > 2);
            }
        }

        private void SlideCarousel()
        {
            _carouselRow.AddToClassList(SlidingClass);
            MarkCarousel(MiddleSlot + 1);
            Tween.Custom(this, 0f, -CarouselStep, SlideTime / 1000f, (router, x) => router._carouselRow.style.translate = new Translate(x, 0f), Ease.InOutSine)
                .OnComplete(this, router => router.SettleCarousel());
        }

        // The slid row looks the same as the next level's row at rest, so it is swapped for it at once.
        private void SettleCarousel()
        {
            _carouselRow.RemoveFromClassList(SlidingClass);
            FillCarousel(_level.Number);
            MarkCarousel(MiddleSlot);
            _carouselRow.style.translate = new Translate(0f, 0f);

            // The level two steps ahead had no item in the slid row: it fades in instead of popping up.
            VisualElement newcomer = _carousel[_carousel.Length - 1];
            newcomer.style.opacity = 0f;
            Tween.Custom(newcomer, 0f, FarItemOpacity, SlideTime / 1000f, (item, x) => item.style.opacity = x, Ease.InOutSine)
                .OnComplete(newcomer, item => item.style.opacity = StyleKeyword.Null);
        }

        private void Show(SessionState state)
        {
            if (_menu == null)
            {
                return;
            }

            bool isBehindCurtain = _shownState == SessionState.Switching;
            _shownState = state;
            _curtain.EnableInClassList(CurtainShownClass, state == SessionState.Switching);
            if (state == SessionState.Switching)
            {
                // The end screen stays while the curtain closes over it.
                return;
            }

            bool isEnd = state is SessionState.Failed or SessionState.Won;
            if (isEnd)
            {
                _isAfterWin = state == SessionState.Won;
            }

            SetShown(_menu, state == SessionState.Ready, isBehindCurtain);
            SetShown(_hud, state == SessionState.Playing || isEnd, isBehindCurtain);
            _hud.EnableInClassList(DimmedClass, isEnd);
            SetShown(_fail, state == SessionState.Failed, isBehindCurtain);
            SetShown(_win, state == SessionState.Won, isBehindCurtain);
            switch (state)
            {
                case SessionState.Ready:
                    FillMenu();
                    break;
                case SessionState.Failed:
                    _failScore.text = Text(_score.Total);
                    _failBest.text = "BEST : " + Text(_score.Best);
                    break;
                case SessionState.Won:
                    _winTitle.text = "LEVEL " + Text(_level.Number) + "\nCOMPLETE";
                    _winScore.text = Text(_score.Total);
                    _winBest.text = "BEST : " + Text(_score.Best);
                    break;
            }
        }

        private void FillMenu()
        {
            _menuScore.text = Text(_score.Total);
            _menuBest.text = Text(_score.Best);
            _menuBestCaption.text = _score.IsNewBest ? "NEW BEST:" : "BEST:";
            _carouselRow.RemoveFromClassList(SlidingClass);
            _carouselRow.style.translate = new Translate(0f, 0f);
            MarkCarousel(MiddleSlot);
            if (_isAfterWin)
            {
                _isAfterWin = false;
                FillCarousel(_level.Number - 1);
                _carouselRow.schedule.Execute(SlideCarousel).ExecuteLater(SlideDelay);
            }
            else
            {
                FillCarousel(_level.Number);
            }

            int percent = Mathf.RoundToInt(_best.Value * 100f);
            _menuPercent.text = Text(percent) + "%";

            // At launch the bar stands at its value from the first frame; after a run it grows from empty.
            _menuGrowth.Stop();
            if (!_hasShownMenu)
            {
                _hasShownMenu = true;
                SetMenuProgress(percent);
                return;
            }

            SetMenuProgress(0f);
            _menuGrowth = Tween.Custom(this, 0f, percent, GrowTime, (router, x) => router.SetMenuProgress(x), Ease.OutQuad, startDelay: GrowDelay);
        }

        private void SetMenuProgress(float percent)
        {
            _menuFill.style.width = Length.Percent(percent);
        }
    }
}
