using System;
using System.Collections.Generic;
using System.Linq;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;
using RadialPrototype.Shared.Ticking;

namespace RadialPrototype.Game.Session
{
    /// <summary>
    /// The run's flow: the first touch launches the balloon; an obstacle touching it ends the run; the next touch
    /// puts everything back and launches again at once.
    /// </summary>
    public sealed class GameSession : ITickable, IDisposable
    {
        /// <summary>
        /// A touch this soon after the pop is the finger still steering, not a retry.
        /// </summary>
        public const float RetryDelay = 0.35f;

        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;
        private readonly IBalloonContact _contact;
        private readonly IRestartable[] _restartables;
        private float _failedFor;

        public GameSession(IDragInput input, BalloonFlight flight, IBalloonContact contact, IEnumerable<IRestartable> restartables)
        {
            _input = input;
            _flight = flight;
            _contact = contact;
            _restartables = restartables.ToArray();
            _input.Pressed += OnInputPressed;
            _contact.Hit += OnContactHit;
        }

        public event Action<SessionState>? StateChanged;

        public SessionState State { get; private set; } = SessionState.Ready;

        public void Tick(float deltaTime)
        {
            if (State == SessionState.Failed)
            {
                _failedFor += deltaTime;
            }
        }

        public void Dispose()
        {
            _input.Pressed -= OnInputPressed;
            _contact.Hit -= OnContactHit;
        }

        private void OnInputPressed()
        {
            if (State == SessionState.Failed && _failedFor >= RetryDelay)
            {
                for (int i = 0; i < _restartables.Length; i++)
                {
                    _restartables[i].Restart();
                }

                Launch();
            }
            else if (State == SessionState.Ready)
            {
                Launch();
            }
        }

        private void OnContactHit()
        {
            if (State != SessionState.Playing)
            {
                return;
            }

            _flight.Pop();
            _failedFor = 0f;
            SetState(SessionState.Failed);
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
