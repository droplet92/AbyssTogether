using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.Rules;
using AbyssTogether.View;
using UnityEngine;

namespace AbyssTogether.Scenes
{
    public class CampScene : MonoBehaviour
    {
        [SerializeField] private CampScreen campScreen;
        [SerializeField] private RewardPanelView rewardPanel;
        [SerializeField] private TeamTalkPanelView teamTalkPanel;
        [SerializeField] private StatusBarView statusBar;
        [SerializeField] private SettingsScreen settingsPanel;
        [SerializeField] private DeckPanelView deckPanel;

        void Awake() => OpenCamp();
        void Start() => ScreenLinks.ShowStatusBar(statusBar, null);

        private int level = 0;
        private bool isLeaving = false;
        private IReadOnlyList<CardData> cards;
        private CampSession session;
        private static readonly MemberKey[] Members = (MemberKey[])Enum.GetValues(typeof(MemberKey));

        private void OpenCamp()
        {
            level = RunProgress.Instance.Level;
            var health = Members
                .Select(member => Party.Instance.GetHealth(member))
                .ToList();
            var maxHealth = Members
                .Select(member => Party.Instance.GetMaxHealth(member))
                .ToList();
            session = new CampSession(health, maxHealth, Party.Instance.LoadDeck());
            cards = Party.Instance.LoadDeckCards();

            ConnectCampScreen();
            ConnectPanels();
        }

        private void ConnectCampScreen()
        {
            campScreen.Initialize(level);
            campScreen.RestRequested += Rest;
            campScreen.SearchRequested += OpenRewardPanel;
            campScreen.TeamTalkRequested += OpenTeamTalkPanel;
        }

        private void ConnectPanels()
        {
            rewardPanel.AddConfirmListener(ExitCamp);
            deckPanel.Initialize(cards);
            teamTalkPanel.ReplacementChosen += ReplaceCard;
            ScreenLinks.ConnectSettings(settingsPanel);
            ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
        }

        private void ExitCamp()
        {
            if (isLeaving) return;

            isLeaving = true;
            RunProgress.Instance.Level = level + 1;
            campScreen.FadeOut(() => SceneService.Instance.Load(SceneKey.Level));
        }

        private void Rest()
        {
            if (isLeaving) return;

            session.Rest();
            foreach (var member in Members)
                Party.Instance.SetHealth(member, session.Health[(int)member]);
            ExitCamp();
        }

        private void OpenRewardPanel()
        {
            rewardPanel.gameObject.SetActive(true);
            ScreenLinks.GiveItem(rewardPanel, statusBar);
        }

        private void ReplaceCard(int removeIndex, int copyIndex)
        {
            if (isLeaving) return;

            session.ReplaceWithCopy(removeIndex, copyIndex);
            Party.Instance.SaveDeck(session.Deck.ToList());
            ExitCamp();
        }

        private void OpenTeamTalkPanel() => teamTalkPanel.Show(cards);
    }
}
