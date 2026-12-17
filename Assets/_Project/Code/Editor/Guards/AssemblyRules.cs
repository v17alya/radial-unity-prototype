using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Compilation;

namespace RadialPrototype.Editor.Guards
{
    /// <summary>
    /// The areas' references point one way: an area references only areas of a lower rank, so no cycle and no
    /// shortcut from logic up to the UI or the composition root. Every area references Shared; the DI container
    /// is referenced by App alone. A new area gets its rank here when it is added.
    /// </summary>
    public static class AssemblyRules
    {
        public static readonly IReadOnlyDictionary<string, int> Ranks = new Dictionary<string, int>
        {
            { "Shared", 0 },
            { "Game", 1 },
            { "Services", 2 },
            { "Platform", 2 },
            { "Meta", 3 },
            { "UI", 3 },
            { "App", 4 },
        };

        private static readonly string[] s_containers = { "Reflex", "VContainer" };

        public static List<string> Check()
        {
            IEnumerable<KeyValuePair<string, string[]>> assemblies = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies)
                .Select(assembly => new KeyValuePair<string, string[]>(assembly.name, assembly.assemblyReferences.Select(reference => reference.name).ToArray()));
            return Check(assemblies);
        }

        // Violations among assemblies given as name and referenced names.
        public static List<string> Check(IEnumerable<KeyValuePair<string, string[]>> assemblies)
        {
            var found = new List<string>();
            foreach (KeyValuePair<string, string[]> assembly in assemblies)
            {
                string area = Area(assembly.Key);
                if (area == null)
                {
                    continue;
                }

                if (!Ranks.TryGetValue(area, out int rank))
                {
                    found.Add($"{assembly.Key}: the area {area} has no rank; add it to AssemblyRules.Ranks");
                    continue;
                }

                if (area != "Shared" && !assembly.Value.Contains(ProjectTypes.AssemblyPrefix + "Shared"))
                {
                    found.Add($"{assembly.Key}: doesn't reference Shared (logging, the clock, the analyzers)");
                }

                foreach (string reference in assembly.Value)
                {
                    string target = Area(reference);
                    if (target != null && Ranks.TryGetValue(target, out int targetRank) && targetRank >= rank)
                    {
                        found.Add($"{assembly.Key} -> {reference}: {area} (rank {rank}) may reference only lower ranks; move the shared part down or invert it with an interface");
                    }

                    if (area != "App" && s_containers.Contains(reference))
                    {
                        found.Add($"{assembly.Key} -> {reference}: only App names the DI container; take dependencies through the constructor");
                    }
                }
            }

            return found;
        }

        // The area of an own runtime assembly, or null for tests, the Editor assembly and third-party code.
        private static string Area(string assembly)
        {
            if (!assembly.StartsWith(ProjectTypes.AssemblyPrefix, StringComparison.Ordinal) || assembly.Contains(".Tests.", StringComparison.Ordinal))
            {
                return null;
            }

            string area = assembly.Substring(ProjectTypes.AssemblyPrefix.Length);
            return area.Contains('.', StringComparison.Ordinal) || area == "Editor" ? null : area;
        }
    }
}
