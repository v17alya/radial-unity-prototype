using System;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Playfield;
using RadialPrototype.Game.Session;
using UnityEngine;

namespace RadialPrototype.Game.Effects
{
    /// <summary>
    /// Plays the effects for how a run ends: shreds when the balloon pops, stars on a win; a new run clears them.
    /// </summary>
    public sealed class EffectsPresenter : IDisposable
    {
        // Stars fill the screen around its centre, in front of the obstacles.
        private static readonly Vector2 s_starsViewport = new Vector2(0.5f, 0.55f);
        private const float StarsDepth = -2f;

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
                case SessionState.Playing:
                    _view.Clear();
                    break;
                case SessionState.Failed:
                    _view.Pop(new Vector3(0f, _flight.Height, 0f));
                    break;
                case SessionState.Won:
                    Vector2 centre = _rig.PlanePoint(s_starsViewport);
                    _view.Celebrate(new Vector3(centre.x, _flight.Height + centre.y, StarsDepth));
                    break;
            }
        }
    }
}
