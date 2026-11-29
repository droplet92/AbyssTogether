using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.View;
using UnityEngine;
using UnityEngine.Serialization;

namespace AbyssTogether.Scenes
{
    public class OpeningScene : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField, FormerlySerializedAs("openingCanvas")] private TitleMenuScreen titleMenu;
        [SerializeField] private CanvasRenderer settingsPanel;
        [SerializeField, FormerlySerializedAs("videoPlayerManager")] private IntroVideoScreen introVideo;

        void Awake() => ConnectScreens();
        void Start() => PlayIntro();

        private SettingsScreen settings;

        private void ConnectScreens()
        {
            settings = settingsPanel.GetComponent<SettingsScreen>();
            ScreenLinks.ConnectSettings(settings);
            titleMenu.Initialize();
            titleMenu.StartRequested += StartGame;
            titleMenu.SettingsRequested += ToggleSettings;
            titleMenu.BackRequested += CancelSettings;
            titleMenu.QuitRequested += Quit;
            introVideo.Initialize();
            introVideo.Finished += ShowTitle;
        }

        private void PlayIntro()
        {
            settingsPanel.gameObject.SetActive(false);
            introVideo.Play();
        }

        private void StartGame()
        {
            RunProgress.Instance.StartNew();
            Party.Instance.StartNew();
            AudioService.Instance.CrossFade(MusicKey.Opening, MusicKey.NonBattle);
            if (SceneService.Instance.TryLoadAfter(SceneKey.CharacterSelect, AudioService.FadeSeconds))
                AudioService.Instance.CrossFade(MusicKey.Battle, MusicKey.NonBattle);
        }

        private void ToggleSettings() => settingsPanel.gameObject.SetActive(!settingsPanel.gameObject.activeSelf);

        private void CancelSettings()
        {
            if (settingsPanel.gameObject.activeSelf)
                settings.Cancel();
        }

        private static void Quit()
        {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #elif UNITY_WEBGL
    #else
            Application.Quit();
    #endif
        }

        private void ShowTitle()
        {
            canvas.gameObject.SetActive(true);
            AudioService.Instance.PlayFromStart(MusicKey.Opening);
        }
    }
}
