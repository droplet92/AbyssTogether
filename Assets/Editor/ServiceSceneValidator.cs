using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Progress;
using AbyssTogether.View;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using SettingsService = AbyssTogether.Progress.SettingsService;

namespace AbyssTogether.Editor
{
    public class ServiceSceneValidator : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report) => Validate(scene);

        private const string BootstrapPath = "Assets/Scenes/0_BootstrapScene.unity";

        private static readonly Type[] Services =
        {
            typeof(ContentService), typeof(ColorService), typeof(AudioService), typeof(SceneService), typeof(SettingsService),
        };

        private static void Validate(Scene scene)
        {
            // Play mode would fail: the services have already moved to DontDestroyOnLoad.
            if (!BuildPipeline.isBuildingPlayer) return;

            var misplaced = FindMisplaced(scene);
            if (misplaced.Any()) throw new BuildFailedException(Describe(scene, misplaced));
        }

        private static IReadOnlyList<(Type service, int count, int expected)> FindMisplaced(Scene scene)
        {
            var expected = scene.path == BootstrapPath ? 1 : 0;
            var components = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).ToList();
            return Services
                .Select(service => (service, count: components.Count(c => c != null && c.GetType() == service), expected))
                .Where(result => result.count != result.expected)
                .ToList();
        }

        private static string Describe(Scene scene, IEnumerable<(Type service, int count, int expected)> misplaced)
        {
            const string header = "Services in the wrong place:";
            return header + "\n" + string.Join("\n", misplaced.Select(m => $"{scene.path}: {m.count} {m.service.Name}, expected {m.expected}"));
        }
    }
}
