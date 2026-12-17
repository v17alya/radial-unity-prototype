using System;
using System.Collections.Generic;
using System.Linq;
using RadialPrototype.Shared.Ticking;
using Reflex.Attributes;
using UnityEngine;

namespace RadialPrototype.App.Boot
{
    /// <summary>
    /// The one Update in the game: plain classes tick here in registration order, so their order is explicit.
    /// </summary>
    [AddComponentMenu(AppMenus.Root + "Ticker")]
    public sealed class Ticker : MonoBehaviour
    {
        private ITickable[] _tickables = Array.Empty<ITickable>();
        private ILateTickable[] _lateTickables = Array.Empty<ILateTickable>();

        [Inject]
        private void Construct(IEnumerable<ITickable> tickables, IEnumerable<ILateTickable> lateTickables)
        {
            _tickables = tickables.ToArray();
            _lateTickables = lateTickables.ToArray();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _tickables.Length; i++)
            {
                _tickables[i].Tick(deltaTime);
            }
        }

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _lateTickables.Length; i++)
            {
                _lateTickables[i].LateTick(deltaTime);
            }
        }
    }
}
