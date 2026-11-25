using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelScene : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private LevelView levelView;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;

    private IReadOnlyList<CardData> cards;

    void Awake()
    {
        int level = Progress.Instance.Level;
        levelText.text = level.ToString();

        levelView.Show(level);
        levelView.NodeHovered += () => AudioService.Instance.Play(SoundKey.Focus);
        levelView.NodeClicked += EnterCurrentLevel;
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
