using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CampScene : MonoBehaviour
{
    [SerializeField] private RewardPanelView rewardPanel;
    [SerializeField] private TeamTalkPanelView teamTalkPanel;
    [SerializeField] private Button restButton;
    [SerializeField] private Button searchAreaButton;
    [SerializeField] private Button teamTalkButton;
    [SerializeField] private Image fadeOut;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;

    private int level = 0;
    private IReadOnlyList<CardData> cards;

    void Awake()
    {
        level = Progress.Instance.Level;
        levelText.text = level.ToString();

        restButton.onClick.AddListener(Rest);
        searchAreaButton.onClick.AddListener(OpenRewardPanel);
        teamTalkButton.onClick.AddListener(OpenTeamTalkPanel);

        restButton.onClick.AddListener(() => ExitCamp());
        rewardPanel.AddConfirmListener(() => ExitCamp());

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

    public void ExitCamp()
    {
        Progress.Instance.Level = level + 1;

        fadeOut.gameObject.SetActive(true);
        fadeOut.DOFade(1f, 1f)
            .OnComplete(() => SceneService.Instance.Load(SceneKey.Level));
    }

    private void Rest()
    {
        foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
        {
            int hp = Party.Instance.GetHealth(member);
            if (hp <= 0) continue;

            Party.Instance.SetHealth(member, Mathf.Min(hp + 6, Party.Instance.MaxHealth(member)));
        }
    }
    private void OpenRewardPanel()
    {
        rewardPanel.gameObject.SetActive(true);
        ScreenLinks.GiveItem(rewardPanel, statusBar);
    }
    private void SwapCards(int removeIndex, int copyIndex)
    {
        var deck = Party.Instance.LoadDeck();
        var copy = deck[copyIndex];
        deck.RemoveAt(removeIndex);
        deck.Insert(removeIndex, copy);
        Party.Instance.SaveDeck(deck);
        ExitCamp();
    }
    private void OpenTeamTalkPanel()
    {
        teamTalkPanel.Show(cards);
    }
}
