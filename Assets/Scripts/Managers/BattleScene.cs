using System.Collections.Generic;
using UnityEngine;

public class BattleScene : MonoBehaviour
{
    [SerializeField] private List<Character> characters;
    [SerializeField] private MonsterManager monsterManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private FieldManager fieldManager;
    [SerializeField] private StatusBar statusBar;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private DeckPanel deckPanel;
    [SerializeField] private ResultPanel resultPanel;
    [SerializeField] private RewardPanel rewardPanel;
    [SerializeField] private TurnManager turnManager;

    void Awake()
    {
        foreach (var character in characters)
            character.Initialize();

        monsterManager.Initialize();
        deckManager.Initialize();
        deckPanel.Initialize(deckManager);
        statusBar.Initialize(settingsPanel, deckPanel);
        resultPanel.Initialize();
        resultPanel.NextLevelChosen += () => LeaveBattle(SceneKey.Level, MusicKey.NonBattle);
        resultPanel.DefeatConfirmed += () => LeaveBattle(SceneKey.Opening, MusicKey.Opening);
        rewardPanel.Initialize();
        turnManager.FinalLevelCleared += () => LeaveBattle(SceneKey.Ending, MusicKey.NonBattle);
        turnManager.Initialize();
    }
    void Start()
    {
        fieldManager.Initialize();
        statusBar.InitializeSlots(characters);
    }

    private void LeaveBattle(SceneKey next, MusicKey music)
    {
        if (SceneService.Instance.LoadAfter(next, AudioService.FadeSeconds))
            AudioService.Instance.CrossFade(MusicKey.Battle, music);
    }
}
