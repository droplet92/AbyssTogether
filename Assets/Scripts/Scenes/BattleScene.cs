using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.Rules;
using AbyssTogether.View;
using UnityEngine;
using Motion = AbyssTogether.Rules.Motion;

namespace AbyssTogether.Scenes
{
    public class BattleScene : MonoBehaviour
    {
        [SerializeField] private BattleScreen battleScreen;
        [SerializeField] private StatusBarView statusBar;
        [SerializeField] private SettingsScreen settingsPanel;
        [SerializeField] private DeckPanelView deckPanel;
        [SerializeField] private ResultPanelView resultPanel;
        [SerializeField] private RewardPanelView rewardPanel;

        void Awake() => StartBattle();
        void Start() => ShowStatusBar();

        private static readonly WaitForSeconds CardDrawDelay = new WaitForSeconds(0.5f);
        private static readonly WaitForSeconds EnemyTurnDelay = new WaitForSeconds(1f);

        private BattleSession session;
        private IReadOnlyList<CardData> cards;

        private void StartBattle()
        {
            var level = RunProgress.Instance.Level;
            var monsters = ContentService.Instance.FindLevel(level).monsters;
            cards = Party.Instance.LoadDeckCards();
            session = new BattleSession(CreateSetup(monsters));

            ShowCombatants(monsters);
            ConnectPanels();
            ConnectBattleScreen(level);
            StartCoroutine(PlayTurnStart(session.Begin()));
        }

        private void ShowStatusBar()
        {
            ScreenLinks.ShowStatusBar(statusBar, session.Team.IsDown);
            foreach (var slot in statusBar.Potions)
            {
                slot.EnableDrop(battleScreen.CanDrop, battleScreen.Highlight);
                slot.Dropped += UsePotion;
            }
        }

        private void ConnectPanels()
        {
            deckPanel.Initialize(cards);
            ScreenLinks.ConnectSettings(settingsPanel);
            ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
            resultPanel.Initialize();
            resultPanel.NextLevelChosen += GoToNextLevel;
            resultPanel.DefeatConfirmed += ReturnToOpening;
            resultPanel.PotionRewardChosen += OpenPotionReward;
            resultPanel.ItemRewardChosen += OpenItemReward;
            rewardPanel.AddConfirmListener(CloseReward);
        }

        private void ConnectBattleScreen(int level)
        {
            battleScreen.Initialize(level);
            battleScreen.EndTurnRequested += EndTurn;
            battleScreen.Hand.CardDropped += PlayCard;
        }

        private BattleSession.Setup CreateSetup(IReadOnlyList<MonsterData> monsters)
            => new BattleSession.Setup
            {
                Members = CreateMemberSetups(),
                Player = Party.Instance.PlayerMember,
                Necklace = Party.Instance.HasItem("Necklace"),
                Sword = Party.Instance.HasItem("Sword"),
                Ring = Party.Instance.HasItem("Ring"),
                MagicBook = Party.Instance.HasItem("MagicBook"),
                Cards = cards.Select(CreateCardSetup).ToList(),
                Monsters = monsters.Select(CreateMonsterSetup).ToList(),
                RandomRange = UnityEngine.Random.Range,
            };

        private static List<BattleSession.Setup.Member> CreateMemberSetups()
        {
            var members = new List<BattleSession.Setup.Member>();
            foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
            {
                var data = ContentService.Instance.FindMember(member);
                members.Add(new BattleSession.Setup.Member
                {
                    MaxHealth = data.maxHealth,
                    Health = Party.Instance.GetHealth(member, data.maxHealth),
                    Attack = data.attack,
                    Defense = data.defense,
                });
            }
            return members;
        }

        private static BattleSession.Setup.Card CreateCardSetup(CardData card)
            => new BattleSession.Setup.Card { Effect = card.Effect, Target = card.Target, Owner = card.owner };

        private static BattleSession.Setup.Monster CreateMonsterSetup(MonsterData monster)
            => new BattleSession.Setup.Monster
            {
                Health = monster.health,
                Attack = monster.attack,
                Defense = monster.defense,
                Actions = monster.ActionKeys.ToList(),
            };

        private void ShowCombatants(IReadOnlyList<MonsterData> monsters)
        {
            foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
            {
                var combatant = session.Team[member];
                battleScreen.Members[(int)member].ShowMember(combatant.CurrentHealth, combatant.MaxHealth, combatant.Attack, combatant.Defense);
            }
            for (var i = 0; i < battleScreen.Enemies.Count; i++)
            {
                var view = battleScreen.Enemies[i];
                if (i >= monsters.Count)
                {
                    view.gameObject.SetActive(false);
                    continue;
                }
                view.gameObject.SetActive(true);
                var enemy = session.Enemies[i];
                view.ShowEnemy(monsters[i].body, monsters[i].bodyHightlight, FindActionIcon(enemy.NextAction),
                    enemy.Combatant.CurrentHealth, enemy.Combatant.Attack, enemy.Combatant.Defense);
            }
        }

        private void PlayCard(int cardId, IDropTarget target)
        {
            var events = session.PlayCard(cardId, GetId((CombatantView)target));
            if (events.Count == 0)
                battleScreen.Hand.Return(cardId);
            else
                StartCoroutine(Play(events));
        }

        private void UsePotion(PotionSlotWidget slot, IDropTarget target)
            => StartCoroutine(Play(session.UsePotion(slot.Potion.Effect, slot.Potion.Target, GetId((CombatantView)target))));

        private void EndTurn()
        {
            battleScreen.SetEndTurnActive(false);
            StartCoroutine(PlayEnemyTurn());
        }

        private IEnumerator PlayEnemyTurn()
        {
            yield return Play(session.EndTurn());
            while (session.HasEnemyToAct)
                yield return Play(session.ActNextEnemy());

            if (session.Status == BattleSession.State.Fighting)
                yield return PlayTurnStart(session.StartTurn());
        }

        private IEnumerator PlayTurnStart(IReadOnlyList<BattleEvent> events)
        {
            yield return Play(events);
            battleScreen.SetEndTurnActive(true);
        }

        private IEnumerator Play(IReadOnlyList<BattleEvent> events)
        {
            foreach (var battleEvent in events)
            {
                switch (battleEvent)
                {
                    case TurnStarted _:
                        yield return battleScreen.ShowTurnBanner();
                        break;
                    case BonusChanged bonus:
                        battleScreen.ShowBonus(bonus.Attack, bonus.Defense, bonus.HealerAttack);
                        battleScreen.Hand.ShowValues(session.GetCardValue);
                        break;
                    case Animated animated:
                        Animate(GetView(animated.Who), animated.Motion);
                        break;
                    case HealthChanged health:
                        GetView(health.Who).ShowHealth(health.Delta, health.Health, health.MaxHealth);
                        break;
                    case AttackChanged attack:
                        GetView(attack.Who).ShowAttack(attack.Delta, attack.Attack);
                        if (attack.Who.Side == Side.Team)
                            battleScreen.Hand.ShowValues(session.GetCardValue);

                        break;
                    case DefenseChanged defense:
                        GetView(defense.Who).ShowDefense(defense.Delta, defense.Defense);
                        break;
                    case CardDrawn drawn:
                        battleScreen.Hand.AddCard(drawn.Card.Id, cards[drawn.Card.Id], session.GetCardValue(drawn.Card.Owner), drawn.Card.Blocked, drawn.Card.Frozen);
                        yield return CardDrawDelay;
                        break;
                    case CardPlayed played:
                        battleScreen.Hand.Discard(played.Card.Id);
                        break;
                    case HandDiscarded _:
                        yield return battleScreen.Hand.DiscardAll();
                        break;
                    case EnemyActed acted:
                        battleScreen.Enemies[acted.Enemy].ShowNextAction(FindActionIcon(acted.NextAction));
                        break;
                    case EnemyTurnEnded _:
                        yield return EnemyTurnDelay;
                        break;
                    case BattleWon _:
                        Win();
                        break;
                    case BattleLost _:
                        resultPanel.gameObject.SetActive(true);
                        resultPanel.ShowDefeat();
                        break;
                }
            }
        }

        private void Win()
        {
            foreach (var member in session.Outcome.Health)
                Party.Instance.SetHealth(member.Key, member.Value);

            var level = RunProgress.Instance.Level;
            if (level == ContentService.Instance.LastLevel)
            {
                LeaveBattle(SceneKey.Ending, MusicKey.NonBattle);
            }
            else
            {
                resultPanel.gameObject.SetActive(true);
                resultPanel.ShowWin(level);
            }
        }

        private static void Animate(CombatantView view, Motion motion)
        {
            switch (motion)
            {
                case Motion.Attack: view.AnimateAttack(); break;
                case Motion.Spell: view.AnimateSpell(); break;
                case Motion.Hit: view.AnimateHit(); break;
                default: throw new ArgumentOutOfRangeException(nameof(motion), motion, null);
            }
        }

        private CombatantView GetView(CombatantId id)
            => id.Side == Side.Team
                ? battleScreen.Members[id.Index]
                : battleScreen.Enemies[id.Index];

        private CombatantId GetId(CombatantView view)
        {
            if (view.IsEnemy) return CombatantId.Enemy(battleScreen.Enemies.ToList().IndexOf(view));
            return CombatantId.Member((MemberKey)battleScreen.Members.ToList().IndexOf(view));
        }

        private static Sprite FindActionIcon(EnemyActionKey action) => ContentService.Instance.FindAction(action.ToString()).icon;

        private void GoToNextLevel(int wonLevel)
        {
            RunProgress.Instance.Level = wonLevel + 1;
            LeaveBattle(SceneKey.Level, MusicKey.NonBattle);
        }

        private void ReturnToOpening() => LeaveBattle(SceneKey.Opening, MusicKey.Opening);

        private void OpenPotionReward() => OpenReward(ScreenLinks.GivePotion);
        private void OpenItemReward() => OpenReward(ScreenLinks.GiveItem);

        private void OpenReward(Action<RewardPanelView, StatusBarView> give)
        {
            rewardPanel.gameObject.SetActive(true);
            give(rewardPanel, statusBar);
        }

        private void CloseReward() => rewardPanel.gameObject.SetActive(false);

        private void LeaveBattle(SceneKey next, MusicKey music)
        {
            if (SceneService.Instance.TryLoadAfter(next, AudioService.FadeSeconds))
                AudioService.Instance.CrossFade(MusicKey.Battle, music);
        }
    }
}
