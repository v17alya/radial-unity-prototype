using System;
using RadialPrototype.Game.Controls;
using UnityEngine;

namespace RadialPrototype.Game.Tests
{
    public sealed class FakeDragInput : IDragInput
    {
        public event Action Pressed;

        public bool IsHeld => false;

        public Vector2 Delta => Vector2.zero;

        public void Press()
        {
            Pressed?.Invoke();
        }
    }
}
