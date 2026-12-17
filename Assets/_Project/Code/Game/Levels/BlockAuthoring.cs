using UnityEngine;

namespace RadialPrototype.Game.Levels
{
    /// <summary>
    /// A block opened in a scene for editing: its obstacles are this object's children, placed from its origin
    /// (the block's start). The Inspector loads the block into the scene and saves the scene back into it.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Block Authoring")]
    public sealed class BlockAuthoring : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("The block to load and save.")]
        private BlockConfig? _block;

        [SerializeField]
        [Min(0.5f)]
        [Tooltip("Half the play area's width, world units, for the outline only.")]
        private float _halfWidth = 2.8f;

        public BlockConfig? Block => _block;

        internal void SetBlock(BlockConfig block)
        {
            _block = block;
        }

        private void OnDrawGizmos()
        {
            if (_block == null)
            {
                return;
            }

            Vector3 origin = transform.position;
            float length = _block.Length;
            Gizmos.color = new Color(0.3f, 0.8f, 1f);
            Gizmos.DrawLine(origin + new Vector3(-_halfWidth, 0f, 0f), origin + new Vector3(_halfWidth, 0f, 0f));
            Gizmos.DrawLine(origin + new Vector3(-_halfWidth, length, 0f), origin + new Vector3(_halfWidth, length, 0f));
            Gizmos.DrawLine(origin + new Vector3(-_halfWidth, 0f, 0f), origin + new Vector3(-_halfWidth, length, 0f));
            Gizmos.DrawLine(origin + new Vector3(_halfWidth, 0f, 0f), origin + new Vector3(_halfWidth, length, 0f));
            Gizmos.color = new Color(1f, 0.4f, 0.4f, 0.6f);
            Gizmos.DrawLine(origin, origin + new Vector3(0f, length, 0f));
        }
    }
}
