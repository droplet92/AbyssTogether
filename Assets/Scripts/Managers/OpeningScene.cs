using UnityEngine;

public class OpeningScene : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private OpeningCanvas openingCanvas;
    [SerializeField] private CanvasRenderer settingsPanel;
    [SerializeField] private VideoPlayerManager videoPlayerManager;

    void Awake()
    {
        openingCanvas.Initialize();
        openingCanvas.StartRequested += StartGame;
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
    private void PlayGame()
    {
        canvas.gameObject.SetActive(true);
        AudioService.Instance.PlayFromStart(MusicKey.Opening);
    }
}
