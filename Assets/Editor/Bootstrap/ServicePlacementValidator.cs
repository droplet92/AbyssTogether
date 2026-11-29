using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    public class ServicePlacementValidator : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            try
            {
                Validate(scene);
            }
            catch (Exception exception)
            {
                throw new BuildFailedException(exception);
            }
        }

        private static void Validate(Scene scene)
        {
            // Play mode would fail: the services have already moved to DontDestroyOnLoad.
            if (!BuildPipeline.isBuildingPlayer) return;

            var misplaced = FindMisplaced(scene, LoadServiceTypes());
            if (misplaced.Any())
                throw new InvalidOperationException(Describe(scene, misplaced));
        }

        private static IReadOnlyList<Type> LoadServiceTypes()
        {
            var candidates = AssetDatabase.FindAssets($"t:{nameof(ServicePlacementSettings)}")
                .Select(guid => AssetDatabase.LoadAssetAtPath<ServicePlacementSettings>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();

            if (candidates.Count != 1)
                throw new InvalidOperationException($"The project needs exactly one {nameof(ServicePlacementSettings)} asset, but has {candidates.Count}.");

            var serviceTypes = candidates[0].ServiceTypes;
            if (serviceTypes.Contains(null))
                throw new InvalidOperationException($"{nameof(ServicePlacementSettings)} has an empty or invalid service entry.");

            return serviceTypes;
        }

        private static IReadOnlyList<(Type service, int count, int expected)> FindMisplaced(Scene scene, IEnumerable<Type> serviceTypes)
        {
            var expected = scene.path == GetStartScenePath() ? 1 : 0;
            var components = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component != null)
                .ToList();

            return serviceTypes
                .Select(service => (service, count: components.Count(component => component.GetType() == service), expected))
                .Where(mismatch => mismatch.count != mismatch.expected)
                .ToList();
        }

        // A built player opens the first enabled scene in Build Settings, so that scene holds the services.
        private static string GetStartScenePath()
            => EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled)?.path;

        private static string Describe(Scene scene, IEnumerable<(Type service, int count, int expected)> misplaced)
        {
            const string header = "Services in the wrong place:";
            var lines = misplaced.Select(mismatch => $"{scene.path}: {mismatch.count} {mismatch.service.Name}, expected {mismatch.expected}");
            return header + "\n" + string.Join("\n", lines);
        }
    }
}
