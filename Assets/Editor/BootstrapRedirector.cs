using AbyssTogether.Scenes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Editor
{
    [InitializeOnLoad]
    public static class BootstrapRedirector
    {
        private const string BootstrapPath = "Assets/Scenes/0_BootstrapScene.unity";

        static BootstrapRedirector() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
            {
                var scene = SceneManager.GetActiveScene();
                // The test runner plays its own temporary scenes, which must not be redirected.
                var redirect = scene.path.StartsWith("Assets/") && scene.path != BootstrapPath
                                && !scene.name.StartsWith("InitTestScene");

                // The scene is reopened from disk after the bootstrap, so unsaved edits would not show.
                if (redirect && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorApplication.isPlaying = false;
                    return;
                }

                var bootstrap = redirect ? AssetRepository.Load<SceneAsset>(BootstrapPath) : null;
                if (redirect && bootstrap == null)
                {
                    EditorUtility.DisplayDialog("Bootstrap Redirector", $"No bootstrap scene at {BootstrapPath}.", "OK");
                    EditorApplication.isPlaying = false;
                    return;
                }

                EditorSceneManager.playModeStartScene = bootstrap;
                if (redirect) SessionState.SetString(BootstrapScene.EditorReturnSceneKey, scene.path);
                else SessionState.EraseString(BootstrapScene.EditorReturnSceneKey);
            }
            else if (change == PlayModeStateChange.EnteredEditMode)
            {
                EditorSceneManager.playModeStartScene = null;
                SessionState.EraseString(BootstrapScene.EditorReturnSceneKey);
            }
        }
    }
}
