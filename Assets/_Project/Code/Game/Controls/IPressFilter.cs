using UnityEngine;

namespace RadialPrototype.Game.Controls
{
    /// <summary>
    /// Keeps presses on a part of the screen from counting as a tap anywhere, such as a button drawn over the game.
    /// </summary>
    public interface IPressFilter
    {
        bool Ignores(Vector2 screenPosition);
    }
}
