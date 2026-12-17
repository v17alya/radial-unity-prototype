using UnityEngine;

namespace RadialPrototype.Game.Scenery
{
    /// <summary>
    /// The colour themes levels take in turn: level 1 the first, and after the last the list starts over.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Scenery Config", fileName = nameof(SceneryConfig))]
    public sealed class SceneryConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Themes in level order; the list repeats.")]
        private SkyTheme[] _themes =
        {
            new SkyTheme(new Color(0.36f, 0.58f, 0.55f), new Color(0.8f, 0.86f, 0.56f), new Color(0.86f, 0.3f, 0.3f)),
        };

        /// <summary>
        /// The theme of a level counted from 1.
        /// </summary>
        public SkyTheme ThemeFor(int levelNumber)
        {
            int index = (Mathf.Max(levelNumber, 1) - 1) % _themes.Length;
            return _themes[index];
        }

        internal void SetThemes(SkyTheme[] themes)
        {
            _themes = themes;
        }
    }
}
