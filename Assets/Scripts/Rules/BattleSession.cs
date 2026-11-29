using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;

namespace AbyssTogether.Rules
{
    public class BattleSession
    {
        public BattleSession(Setup setup)
        {
            randomRange = setup.RandomRange;
            var combatants = setup.Members
                .Select(member => new Combatant(member.MaxHealth, member.Health, member.Attack, member.Defense))
                .ToList();
            Team = new Team(combatants, setup.Player, setup.Necklace, setup.Sword, setup.Ring, setup.MagicBook);
            var enemies = setup.Monsters.Select(monster => new Enemy(new Combatant(monster.Health, monster.Health, monster.Attack, monster.Defense), monster.Actions));
            Enemies = new EnemyTeam(enemies);
            var cards = setup.Cards.Select((card, index) => new BattleCard(index, card.Effect, card.Target, card.Owner));
            deck = new Deck<BattleCard>(cards, randomRange);
        }

        public class Setup
        {
            public struct Member
            {
                public int MaxHealth;
                public int Health;
                public int Attack;
                public int Defense;
            }

            public struct Card
            {
                public CardEffectKey Effect;
                public TargetKey Target;
                public MemberKey Owner;
            }

            public struct Monster
            {
                public int Health;
                public int Attack;
                public int Defense;
                public IReadOnlyList<EnemyActionKey> Actions;
            }

            public IReadOnlyList<Member> Members;
            public MemberKey Player;
            public bool Necklace;
            public bool Sword;
            public bool Ring;
            public bool MagicBook;
            public IReadOnlyList<Card> Cards;
            public IReadOnlyList<Monster> Monsters;
            // Returns an int in [min, max), like UnityEngine.Random.Range.
            public Func<int, int, int> RandomRange;
        }

        public class Result
        {
            public IReadOnlyDictionary<MemberKey, int> Health { get; }
            public Result(IReadOnlyDictionary<MemberKey, int> health) => Health = health;
        }

        public enum State
        {
            Fighting,
            Won,
            Lost,
        }

        public Team Team { get; }
        public EnemyTeam Enemies { get; }
        public State Status { get; private set; } = State.Fighting;
        public Result Outcome { get; private set; }
        public IReadOnlyList<BattleCard> Hand => deck.Hand;
        public bool HasEnemyToAct => !IsOver && nextEnemy >= 0 && nextEnemy < Enemies.Count;

        public IReadOnlyList<BattleEvent> Begin()
        {
            events.Clear();
            RefreshBonus();
            AddTurnStart();
            return events.ToList();
        }

        public IReadOnlyList<BattleEvent> PlayCard(int cardId, CombatantId target)
        {
            events.Clear();
            var card = deck.Hand.FirstOrDefault(handCard => handCard.Id == cardId);
            if (IsOver || card == null || card.Frozen || card.Blocked || !CanTarget(card.Target, target))
                return events.ToList();

            ApplyCard(card.Effect, target);
            deck.Play(card);
            events.Add(new CardPlayed(card));
            DecideOutcome();
            return events.ToList();
        }

        public IReadOnlyList<BattleEvent> UsePotion(PotionEffectKey effect, TargetKey targetKey, CombatantId target)
        {
            events.Clear();
            if (IsOver || !CanTarget(targetKey, target))
                return events.ToList();

            ApplyPotion(effect, target);
            DecideOutcome();
            return events.ToList();
        }

        // The enemy turn is taken one enemy at a time: in the game each enemy picks its target only after
        // the previous one's hit has played, and both the pick and the hit's shake draw from the same random source.
        public IReadOnlyList<BattleEvent> EndTurn()
        {
            events.Clear();
            if (IsOver || nextEnemy >= 0) return events.ToList();

            deck.DiscardHand();
            events.Add(new HandDiscarded());
            nextEnemy = 0;
            return events.ToList();
        }

        public IReadOnlyList<BattleEvent> ActNextEnemy()
        {
            events.Clear();
            while (HasEnemyToAct)
            {
                var enemy = nextEnemy++;
                var self = CombatantId.Enemy(enemy);
                ChangeDefense(self, -Get(self).Defense);
                if (Get(self).IsDead)
                    continue;

                ActEnemy(enemy);
                break;
            }
            return events.ToList();
        }

        public IReadOnlyList<BattleEvent> StartTurn()
        {
            events.Clear();
            if (IsOver || nextEnemy < Enemies.Count) return events.ToList();

            nextEnemy = -1;
            AddTurnStart();
            return events.ToList();
        }

        public bool CanTarget(TargetKey key, CombatantId target)
        {
            var wantsTeam = key == TargetKey.Character || key == TargetKey.CharacterAll;
            if (wantsTeam != (target.Side == Side.Team)) return false;
            if (target.Side == Side.Enemies && (target.Index < 0 || target.Index >= Enemies.Count)) return false;
            return !Get(target).IsDead;
        }

        public int GetCardValue(MemberKey owner) => Team.GetCardValue(owner);

        private const int DrawsPerTurn = 4;
        private const int BlockAllDefense = 99;
        private static readonly MemberKey[] Members = { MemberKey.Warrior, MemberKey.Swordsman, MemberKey.Magician, MemberKey.Healer };
        private static readonly MemberKey[] TurnOrder = { MemberKey.Healer, MemberKey.Magician, MemberKey.Swordsman, MemberKey.Warrior };

        private readonly Func<int, int, int> randomRange;
        private readonly Deck<BattleCard> deck;
        private readonly List<BattleEvent> events = new List<BattleEvent>();
        private int drawCount = DrawsPerTurn;
        private int nextEnemy = -1;

        private void AddTurnStart()
        {
            events.Add(new TurnStarted());
            foreach (var member in TurnOrder)
                ChangeDefense(CombatantId.Member(member), -Team[member].Defense);

            for (var i = 0; i < drawCount; i++)
            {
                var card = deck.Draw();
                if (card == null)
                    continue;

                card.Blocked = Team.IsDown(card.Owner);
                card.Frozen = deck.TryConsumeFreeze();
                events.Add(new CardDrawn(card));
            }
            drawCount = DrawsPerTurn;
            deck.SetFreeze(0);
        }

        private void ActEnemy(int enemy)
        {
            var target = Enemies.PickTarget(Team.IsDown, randomRange);
            if (target != null)
            {
                ApplyEnemyAction(Enemies[enemy].TakeAction(), CombatantId.Enemy(enemy), CombatantId.Member(target.Value));
                events.Add(new EnemyActed(enemy, Enemies[enemy].NextAction));
                DecideOutcome();
                if (IsOver) return;
            }
            events.Add(new EnemyTurnEnded(enemy));
        }

        private bool IsOver => Status != State.Fighting;

        private void DecideOutcome()
        {
            if (Enemies.AreAllDown)
            {
                Status = State.Won;
                Outcome = new Result(Members.ToDictionary(member => member, member => Team[member].CurrentHealth));
                events.Add(new BattleWon());
            }
            else if (Team.IsPlayerDown)
            {
                Status = State.Lost;
                events.Add(new BattleLost());
            }
        }

        private void RefreshBonus()
        {
            var before = Team.Bonus;
            Team.RefreshBonus();
            var delta = Team.Bonus - before;
            if (delta.Attack != 0 || delta.Defense != 0 || delta.HealerAttack != 0)
                events.Add(new BonusChanged(delta.Attack, delta.Defense, delta.HealerAttack));
        }

        private Combatant Get(CombatantId id)
            => id.Side == Side.Team
                ? Team[id.AsMember]
                : Enemies[id.Index].Combatant;

        private void Animate(CombatantId who, Motion motion)
        {
            if (!Get(who).IsDead)
                events.Add(new Animated(who, motion));
        }

        private void ChangeHealth(CombatantId who, int delta)
        {
            var applied = Get(who).ChangeHealth(delta);
            if (applied != null)
                events.Add(new HealthChanged(who, applied.Value, Get(who).CurrentHealth, Get(who).MaxHealth));
        }

        private void ChangeAttack(CombatantId who, int delta)
        {
            var applied = Get(who).ChangeAttack(delta);
            if (applied != null)
                events.Add(new AttackChanged(who, applied.Value, Get(who).Attack));
        }

        private void ChangeDefense(CombatantId who, int delta)
        {
            var applied = Get(who).ChangeDefense(delta);
            if (applied != null)
                events.Add(new DefenseChanged(who, applied.Value, Get(who).Defense));
        }

        private void ApplyCard(CardEffectKey effect, CombatantId target)
        {
            var bonus = Team.Bonus;
            var warrior = CombatantId.Member(MemberKey.Warrior);
            var swordsman = CombatantId.Member(MemberKey.Swordsman);
            var magician = CombatantId.Member(MemberKey.Magician);
            var healer = CombatantId.Member(MemberKey.Healer);

            switch (effect)
            {
                case CardEffectKey.Attack:
                    Animate(swordsman, Motion.Attack);
                    Animate(target, Motion.Hit);
                    ChangeHealth(target, DamageRules.CalculateDamage(Get(swordsman).Attack + bonus.Attack, Get(target).Defense));
                    break;
                case CardEffectKey.AttackAll:
                {
                    var attack = Get(swordsman).Attack + bonus.Attack;
                    Animate(swordsman, Motion.Attack);
                    for (var i = 0; i < Enemies.Count; i++)
                    {
                        var enemy = CombatantId.Enemy(i);
                        Animate(enemy, Motion.Hit);
                        ChangeHealth(enemy, DamageRules.CalculateDamage(attack, Get(enemy).Defense));
                    }
                    break;
                }
                case CardEffectKey.Shield:
                    Animate(target, Motion.Spell);
                    ChangeDefense(target, Get(warrior).Attack + bonus.Defense);
                    break;
                case CardEffectKey.ShieldAll:
                {
                    var defense = Get(warrior).Attack + bonus.Defense;
                    foreach (var member in Members)
                    {
                        Animate(CombatantId.Member(member), Motion.Spell);
                        ChangeDefense(CombatantId.Member(member), defense);
                    }
                    break;
                }
                case CardEffectKey.Buff:
                    Animate(target, Motion.Spell);
                    ChangeAttack(target, 3);
                    break;
                case CardEffectKey.Debuff:
                    Animate(magician, Motion.Spell);
                    Animate(target, Motion.Hit);
                    ChangeAttack(target, -1);
                    break;
                case CardEffectKey.Skill:
                    Animate(magician, Motion.Spell);
                    Animate(target, Motion.Hit);
                    ChangeHealth(target, DamageRules.CalculateDamage(Get(magician).Attack + bonus.Attack, Get(target).Defense));
                    break;
                case CardEffectKey.Heal:
                    Animate(target, Motion.Spell);
                    ChangeHealth(target, Get(healer).Attack + bonus.Attack + bonus.HealerAttack);
                    break;
                case CardEffectKey.HealAll:
                {
                    var heal = Get(healer).Attack + bonus.Attack + bonus.HealerAttack;
                    foreach (var member in Members)
                    {
                        Animate(CombatantId.Member(member), Motion.Spell);
                        ChangeHealth(CombatantId.Member(member), heal);
                    }
                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(effect), effect, "Unknown card effect.");
            }
            RefreshBonus();
        }

        private void ApplyEnemyAction(EnemyActionKey action, CombatantId self, CombatantId target)
        {
            var bonus = Team.Bonus;

            switch (action)
            {
                case EnemyActionKey.ActionAttack:
                case EnemyActionKey.ActionDoubleAttack:
                {
                    var defense = Get(target).Defense + bonus.Defense;
                    var attack = Get(self).Attack * (action == EnemyActionKey.ActionDoubleAttack ? 2 : 1);
                    Animate(self, Motion.Attack);
                    Animate(target, Motion.Hit);
                    ChangeHealth(target, DamageRules.CalculateDamage(attack, defense));
                    break;
                }
                case EnemyActionKey.ActionShieldAttack:
                {
                    var defense = Get(target).Defense + bonus.Defense;
                    Animate(self, Motion.Attack);
                    ChangeDefense(self, 6);
                    Animate(target, Motion.Hit);
                    ChangeHealth(target, DamageRules.CalculateDamage(Get(self).Attack, defense));
                    break;
                }
                case EnemyActionKey.ActionShield:
                    Animate(self, Motion.Spell);
                    ChangeDefense(self, 6);
                    break;
                case EnemyActionKey.ActionBuffAttack:
                    Animate(self, Motion.Spell);
                    ChangeAttack(self, 3);
                    break;
                case EnemyActionKey.ActionDodgeAttack:
                    Animate(self, Motion.Spell);
                    ChangeDefense(self, BlockAllDefense);
                    break;
                case EnemyActionKey.ActionDebuffAttack:
                    Animate(self, Motion.Spell);
                    Animate(target, Motion.Hit);
                    ChangeAttack(target, -3 + bonus.ResistDebuff);
                    break;
                case EnemyActionKey.ActionDebuffDraw1:
                case EnemyActionKey.ActionDebuffDraw2:
                    Animate(self, Motion.Spell);
                    drawCount -= (action == EnemyActionKey.ActionDebuffDraw1 ? 1 : 2) - bonus.ResistDebuff;
                    foreach (var member in Members)
                        Animate(CombatantId.Member(member), Motion.Hit);
                    break;
                case EnemyActionKey.ActionFreezeHand1:
                case EnemyActionKey.ActionFreezeHand2:
                    Animate(self, Motion.Spell);
                    deck.SetFreeze((action == EnemyActionKey.ActionFreezeHand1 ? 1 : 2) - bonus.ResistDebuff);
                    foreach (var member in Members)
                        Animate(CombatantId.Member(member), Motion.Hit);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown enemy action.");
            }
            RefreshBonus();
        }

        private void ApplyPotion(PotionEffectKey effect, CombatantId target)
        {
            var healer = CombatantId.Member(MemberKey.Healer);

            switch (effect)
            {
                case PotionEffectKey.BluePotion:
                    Animate(healer, Motion.Spell);
                    ChangeAttack(healer, 1);
                    break;
                case PotionEffectKey.GreenPotion:
                    Animate(target, Motion.Spell);
                    ChangeDefense(target, 2);
                    break;
                case PotionEffectKey.Gem:
                    Animate(target, Motion.Spell);
                    ChangeDefense(target, BlockAllDefense);
                    break;
                case PotionEffectKey.Mushroom:
                    Animate(target, Motion.Spell);
                    ChangeAttack(target, 2);
                    break;
                case PotionEffectKey.Twig:
                    Animate(target, Motion.Hit);
                    ChangeAttack(target, -2);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(effect), effect, "Unknown potion effect.");
            }
            RefreshBonus();
        }
    }
}
