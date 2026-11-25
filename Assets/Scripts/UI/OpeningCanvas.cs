using System;
using UnityEngine;
using UnityEngine.UI;

public class OpeningCanvas : MonoBehaviour
{
    [SerializeField] private CanvasRenderer settingsPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    public event Action StartRequested;

    public void Initialize()
    {
        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(ToggleSettingsPanel);
        exitButton.onClick.AddListener(ExitGame);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && settingsPanel.gameObject.activeSelf)
            settingsPanel.GetComponent<SettingsPanel>().Cancel();
    }

    private void StartGame()
    {
        StartRequested?.Invoke();
    }
    private void ToggleSettingsPanel()
    {
        settingsPanel.gameObject.SetActive(!settingsPanel.gameObject.activeSelf);
    }
    private void ExitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #elif UNITY_WEBGL
    #else
        Application.Quit();
    #endif
    }
}
