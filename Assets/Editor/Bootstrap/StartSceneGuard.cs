using System;
using System.Linq;
using UnityEditor;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    [InitializeOnLoad]
    public static class StartSceneGuard
    {
        static StartSceneGuard() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;

            try
            {
                EnsureStartScene();
            }
            catch (Exception exception)
            {
                EditorApplication.isPlaying = false;
                EditorUtility.DisplayDialog("Start Scene Guard", exception.Message, "OK");
            }
        }

        private static void EnsureStartScene()
        {
            var startScenePath = GetStartScenePath();
            if (SceneManager.GetActiveScene().path != startScenePath)
                throw new InvalidOperationException($"Play mode must start from the first scene in Build Settings: {startScenePath}");
        }

        // A built player opens the first enabled scene in Build Settings.
        private static string GetStartScenePath()
            => EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled)?.path;
    }
}
