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
    /// finish wins it. A touch on an end screen closes the screen for a moment while the next run is set up behind
    /// it: after a loss the level replays and launches at once; after a win the next level shows its menu, and the
    /// touch after that launches.
    /// </summary>
    public sealed class GameSession : ITickable, IDisposable
    {
        /// <summary>
        /// A touch this soon after the run ends is the finger still steering, not a request for the next run.
        /// </summary>
        public const float NextRunDelay = 0.35f;

        /// <summary>
        /// How long the screen stays closed between runs, seconds.
        /// </summary>
        public const float SwitchTime = 0.25f;

        private readonly IDragInput _input;
        private readonly BalloonFlight _flight;
        private readonly IBalloonContact _contact;
        private readonly LevelRun _level;
        private readonly IRestartable[] _restartables;
        private float _endedFor;
        private bool _toNextLevel;
        private bool _toMenu;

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
                _flight.Finish();
                End(SessionState.Won);
            }
            else if (State is SessionState.Failed or SessionState.Won or SessionState.Switching)
            {
                _endedFor += deltaTime;
                if (State == SessionState.Switching && _endedFor >= SwitchTime)
                {
                    StartNextRun();
                }
            }
        }

        /// <summary>
        /// Closes the end screen into the menu instead of the next run; a won level still moves on to the next one. A
        /// run still going is given up.
        /// </summary>
        public void ToMenu()
        {
            if (State == SessionState.Playing)
            {
                GiveUp(true);
                return;
            }

            CloseEndScreen(true);
        }

        /// <summary>
        /// Gives up the run and starts the level again at once.
        /// </summary>
        public void RestartRun()
        {
            if (State == SessionState.Playing)
            {
                GiveUp(false);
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

            CloseEndScreen(false);
        }

        // Straight to the closed screen, with no end screen in between.
        private void GiveUp(bool toMenu)
        {
            _flight.Stop();
            _toNextLevel = false;
            _toMenu = toMenu;
            End(SessionState.Switching);
        }

        private void CloseEndScreen(bool toMenu)
        {
            if (State is not (SessionState.Failed or SessionState.Won) || _endedFor < NextRunDelay)
            {
                return;
            }

            _toNextLevel = State == SessionState.Won;
            _toMenu = toMenu;
            End(SessionState.Switching);
        }

        private void StartNextRun()
        {
            if (_toNextLevel)
            {
                _level.Next();
            }

            for (int i = 0; i < _restartables.Length; i++)
            {
                _restartables[i].Restart();
            }

            if (_toNextLevel || _toMenu)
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
                _flight.Stop();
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
            _flight.Launch(_level.FinishHeight);
            SetState(SessionState.Playing);
        }

        private void SetState(SessionState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
