using System;

namespace AbyssTogether.Rules
{
    public class Combatant
    {
        public int MaxHealth { get; }
        public int CurrentHealth { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        public Combatant(int maxHealth, int currentHealth, int attack, int defense)
        {
            MaxHealth = maxHealth;
            CurrentHealth = currentHealth;
            Attack = attack;
            Defense = defense;
        }

        // Each change returns the amount to show, or null when the unit is dead. A heal shows its full amount, not only what it restored.
        public int? ChangeHealth(int delta)
        {
            if (IsDead) return null;

            var applied = Math.Min(delta, MaxHealth);
            CurrentHealth = Math.Min(CurrentHealth + applied, MaxHealth);
            return applied;
        }
        public int? ChangeAttack(int delta)
        {
            if (IsDead) return null;

            var before = Attack;
            Attack = Math.Max(Attack + delta, 0);
            return Attack - before;
        }
        public int? ChangeDefense(int delta)
        {
            if (IsDead) return null;

            var before = Defense;
            Defense = Math.Max(Defense + delta, 0);
            return Defense - before;
        }
    }
}
