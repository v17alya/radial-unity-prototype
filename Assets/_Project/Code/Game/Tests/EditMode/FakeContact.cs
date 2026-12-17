using System;
using RadialPrototype.Game.Balloon;

namespace RadialPrototype.Game.Tests
{
    public sealed class FakeContact : IBalloonContact
    {
        public event Action Hit;

        public void Touch()
        {
            Hit?.Invoke();
        }
    }
}
