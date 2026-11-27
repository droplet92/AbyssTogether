using AbyssTogether.Scenes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    [InitializeOnLoad]
    public static class BootstrapRedirector
    {
        public const string BootstrapPath = "Assets/Scenes/0_BootstrapScene.unity";

        static BootstrapRedirector() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
                RedirectToBootstrap();
            else if (change == PlayModeStateChange.EnteredEditMode)
                ClearRedirect();
        }

        private static void RedirectToBootstrap()
        {
            var scene = SceneManager.GetActiveScene();
            if (!ShouldRedirect(scene))
            {
                ClearRedirect();
                return;
            }

            // The scene is reopened from disk after the bootstrap, so unsaved edits would not show.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorApplication.isPlaying = false;
                return;
            }

            var bootstrap = AssetRepository.Load<SceneAsset>(BootstrapPath);
            if (bootstrap == null)
            {
                EditorUtility.DisplayDialog("Bootstrap Redirector", $"No bootstrap scene at {BootstrapPath}.", "OK");
                EditorApplication.isPlaying = false;
                return;
            }

            EditorSceneManager.playModeStartScene = bootstrap;
            SessionState.SetString(BootstrapScene.EditorReturnSceneKey, scene.path);
        }

        // The test runner plays its own temporary scenes, which must not be redirected.
        private static bool ShouldRedirect(Scene scene)
            => scene.path.StartsWith("Assets/") && scene.path != BootstrapPath && !scene.name.StartsWith("InitTestScene");

        private static void ClearRedirect()
        {
            EditorSceneManager.playModeStartScene = null;
            SessionState.EraseString(BootstrapScene.EditorReturnSceneKey);
        }
    }
}
