using System.Collections.Generic;
using UnityEngine;

public class BattleScene : MonoBehaviour
{
    [SerializeField] private List<Character> characters;
    [SerializeField] private MonsterManager monsterManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private FieldManager fieldManager;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;
    [SerializeField] private ResultPanelView resultPanel;
    [SerializeField] private RewardPanelView rewardPanel;
    [SerializeField] private TurnManager turnManager;

    void Awake()
    {
        foreach (var character in characters)
            character.Initialize();

        monsterManager.Initialize();
        deckManager.Initialize();
        deckPanel.Initialize(deckManager.CardList);
        ScreenLinks.ConnectSettings(settingsPanel);
        ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
        resultPanel.Initialize();
        resultPanel.NextLevelChosen += level =>
        {
            Progress.Instance.Level = level + 1;
            LeaveBattle(SceneKey.Level, MusicKey.NonBattle);
        };
        resultPanel.DefeatConfirmed += () => LeaveBattle(SceneKey.Opening, MusicKey.Opening);
        resultPanel.PotionRewardChosen += () => OpenReward(ScreenLinks.GivePotion);
        resultPanel.ItemRewardChosen += () => OpenReward(ScreenLinks.GiveItem);
        rewardPanel.AddConfirmListener(() => rewardPanel.gameObject.SetActive(false));
        turnManager.FinalLevelCleared += () => LeaveBattle(SceneKey.Ending, MusicKey.NonBattle);
        turnManager.Initialize();
    }
    void Start()
    {
        fieldManager.Initialize();
        ScreenLinks.ShowStatusBar(statusBar, characters);
    }

    private void OpenReward(System.Action<RewardPanelView, StatusBarView> give)
    {
        rewardPanel.gameObject.SetActive(true);
        give(rewardPanel, statusBar);
    }
    private void LeaveBattle(SceneKey next, MusicKey music)
    {
        if (SceneService.Instance.LoadAfter(next, AudioService.FadeSeconds))
            AudioService.Instance.CrossFade(MusicKey.Battle, music);
    }
}
