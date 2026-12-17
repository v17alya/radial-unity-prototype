using System;
using System.Collections.Generic;
using System.Linq;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Game.Levels;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Session
{
    /// <summary>
    /// The run's flow: a touch on the menu launches the balloon; an obstacle touching it ends the run, reaching the
    /// finish wins it. After a loss the next touch replays the level and launches at once; after a win it builds
    /// the next level and shows its menu, and the touch after that launches.
    /// </summary>
    public sealed class GameSession : ITickable, IDisposable
    {
        /// <summary>
        /// A touch this soon after the run ends is the finger still steering, not a request for the next run.
        /// </summary>
        public const float NextRunDelay = 0.35f;

        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;
        private readonly IBalloonContact _contact;
        private readonly LevelRun _level;
        private readonly IRestartable[] _restartables;
        private float _endedFor;

        public GameSession(IDragInput input, BalloonFlight flight, IBalloonContact contact, LevelRun level, IEnumerable<IRestartable> restartables)
        {
            _input = input;
            _flight = flight;
            _contact = contact;
            _level = level;
            _restartables = restartables.ToArray();
            _input.Pressed += OnInputPressed;
            _contact.Hit += OnContactHit;
        }

        public event Action<SessionState>? StateChanged;

        public SessionState State { get; private set; } = SessionState.Ready;

        public void Tick(float deltaTime)
        {
            if (State == SessionState.Playing && _flight.Height >= _level.FinishHeight)
            {
                _flight.Stop();
                End(SessionState.Won);
            }
            else if (State is SessionState.Failed or SessionState.Won)
            {
                _endedFor += deltaTime;
            }
        }

        public void Dispose()
        {
            _input.Pressed -= OnInputPressed;
            _contact.Hit -= OnContactHit;
        }

        private void OnInputPressed()
        {
            if (State == SessionState.Ready)
            {
                Launch();
                return;
            }

            if (State is not (SessionState.Failed or SessionState.Won) || _endedFor < NextRunDelay)
            {
                return;
            }

            bool won = State == SessionState.Won;
            if (won)
            {
                _level.Next();
            }

            for (int i = 0; i < _restartables.Length; i++)
            {
                _restartables[i].Restart();
            }

            if (won)
            {
                SetState(SessionState.Ready);
            }
            else
            {
                Launch();
            }
        }

        private void OnContactHit()
        {
            if (State == SessionState.Playing)
            {
                _flight.Pop();
                End(SessionState.Failed);
            }
        }

        private void End(SessionState state)
        {
            _endedFor = 0f;
            SetState(state);
        }

        private void Launch()
        {
            _flight.Launch();
            SetState(SessionState.Playing);
        }

        private void SetState(SessionState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
