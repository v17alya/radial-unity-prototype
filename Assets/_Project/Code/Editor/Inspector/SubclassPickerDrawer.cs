using System;
using RadialPrototype.Shared.Inspector;
using UnityEditor;
using UnityEngine;

namespace RadialPrototype.Editor.Inspector
{
    /// <summary>
    /// Draws a [SerializeReference] value with a button that lists the concrete subclasses of the field's type;
    /// picking one replaces the value with a new instance of it.
    /// </summary>
    [CustomPropertyDrawer(typeof(SubclassPickerAttribute))]
    public sealed class SubclassPickerDrawer : PropertyDrawer
    {
        private const string None = "(none)";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.ManagedReference)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            var button = new Rect(position.x + EditorGUIUtility.labelWidth, position.y, position.width - EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
            object value = property.managedReferenceValue;
            string current = value == null ? None : ObjectNames.NicifyVariableName(value.GetType().Name);
            if (EditorGUI.DropdownButton(button, new GUIContent(current), FocusType.Keyboard))
            {
                ShowMenu(property);
            }

            EditorGUI.PropertyField(position, property, label, true);
        }

        private static void ShowMenu(SerializedProperty property)
        {
            Type baseType = FieldType(property.managedReferenceFieldTypename);
            if (baseType == null)
            {
                return;
            }

            SerializedObject owner = property.serializedObject;
            string path = property.propertyPath;
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent(None), false, () => Assign(owner, path, null));
            foreach (Type type in TypeCache.GetTypesDerivedFrom(baseType))
            {
                if (type.IsAbstract || type.IsGenericType || type.GetConstructor(Type.EmptyTypes) == null)
                {
                    continue;
                }

                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), false, () => Assign(owner, path, Activator.CreateInstance(type)));
            }

            menu.ShowAsContext();
        }

        private static void Assign(SerializedObject owner, string path, object value)
        {
            owner.Update();
            owner.FindProperty(path).managedReferenceValue = value;
            owner.ApplyModifiedProperties();
        }

        // Unity names the field's type as "<assembly> <full type name>".
        private static Type FieldType(string typename)
        {
            int split = typename.IndexOf(' ', StringComparison.Ordinal);
            return split < 0 ? null : Type.GetType($"{typename.Substring(split + 1)}, {typename.Substring(0, split)}");
        }
    }
}
