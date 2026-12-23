using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Fracture
{
    /// <summary>
    /// Which obstacle a collider is a piece of. The first piece seen brings in all the pieces of its obstacle, so
    /// one that later drifts off, alone or in a chunk, is still known though it has left the obstacle's hierarchy.
    /// </summary>
    public sealed class PieceOwners
    {
        private readonly Dictionary<Collider, Fracturable?> _owners = new Dictionary<Collider, Fracturable?>();

        /// <returns>False for a collider the vortex can't eat.</returns>
        public bool TryGet(Collider collider, out Fracturable? owner)
        {
            if (!_owners.TryGetValue(collider, out owner))
            {
                owner = collider.GetComponentInParent<Fracturable>();
                _owners[collider] = owner;
                for (int i = 0; owner != null && i < owner.PieceCount; i++)
                {
                    _owners[owner.PieceCollider(i)] = owner;
                }
            }

            return owner != null;
        }
    }
}
