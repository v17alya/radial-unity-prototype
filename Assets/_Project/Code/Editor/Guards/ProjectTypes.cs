using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace RadialPrototype.Editor.Guards
{
    /// <summary>
    /// The project's own runtime types: assemblies named after the root namespace, tests excepted.
    /// </summary>
    public static class ProjectTypes
    {
        public const string AssemblyPrefix = "RadialPrototype.";

        public static bool IsProjectRuntime(Type type)
        {
            string assembly = type.Assembly.GetName().Name;
            return assembly.StartsWith(AssemblyPrefix, StringComparison.Ordinal)
                && !assembly.Contains(".Tests.", StringComparison.Ordinal)
                && assembly != AssemblyPrefix + "Editor";
        }

        public static IEnumerable<Type> Derived<TBase>()
        {
            return TypeCache.GetTypesDerivedFrom<TBase>().Where(IsProjectRuntime);
        }

        public static IEnumerable<Type> With<TAttribute>()
            where TAttribute : Attribute
        {
            return TypeCache.GetTypesWithAttribute<TAttribute>().Where(IsProjectRuntime);
        }
    }
}
