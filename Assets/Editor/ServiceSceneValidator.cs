using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ServiceSceneValidator : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    private const string BootstrapPath = "Assets/_Core/Bootstrap/Scenes/BootstrapScene.unity";

    private static readonly Type[] Services =
    {
        typeof(ContentService), typeof(ColorService), typeof(AudioService), typeof(SceneService), typeof(SettingsService),
    };

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        // In play mode the services have already left the bootstrap scene for DontDestroyOnLoad.
        if (report == null) return;

        var issues = Validate(scene).ToList();
        if (issues.Count == 0) return;
        throw new BuildFailedException($"Services in the wrong place:\n{string.Join("\n", issues)}");
    }

    private static IEnumerable<string> Validate(Scene scene)
    {
        bool isBootstrap = scene.path == BootstrapPath;
        var components = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true)).ToList();

        foreach (var service in Services)
        {
            int count = components.Count(c => c != null && c.GetType() == service);
            int expected = isBootstrap ? 1 : 0;
            if (count != expected)
                yield return $"{scene.path}: {count} {service.Name}, expected {expected}";
        }
    }
}
