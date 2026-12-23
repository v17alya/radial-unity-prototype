using System.Globalization;
using RadialPrototype.Game.Audio;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Haptics;
using RadialPrototype.Game.Session;
using RadialPrototype.Game.Settings;
using RadialPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace RadialPrototype.UI.Screens
{
    /// <summary>
    /// The settings window: the volumes of the music and of the sounds, the vibration and the credits with links. A gear
    /// in the menu and in the HUD opens it; the cross or a tap beside the panel closes it. While it is open no touch
    /// reaches the game. Over a run it pauses the game and also offers a restart and the way to the menu. A change works
    /// at once and is saved on closing.
    /// </summary>
    public sealed class SettingsPresenter : ILateTickable
    {
        private const string UpworkUrl = "https://www.upwork.com/freelancers/vitaliinovosad3d";
        private const string FiverrUrl = "https://www.fiverr.com/v17al11";
        private const string SwitchOnClass = "switch--on";
        private const string InRunClass = "settings--in-run";
        private const string CoveredClass = "layer--covered";

        private readonly UIDocument _document;
        private readonly GameSession _session;
        private readonly GamePause _pause;
        private readonly PressFilters _filters;
        private readonly IPlayerSettings _settings;
        private readonly AudioPresenter _audio;
        private readonly HapticsPresenter _haptics;
        private VisualElement _window;
        private VisualElement[] _layers;
        private VisualElement _vibration;

        public SettingsPresenter(UIDocument document, GameSession session, GamePause pause, PressFilters filters, IPlayerSettings settings, AudioPresenter audio, HapticsPresenter haptics)
        {
            _document = document;
            _session = session;
            _pause = pause;
            _filters = filters;
            _settings = settings;
            _audio = audio;
            _haptics = haptics;
        }

        public void LateTick(float deltaTime)
        {
            VisualElement root = _document.rootVisualElement;
            if (_window != null || root == null)
            {
                return;
            }

            _window = root.Q("settings");
            _layers = new[] { root.Q("popups"), root.Q("menu"), root.Q("safe-area") };
            _window.style.display = DisplayStyle.None;
            _window.RegisterCallback<TransitionEndEvent>(ScreenRouter.OnScreenFaded);
            _window.RegisterCallback<ClickEvent>(OnWindowClicked);

            // The line icons only draw by default; these are buttons.
            foreach (string name in new[] { "menu-gear", "hud-gear", "settings-close", "settings-restart", "settings-home" })
            {
                root.Q(name).pickingMode = PickingMode.Position;
            }

            root.Q("menu-gear").RegisterCallback<ClickEvent>(_ => Open());
            root.Q("hud-gear").RegisterCallback<ClickEvent>(_ => Open());
            root.Q("settings-close").RegisterCallback<ClickEvent>(_ => Close());
            root.Q("settings-restart").RegisterCallback<ClickEvent>(_ => Restart());
            root.Q("settings-home").RegisterCallback<ClickEvent>(_ => GoHome());

            VolumeSlider music = Slider("music", _settings.Music);
            music.Changed += value => _settings.Music = value;
            VolumeSlider sfx = Slider("sfx", _settings.Sfx);
            sfx.Changed += value => _settings.Sfx = value;

            // The new volume of the sounds is heard on a sound.
            sfx.Released += _audio.PlayTap;

            _vibration = root.Q("settings-vibration");
            _vibration.EnableInClassList(SwitchOnClass, _settings.IsVibrationOn);
            _vibration.RegisterCallback<ClickEvent>(_ => ToggleVibration());
            root.Q("settings-upwork").RegisterCallback<ClickEvent>(_ => Application.OpenURL(UpworkUrl));
            root.Q("settings-fiverr").RegisterCallback<ClickEvent>(_ => Application.OpenURL(FiverrUrl));
        }

        private static string Percent(float value)
        {
            return Mathf.RoundToInt(value * 100f).ToString(CultureInfo.InvariantCulture) + "%";
        }

        private VolumeSlider Slider(string name, float value)
        {
            VolumeSlider slider = _window.Q<VolumeSlider>("settings-" + name);
            Label text = _window.Q<Label>("settings-" + name + "-value");
            slider.SetValueWithoutNotify(value);
            text.text = Percent(value);
            slider.Changed += changed => text.text = Percent(changed);
            return slider;
        }

        private void Open()
        {
            // On the end screens the HUD's gear is dimmed out, and a tap there is a tap anywhere.
            bool isInRun = _session.State == SessionState.Playing;
            if (_filters.IsModal || !(isInRun || _session.State == SessionState.Ready))
            {
                return;
            }

            _filters.IsModal = true;
            _window.EnableInClassList(InRunClass, isInRun);
            if (isInRun)
            {
                _pause.Pause();
            }

            _audio.PlayTap();
            ScreenRouter.SetShown(_window, true, false);
            SetCovered(true);
        }

        private void Close()
        {
            if (Hide())
            {
                _audio.PlayTap();
            }
        }

        // The session's own change of state taps for these two.
        private void Restart()
        {
            if (Hide())
            {
                _session.RestartRun();
            }
        }

        private void GoHome()
        {
            if (Hide())
            {
                _session.ToMenu();
            }
        }

        // False when the window is already closing: a second click on it does nothing.
        private bool Hide()
        {
            if (!_filters.IsModal)
            {
                return false;
            }

            _filters.IsModal = false;
            _settings.Save();
            _pause.Resume();
            ScreenRouter.SetShown(_window, false, false);
            SetCovered(false);
            return true;
        }

        // The window is see-through, so the texts under it fade out.
        private void SetCovered(bool isCovered)
        {
            foreach (VisualElement layer in _layers)
            {
                layer.EnableInClassList(CoveredClass, isCovered);
            }
        }

        private void OnWindowClicked(ClickEvent clicked)
        {
            // The veil itself, not the controls on it.
            if (clicked.target == _window)
            {
                Close();
            }
        }

        private void ToggleVibration()
        {
            _settings.IsVibrationOn = !_settings.IsVibrationOn;
            _vibration.EnableInClassList(SwitchOnClass, _settings.IsVibrationOn);
            _audio.PlayTap();
            _haptics.PlayTap();
        }
    }
}
