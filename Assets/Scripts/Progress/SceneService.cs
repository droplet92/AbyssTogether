using System.Collections;
using System.Collections.Generic;
using AbyssTogether.Keys;
using AbyssTogether.Services;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbyssTogether.Progress
{
    public class SceneService : Service<SceneService>
    {
        public void Load(SceneKey scene) => SceneManager.LoadScene(FileNames[scene]);

        public bool TryLoadAfter(SceneKey scene, float seconds)
        {
            if (isLoading) return false;
            StartCoroutine(LoadAfterRoutine(scene, seconds));
            return true;
        }

        private static readonly Dictionary<SceneKey, string> FileNames = new Dictionary<SceneKey, string>()
        {
            { SceneKey.Opening,            "1_OpeningScene" },
            { SceneKey.CharacterSelect,    "2_CharacterSelectScene" },
            { SceneKey.Level,              "3_LevelScene" },
            { SceneKey.Battle,             "4_BattleScene" },
            { SceneKey.Camp,               "5_CampScene" },
            { SceneKey.Ending,             "6_EndingScene" },
        };

        private bool isLoading = false;

        private IEnumerator LoadAfterRoutine(SceneKey scene, float seconds)
        {
            isLoading = true;
            try
            {
                var asyncLoad = SceneManager.LoadSceneAsync(FileNames[scene]);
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
}
