using UnityEngine;

namespace RadialPrototype.Shared.Inspector
{
    /// <summary>
    /// Marks a [SerializeReference] field, or every element of such a list, so the Inspector offers a menu of the
    /// field type's concrete subclasses to put in it.
    /// </summary>
    public sealed class SubclassPickerAttribute : PropertyAttribute
    {
    }
}
