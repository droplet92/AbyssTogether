using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CampScene : MonoBehaviour
{
    [SerializeField] private CampScreen campScreen;
    [SerializeField] private RewardPanelView rewardPanel;
    [SerializeField] private TeamTalkPanelView teamTalkPanel;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;

    private int level = 0;
    private IReadOnlyList<CardData> cards;
    private CampSession session;
    private static readonly MemberKey[] Members = (MemberKey[])Enum.GetValues(typeof(MemberKey));

    void Awake()
    {
        level = Progress.Instance.Level;
        campScreen.Initialize(level);
        campScreen.RestRequested += () =>
        {
            Rest();
            ExitCamp();
        };
        campScreen.SearchRequested += OpenRewardPanel;
        campScreen.TeamTalkRequested += OpenTeamTalkPanel;
        rewardPanel.AddConfirmListener(() => ExitCamp());

        session = new CampSession(Members.Select(m => Party.Instance.GetHealth(m)).ToList(),
                                  Members.Select(m => Party.Instance.MaxHealth(m)).ToList(),
                                  Party.Instance.LoadDeck());
        cards = Party.Instance.DeckCards();
        deckPanel.Initialize(cards);
        teamTalkPanel.Swapped += SwapCards;
        ScreenLinks.ConnectSettings(settingsPanel);
        ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
    }
    void Start()
    {
        ScreenLinks.ShowStatusBar(statusBar, null);
    }

    private void ExitCamp()
    {
        Progress.Instance.Level = level + 1;
        campScreen.FadeOut(() => SceneService.Instance.Load(SceneKey.Level));
    }

    private void Rest()
    {
        session.Rest();
        foreach (var member in Members)
            Party.Instance.SetHealth(member, session.Health[(int)member]);
    }
    private void OpenRewardPanel()
    {
        rewardPanel.gameObject.SetActive(true);
        ScreenLinks.GiveItem(rewardPanel, statusBar);
    }
    private void SwapCards(int removeIndex, int copyIndex)
    {
        session.SwapCards(removeIndex, copyIndex);
        Party.Instance.SaveDeck(session.Deck.ToList());
        ExitCamp();
    }
    private void OpenTeamTalkPanel()
    {
        teamTalkPanel.Show(cards);
    }
}
