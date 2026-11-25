using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class BootstrapRedirector
{
    private const string BootstrapPath = "Assets/_Core/Bootstrap/Scenes/BootstrapScene.unity";

    static BootstrapRedirector()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode)
        {
            var scene = SceneManager.GetActiveScene();
            // The test runner plays its own temporary scenes, which must not be redirected.
            bool redirect = scene.path.StartsWith("Assets/") && scene.path != BootstrapPath
                            && !scene.name.StartsWith("InitTestScene");

            // The scene is reopened from disk after the bootstrap, so unsaved edits would not show.
            if (redirect && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorApplication.isPlaying = false;
                return;
            }

            EditorSceneManager.playModeStartScene = redirect ? AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapPath) : null;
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
