using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Guards
{
    /// <summary>
    /// The project's menus sit under the product's own menu: a [MenuItem] of the Editor assembly under
    /// MenuPaths.Root (or a context or asset menu), a [CreateAssetMenu] of a runtime assembly under the same root,
    /// and every component of a runtime assembly in the Add Component menu under it too, through
    /// [AddComponentMenu] (an empty path hides a component nobody adds by hand).
    /// </summary>
    public static class MenuRules
    {
        private static readonly string[] s_otherRoots = { "CONTEXT/", "Assets/", "GameObject/" };

        public static List<string> Check()
        {
            IEnumerable<KeyValuePair<string, string>> items = TypeCache.GetMethodsWithAttribute<MenuItem>()
                .Where(method => method.DeclaringType.Assembly.GetName().Name == ProjectTypes.AssemblyPrefix + "Editor")
                .SelectMany(method => method.GetCustomAttributes<MenuItem>().Select(item => new KeyValuePair<string, string>(method.DeclaringType.Name + "." + method.Name, item.menuItem)));
            IEnumerable<KeyValuePair<string, string>> assets = ProjectTypes.With<CreateAssetMenuAttribute>()
                .Select(type => new KeyValuePair<string, string>(type.Name, type.GetCustomAttribute<CreateAssetMenuAttribute>().menuName));
            IEnumerable<KeyValuePair<string, string>> components = ProjectTypes.Derived<MonoBehaviour>()
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition)
                .Select(type => new KeyValuePair<string, string>(type.FullName, type.GetCustomAttribute<AddComponentMenu>(false)?.componentMenu));
            return Check(items, assets, components);
        }

        // Violations among menu items, asset menus and components given as owner and path (a component without
        // [AddComponentMenu] as a null path).
        public static List<string> Check(IEnumerable<KeyValuePair<string, string>> items, IEnumerable<KeyValuePair<string, string>> assets, IEnumerable<KeyValuePair<string, string>> components)
        {
            var found = new List<string>();
            foreach (KeyValuePair<string, string> item in items)
            {
                bool placed = item.Value.StartsWith(MenuPaths.Root, StringComparison.Ordinal) || s_otherRoots.Any(root => item.Value.StartsWith(root, StringComparison.Ordinal));
                if (!placed)
                {
                    found.Add($"{item.Key}: menu {item.Value} is outside {MenuPaths.Root}; add its path to MenuPaths");
                }
            }

            foreach (KeyValuePair<string, string> asset in assets)
            {
                if (asset.Value == null || !asset.Value.StartsWith(MenuPaths.Root, StringComparison.Ordinal))
                {
                    found.Add($"{asset.Key}: Create menu {asset.Value} is outside {MenuPaths.Root}; put its path in its assembly's menu constants");
                }
            }

            foreach (KeyValuePair<string, string> component in components)
            {
                if (component.Value == null)
                {
                    found.Add($"{component.Key}: no [AddComponentMenu]; give it a path under {MenuPaths.Root} from its assembly's menu constants");
                }
                else if (component.Value.Length > 0 && !component.Value.StartsWith(MenuPaths.Root, StringComparison.Ordinal))
                {
                    found.Add($"{component.Key}: Add Component path {component.Value} is outside {MenuPaths.Root}");
                }
            }

            return found;
        }
    }
}
