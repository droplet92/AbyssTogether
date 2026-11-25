using System.Collections.Generic;
using UnityEngine;

public class LevelScene : MonoBehaviour
{
    [SerializeField] private LevelScreen levelScreen;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;

    private IReadOnlyList<CardData> cards;

    void Awake()
    {
        levelScreen.Show(Progress.Instance.Level);
        levelScreen.NodeHovered += () => AudioService.Instance.Play(SoundKey.Focus);
        levelScreen.NodeClicked += EnterCurrentLevel;
        cards = Party.Instance.DeckCards();
        deckPanel.Initialize(cards);
        ScreenLinks.ConnectSettings(settingsPanel);
        ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
    }
    void Start()
    {
        ScreenLinks.ShowStatusBar(statusBar, null);
    }

    private void EnterCurrentLevel()
    {
        AudioService.Instance.Play(SoundKey.Click);

        if (ContentService.Instance.FindLevel(Progress.Instance.Level).IsCamp)
        {
            SceneService.Instance.Load(SceneKey.Camp);
        }
        else
        {
            if (SceneService.Instance.LoadAfter(SceneKey.Battle, AudioService.FadeSeconds))
                AudioService.Instance.CrossFade(MusicKey.NonBattle, MusicKey.Battle);
        }
    }
}
