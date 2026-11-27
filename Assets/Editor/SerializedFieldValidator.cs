using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AbyssTogether.View;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    public class SerializedFieldValidator : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report) => Validate(scene);

        private const BindingFlags DeclaredInstanceFields =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private static void Validate(Scene scene)
        {
            var unassigned = FindUnassigned(scene);
            if (!unassigned.Any()) return;

            if (BuildPipeline.isBuildingPlayer) throw new BuildFailedException(Describe(unassigned));
            Debug.LogError(Describe(unassigned));
        }

        private static IReadOnlyList<(MonoBehaviour component, string fieldName)> FindUnassigned(Scene scene)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component != null && IsProjectScript(component.GetType()))
                .SelectMany(component => UnassignedFields(component).Select(fieldName => (component, fieldName)))
                .ToList();
        }

        private static string Describe(IEnumerable<(MonoBehaviour component, string fieldName)> unassigned)
        {
            const string header = "Unassigned serialized fields:";
            return header + "\n" + string.Join("\n", unassigned.Select(u =>
                $"{u.component.gameObject.scene.path}: {GetPath(u.component.transform)} ({u.component.GetType().Name}.{u.fieldName})"));
        }

        private static bool IsProjectScript(System.Type type)
        {
            var name = type.Assembly.GetName().Name;
            return name == "Assembly-CSharp" || name.StartsWith("AbyssTogether.");
        }

        // Field names, or "name[i]" for list elements, that are left empty.
        private static IEnumerable<string> UnassignedFields(MonoBehaviour component)
        {
            return RequiredFields(component.GetType())
                .SelectMany(field => UnassignedSlots(field, field.GetValue(component)));
        }

        private static IEnumerable<FieldInfo> RequiredFields(System.Type type)
        {
            return TypeHierarchy(type)
                .SelectMany(t => t.GetFields(DeclaredInstanceFields))
                .Where(field => IsSerialized(field) && !field.IsDefined(typeof(OptionalAttribute)));
        }

        private static IEnumerable<System.Type> TypeHierarchy(System.Type type)
        {
            for (var t = type; t != typeof(MonoBehaviour); t = t.BaseType)
                yield return t;
        }

        private static IEnumerable<string> UnassignedSlots(FieldInfo field, object value)
        {
            if (typeof(Object).IsAssignableFrom(field.FieldType))
            {
                if ((Object)value == null)
                    yield return field.Name;
                yield break;
            }
            if (value is not IList list || !IsObjectList(field.FieldType))
                yield break;

            for (var i = 0; i < list.Count; i++)
            {
                if ((Object)list[i] == null)
                    yield return $"{field.Name}[{i}]";
            }
        }

        private static bool IsSerialized(FieldInfo field)
        {
            if (field.IsDefined(typeof(System.NonSerializedAttribute))) return false;
            return field.IsPublic || field.IsDefined(typeof(SerializeField));
        }

        private static bool IsObjectList(System.Type type)
        {
            var element = type.IsArray ? type.GetElementType() : type.IsGenericType ? type.GetGenericArguments()[0] : null;
            return element != null && typeof(Object).IsAssignableFrom(element);
        }

        private static string GetPath(Transform transform)
            => transform.parent == null ? transform.name : $"{GetPath(transform.parent)}/{transform.name}";
    }
}
