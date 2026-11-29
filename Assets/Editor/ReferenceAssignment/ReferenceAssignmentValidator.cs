using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    public class ReferenceAssignmentValidator : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            try
            {
                Validate(scene);
            }
            catch (System.Exception exception)
            {
                if (BuildPipeline.isBuildingPlayer)
                    throw new BuildFailedException(exception);

                Debug.LogException(exception);
            }
        }

        private static void Validate(Scene scene)
        {
            var unassigned = FindUnassigned(scene, LoadSettings());
            if (unassigned.Any())
                throw new System.InvalidOperationException(Describe(unassigned));
        }

        private static ReferenceAssignmentSettings LoadSettings()
        {
            var candidates = AssetDatabase.FindAssets($"t:{nameof(ReferenceAssignmentSettings)}")
                .Select(guid => AssetDatabase.LoadAssetAtPath<ReferenceAssignmentSettings>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();

            if (candidates.Count != 1)
                throw new System.InvalidOperationException($"The project needs exactly one {nameof(ReferenceAssignmentSettings)} asset, but has {candidates.Count}.");

            var settings = candidates[0];

            if (settings.OptionalAttribute == null)
                throw new System.InvalidOperationException($"{nameof(ReferenceAssignmentSettings)} has no optional attribute script.");

            return settings;
        }

        private static IReadOnlyList<(MonoBehaviour component, string fieldName)> FindUnassigned(Scene scene, ReferenceAssignmentSettings settings)
            => scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component != null && IsChecked(component.GetType(), settings))
                .SelectMany(component => UnassignedReferenceFinder.Find(component, settings.OptionalAttribute).Select(fieldName => (component, fieldName)))
                .ToList();

        private static bool IsChecked(System.Type type, ReferenceAssignmentSettings settings)
            => settings.CheckedAssemblies.Contains(type.Assembly.GetName().Name);

        private static string Describe(IEnumerable<(MonoBehaviour component, string fieldName)> unassigned)
        {
            const string header = "Unassigned serialized fields:";
            var lines = unassigned.Select(slot => $"{slot.component.gameObject.scene.path}: {GetPath(slot.component.transform)} ({slot.component.GetType().Name}.{slot.fieldName})");
            return header + "\n" + string.Join("\n", lines);
        }

        private static string GetPath(Transform transform)
            => transform.parent == null
                ? transform.name
                : $"{GetPath(transform.parent)}/{transform.name}";
    }
}
