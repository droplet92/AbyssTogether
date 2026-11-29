using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public static class UnassignedReferenceFinder
    {
        public static List<string> Find(MonoBehaviour component, System.Type optionalAttribute)
            => GetFields(component)
                .Where(field => !IsOptional(component.GetType(), field, optionalAttribute))
                .SelectMany(FindEmptyReferences)
                .ToList();

        private const BindingFlags DeclaredInstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private static List<SerializedProperty> GetFields(Object target)
        {
            var fields = new List<SerializedProperty>();
            var property = new SerializedObject(target).GetIterator();
            var isAtRoot = true;

            while (property.NextVisible(enterChildren: isAtRoot))
            {
                fields.Add(property.Copy());  // The iterator is a cursor that moves in place, so each field is copied.
                isAtRoot = false;
            }

            return fields;
        }

        private static bool IsOptional(System.Type componentType, SerializedProperty field, System.Type optionalAttribute)
        {
            var fieldInfo = FindField(componentType, field.name);
            return fieldInfo != null && fieldInfo.IsDefined(optionalAttribute);
        }

        private static FieldInfo FindField(System.Type type, string name)
        {
            // A private field of a base class is visible only through that base type.
            for (var current = type; current != null; current = current.BaseType)
            {
                var field = current.GetField(name, DeclaredInstanceFields);
                if (field != null) return field;
            }

            return null;
        }

        private static List<string> FindEmptyReferences(SerializedProperty field)
        {
            var paths = new List<string>();
            if (IsEmptyReference(field))
                paths.Add(FormatPath(field));

            // Enumerating a property visits its elements and nested fields.
            foreach (SerializedProperty child in field.Copy())
            {
                if (IsEmptyReference(child))
                    paths.Add(FormatPath(child));
            }

            return paths;
        }

        private static bool IsEmptyReference(SerializedProperty property)
            => property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null;

        // "buttons.Array.data[1]" becomes "buttons[1]".
        private static string FormatPath(SerializedProperty property) => property.propertyPath.Replace(".Array.data[", "[");
    }
}
