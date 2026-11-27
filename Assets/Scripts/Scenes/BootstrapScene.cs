using System.Collections;
using System.Globalization;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.View;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.Scenes
{
    public class BootstrapScene : MonoBehaviour
    {
        public const string EditorReturnSceneKey = "AbyssTogether.EditorReturnScene";

        [SerializeField] private Image logo;
        [SerializeField] private ContentService contentService;
        [SerializeField] private AudioService audioService;
        [SerializeField] private SceneService sceneService;
        [SerializeField] private SettingsService settingsService;

        void Awake() => StartGame();
        // An audio mixer can ignore values set during Awake, so saved settings are applied here.
        void Start() => Settings.Instance.ApplyAll();

        private void StartGame()
        {
            UseInvariantNumberFormat();
            RegisterServices();
            OpenSave();
            StartCoroutine(OpenFirstScene());
        }

        private static void UseInvariantNumberFormat()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        }

        private void RegisterServices()
        {
            contentService.Register();
            audioService.Register();
            InterfaceSound.Requested += audioService.Play;
            sceneService.Register();
            settingsService.Register();
        }

        private static void OpenSave()
        {
            SaveService.Open();
            Party.Open(SaveService.Instance, ContentService.Instance);
            RunProgress.Open(SaveService.Instance);
            Settings.Open(SaveService.Instance, SettingsService.Instance);
        }

        private IEnumerator OpenFirstScene()
        {
            RunProgress.Instance.StartNew();
            Party.Instance.StartNew();
            audioService.StartLoops();
            yield return ShowLogo();
#if UNITY_EDITOR
            var returnScene = UnityEditor.SessionState.GetString(EditorReturnSceneKey, "");
            if (returnScene != "")
            {
                UnityEditor.SessionState.EraseString(EditorReturnSceneKey);
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(returnScene, new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
                yield break;
            }
#endif
            sceneService.TryLoadAfter(SceneKey.Opening, 0f);
        }
        private IEnumerator ShowLogo()
        {
            logo.DOFade(0f, 2f).SetEase(Ease.InOutQuart);
            yield return new WaitForSeconds(2f);
        }
    }
}
