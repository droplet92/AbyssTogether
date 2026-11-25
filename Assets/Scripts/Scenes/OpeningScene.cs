using UnityEngine;

public class OpeningScene : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private TitleMenuScreen openingCanvas;
    [SerializeField] private CanvasRenderer settingsPanel;
    [SerializeField] private IntroVideoScreen videoPlayerManager;

    void Awake()
    {
        var settings = settingsPanel.GetComponent<SettingsScreen>();
        ScreenLinks.ConnectSettings(settings);
        openingCanvas.Initialize();
        openingCanvas.StartRequested += StartGame;
        openingCanvas.SettingsRequested += () => settingsPanel.gameObject.SetActive(!settingsPanel.gameObject.activeSelf);
        openingCanvas.BackRequested += () =>
        {
            if (settingsPanel.gameObject.activeSelf)
                settings.Cancel();
        };
        openingCanvas.QuitRequested += Quit;
        videoPlayerManager.Initialize();
        videoPlayerManager.OnAllVideoEnd += PlayGame;
    }
    void Start()
    {
        settingsPanel.gameObject.SetActive(false);
        videoPlayerManager.Begin();
    }

    private void StartGame()
    {
        Progress.Instance.StartNew();
        Party.Instance.StartNew();
        AudioService.Instance.CrossFade(MusicKey.Opening, MusicKey.NonBattle);
        if (SceneService.Instance.LoadAfter(SceneKey.CharacterSelect, AudioService.FadeSeconds))
            AudioService.Instance.CrossFade(MusicKey.Battle, MusicKey.NonBattle);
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
    private void PlayGame()
    {
        canvas.gameObject.SetActive(true);
        AudioService.Instance.PlayFromStart(MusicKey.Opening);
    }
}
