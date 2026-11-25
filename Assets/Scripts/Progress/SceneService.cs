using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneService : MonoBehaviour
{
    public static SceneService Instance { get; private set; }

    private static readonly Dictionary<SceneKey, string> fileNames = new Dictionary<SceneKey, string>()
    {
        { SceneKey.Opening,            "1_OpeningScene" },
        { SceneKey.CharacterSelect,    "2_CharacterSelectScene" },
        { SceneKey.Level,              "3_LevelScene" },
        { SceneKey.Battle,             "4_BattleScene" },
        { SceneKey.Camp,               "5_CampScene" },
        { SceneKey.Ending,             "6_EndingScene" },
    };

    private bool isLoading = false;

    public void Register()
    {
        if (Instance != null) throw new System.InvalidOperationException("SceneService is already registered.");
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Load(SceneKey scene)
    {
        SceneManager.LoadScene(fileNames[scene]);
    }

    public bool LoadAfter(SceneKey scene, float seconds)
    {
        if (isLoading) return false;
        StartCoroutine(LoadAfterRoutine(scene, seconds));
        return true;
    }

    private IEnumerator LoadAfterRoutine(SceneKey scene, float seconds)
    {
        isLoading = true;
        try
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(fileNames[scene]);
            asyncLoad.allowSceneActivation = false;
            yield return new WaitForSeconds(seconds);

            asyncLoad.allowSceneActivation = true;
            yield return asyncLoad;
        }
        finally
        {
            isLoading = false;
        }
    }
}
