using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BattleScene : MonoBehaviour
{
    [SerializeField] private BattleScreen battleScreen;
    [SerializeField] private StatusBarView statusBar;
    [SerializeField] private SettingsScreen settingsPanel;
    [SerializeField] private DeckPanelView deckPanel;
    [SerializeField] private ResultPanelView resultPanel;
    [SerializeField] private RewardPanelView rewardPanel;

    private BattleSession session;
    private IReadOnlyList<CardData> cards;

    void Awake()
    {
        int level = Progress.Instance.Level;
        var monsters = ContentService.Instance.FindLevel(level).monsters;
        cards = Party.Instance.DeckCards();

        session = new BattleSession(CreateSetup(monsters));
        ShowCombatants(monsters);

        deckPanel.Initialize(cards);
        ScreenLinks.ConnectSettings(settingsPanel);
        ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
        resultPanel.Initialize();
        resultPanel.NextLevelChosen += won =>
        {
            Progress.Instance.Level = won + 1;
            LeaveBattle(SceneKey.Level, MusicKey.NonBattle);
        };
        resultPanel.DefeatConfirmed += () => LeaveBattle(SceneKey.Opening, MusicKey.Opening);
        resultPanel.PotionRewardChosen += () => OpenReward(ScreenLinks.GivePotion);
        resultPanel.ItemRewardChosen += () => OpenReward(ScreenLinks.GiveItem);
        rewardPanel.AddConfirmListener(() => rewardPanel.gameObject.SetActive(false));

        battleScreen.Initialize(level);
        battleScreen.EndTurnRequested += EndTurn;
        battleScreen.Hand.CardDropped += PlayCard;
        StartCoroutine(PlayTurnStart(session.Begin()));
    }
    void Start()
    {
        ScreenLinks.ShowStatusBar(statusBar, member => session.Team.IsDown(member));
        foreach (var slot in statusBar.Potions)
        {
            slot.EnableDrop(battleScreen.CanDrop, battleScreen.Highlight);
            slot.Dropped += UsePotion;
        }
    }

    private BattleSession.Setup CreateSetup(IReadOnlyList<MonsterData> monsters)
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
        return new BattleSession.Setup
        {
            Members = members,
            Player = Party.Instance.PlayerMember,
            Necklace = Party.Instance.HasItem("Necklace"),
            Sword = Party.Instance.HasItem("Sword"),
            Ring = Party.Instance.HasItem("Ring"),
            MagicBook = Party.Instance.HasItem("MagicBook"),
            Cards = cards.Select(card => new BattleSession.Setup.Card
            {
                Effect = Parse<EffectKey>(card.cardName),
                Target = Parse<TargetKey>(card.targetType),
                Owner = card.owner,
            }).ToList(),
            Monsters = monsters.Select(monster => new BattleSession.Setup.Monster
            {
                Health = monster.health,
                Attack = monster.attack,
                Defense = monster.defense,
                Actions = monster.actions.Select(Parse<EffectKey>).ToList(),
            }).ToList(),
            RandomRange = UnityEngine.Random.Range,
        };
    }

    private void ShowCombatants(IReadOnlyList<MonsterData> monsters)
    {
        foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
        {
            var combatant = session.Team[member];
            battleScreen.Members[(int)member].ShowMember(combatant.CurrentHealth, combatant.MaxHealth, combatant.Attack, combatant.Defense);
        }
        for (int i = 0; i < battleScreen.Enemies.Count; i++)
        {
            var view = battleScreen.Enemies[i];
            if (i >= monsters.Count)
            {
                view.gameObject.SetActive(false);
                continue;
            }
            view.gameObject.SetActive(true);
            var enemy = session.Enemies[i];
            view.ShowEnemy(monsters[i].body, monsters[i].bodyHightlight, ActionIcon(enemy.NextAction),
                enemy.Combatant.CurrentHealth, enemy.Combatant.Attack, enemy.Combatant.Defense);
        }
    }

    private void PlayCard(int cardId, IDropTarget target)
    {
        var events = session.PlayCard(cardId, IdOf((CombatantView)target));
        if (events.Count == 0)
            battleScreen.Hand.Return(cardId);
        else
            StartCoroutine(Play(events));
    }
    private void UsePotion(PotionSlotWidget slot, IDropTarget target)
    {
        StartCoroutine(Play(session.UsePotion(Parse<EffectKey>(slot.PotionName), Parse<TargetKey>(slot.TargetType), IdOf((CombatantView)target))));
    }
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
        foreach (var e in events)
        {
            switch (e)
            {
                case TurnStarted _:
                    yield return battleScreen.ShowTurnBanner();
                    break;
                case BonusChanged bonus:
                    battleScreen.ShowBonus(bonus.Attack, bonus.Defense, bonus.HealerAttack);
                    battleScreen.Hand.ShowValues(session.CardValue);
                    break;
                case Animated animated:
                    Animate(ViewOf(animated.Who), animated.Motion);
                    break;
                case HealthChanged health:
                    ViewOf(health.Who).ShowHealth(health.Delta, health.Health, health.MaxHealth);
                    break;
                case AttackChanged attack:
                    ViewOf(attack.Who).ShowAttack(attack.Delta, attack.Attack);
                    if (attack.Who.Side == Side.Team)
                        battleScreen.Hand.ShowValues(session.CardValue);
                    break;
                case DefenseChanged defense:
                    ViewOf(defense.Who).ShowDefense(defense.Delta, defense.Defense);
                    break;
                case CardDrawn drawn:
                    battleScreen.Hand.AddCard(drawn.Card.Id, cards[drawn.Card.Id], session.CardValue(drawn.Card.Owner), drawn.Card.Blocked, drawn.Card.Frozen);
                    yield return new WaitForSeconds(0.5f);
                    break;
                case CardPlayed played:
                    battleScreen.Hand.Discard(played.Card.Id);
                    break;
                case HandDiscarded _:
                    yield return battleScreen.Hand.DiscardAll();
                    break;
                case EnemyActed acted:
                    battleScreen.Enemies[acted.Enemy].ShowNextAction(ActionIcon(acted.NextAction));
                    break;
                case EnemyTurnEnded _:
                    yield return new WaitForSeconds(1f);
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

        int level = Progress.Instance.Level;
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
        }
    }

    private CombatantView ViewOf(CombatantId id) =>
        id.Side == Side.Team ? battleScreen.Members[id.Index] : battleScreen.Enemies[id.Index];

    private CombatantId IdOf(CombatantView view) =>
        view.IsEnemy ? CombatantId.Enemy(battleScreen.Enemies.ToList().IndexOf(view)) : CombatantId.Member((MemberKey)battleScreen.Members.ToList().IndexOf(view));

    private static Sprite ActionIcon(EffectKey action) => ContentService.Instance.FindAction(action.ToString()).icon;

    private static T Parse<T>(string name) where T : struct => (T)Enum.Parse(typeof(T), name);

    private void OpenReward(Action<RewardPanelView, StatusBarView> give)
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
