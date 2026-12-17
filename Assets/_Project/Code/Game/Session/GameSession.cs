using System;
using RadialPrototype.Game.Balloon;
using RadialPrototype.Game.Controls;

namespace RadialPrototype.Game.Session
{
    /// <summary>
    /// The run's flow: it waits for the first touch, then the balloon climbs.
    /// </summary>
    public sealed class GameSession : IDisposable
    {
        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;

        public GameSession(IDragInput input, BalloonFlight flight)
        {
            _input = input;
            _flight = flight;
            _input.Pressed += OnInputPressed;
        }

        public event Action<SessionState>? StateChanged;

        public SessionState State { get; private set; } = SessionState.Ready;

        public void Dispose()
        {
            _input.Pressed -= OnInputPressed;
        }

        private void OnInputPressed()
        {
            if (State != SessionState.Ready)
            {
                return;
            }

            _flight.Launch();
            State = SessionState.Playing;
            StateChanged?.Invoke(State);
        }
    }
}
