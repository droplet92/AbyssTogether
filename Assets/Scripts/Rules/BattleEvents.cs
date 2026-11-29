using AbyssTogether.Keys;

namespace AbyssTogether.Rules
{
    public enum Side
    {
        Team,
        Enemies,
    }

    public readonly struct CombatantId
    {
        public Side Side { get; }
        public int Index { get; }

        private CombatantId(Side side, int index)
        {
            Side = side;
            Index = index;
        }

        public static CombatantId Member(MemberKey member) => new CombatantId(Side.Team, (int)member);
        public static CombatantId Enemy(int index) => new CombatantId(Side.Enemies, index);

        public MemberKey AsMember => (MemberKey)Index;
        public override string ToString() => Side == Side.Team ? AsMember.ToString() : $"Enemy{Index}";
    }

    public enum Motion
    {
        Attack,
        Spell,
        Hit,
    }

    public class BattleCard
    {
        public int Id { get; }
        public CardEffectKey Effect { get; }
        public TargetKey Target { get; }
        public MemberKey Owner { get; }
        public bool Frozen { get; internal set; }
        public bool Blocked { get; internal set; }

        public BattleCard(int id, CardEffectKey effect, TargetKey target, MemberKey owner)
        {
            Id = id;
            Effect = effect;
            Target = target;
            Owner = owner;
        }
    }

    public abstract class BattleEvent { }

    public sealed class TurnStarted : BattleEvent { }

    public sealed class BonusChanged : BattleEvent
    {
        public int Attack { get; }
        public int Defense { get; }
        public int HealerAttack { get; }
        public BonusChanged(int attack, int defense, int healerAttack)
        {
            Attack = attack;
            Defense = defense;
            HealerAttack = healerAttack;
        }
    }

    public sealed class Animated : BattleEvent
    {
        public CombatantId Who { get; }
        public Motion Motion { get; }
        public Animated(CombatantId who, Motion motion)
        {
            Who = who;
            Motion = motion;
        }
    }

    public sealed class HealthChanged : BattleEvent
    {
        public CombatantId Who { get; }
        public int Delta { get; }
        public int Health { get; }
        public int MaxHealth { get; }
        public HealthChanged(CombatantId who, int delta, int health, int maxHealth)
        {
            Who = who;
            Delta = delta;
            Health = health;
            MaxHealth = maxHealth;
        }
    }

    public sealed class AttackChanged : BattleEvent
    {
        public CombatantId Who { get; }
        public int Delta { get; }
        public int Attack { get; }
        public AttackChanged(CombatantId who, int delta, int attack)
        {
            Who = who;
            Delta = delta;
            Attack = attack;
        }
    }

    public sealed class DefenseChanged : BattleEvent
    {
        public CombatantId Who { get; }
        public int Delta { get; }
        public int Defense { get; }
        public DefenseChanged(CombatantId who, int delta, int defense)
        {
            Who = who;
            Delta = delta;
            Defense = defense;
        }
    }

    public sealed class CardDrawn : BattleEvent
    {
        public BattleCard Card { get; }
        public CardDrawn(BattleCard card) => Card = card;
    }

    public sealed class CardPlayed : BattleEvent
    {
        public BattleCard Card { get; }
        public CardPlayed(BattleCard card) => Card = card;
    }

    public sealed class HandDiscarded : BattleEvent { }

    public sealed class EnemyActed : BattleEvent
    {
        public int Enemy { get; }
        public EnemyActionKey NextAction { get; }
        public EnemyActed(int enemy, EnemyActionKey nextAction)
        {
            Enemy = enemy;
            NextAction = nextAction;
        }
    }

    public sealed class EnemyTurnEnded : BattleEvent
    {
        public int Enemy { get; }
        public EnemyTurnEnded(int enemy) => Enemy = enemy;
    }

    public sealed class BattleWon : BattleEvent { }
    public sealed class BattleLost : BattleEvent { }
}
