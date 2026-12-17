using System;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Effects
{
    /// <summary>
    /// Plays the effects for how a run ends: the veil and confetti at once on a loss, the veil and stars after a
    /// short pause on a win; the next run clears them.
    /// </summary>
    public sealed class EffectsPresenter : IDisposable
    {
        /// <summary>
        /// How long the balloon rests on the finish before the win screen fades in, seconds. The win screen's style
        /// waits as long.
        /// </summary>
        public const float WinPause = 0.5f;

        private static readonly Rect s_screen = new Rect(0f, 0f, 1f, 1f);

        // The particles fly in front of the obstacles and the veil.
        private const float ParticlesDepth = -2f;

        private readonly EffectsView _view;
        private readonly GameSession _session;
        private readonly BalloonFlight _flight;
        private readonly CameraRig _rig;

        public EffectsPresenter(EffectsView view, GameSession session, BalloonFlight flight, CameraRig rig)
        {
            _view = view;
            _session = session;
            _flight = flight;
            _rig = rig;
            _session.StateChanged += OnStateChanged;
        }

        public void Dispose()
        {
            _session.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(SessionState state)
        {
            switch (state)
            {
                case SessionState.Ready:
                case SessionState.Playing:
                    _view.Clear();
                    break;
                case SessionState.Failed:
                    _view.Veil(0f);
                    _view.SprayConfetti(ScreenCentre(), ScreenHalfSize());
                    break;
                case SessionState.Won:
                    _view.Veil(WinPause);
                    _view.SprayStars(ScreenCentre(), ScreenHalfSize());
                    break;
            }
        }

        private Vector3 ScreenCentre()
        {
            Rect screen = _rig.PlaneArea(s_screen);
            return new Vector3(screen.center.x, _flight.Height + screen.center.y, ParticlesDepth);
        }

        private Vector2 ScreenHalfSize()
        {
            return _rig.PlaneArea(s_screen).size * 0.5f;
        }
    }
}
