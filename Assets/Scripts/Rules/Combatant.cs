using System;

namespace AbyssTogether.Rules
{
    public class Combatant
    {
        public Combatant(int maxHealth, int currentHealth, int attack, int defense)
        {
            MaxHealth = maxHealth;
            CurrentHealth = currentHealth;
            Attack = attack;
            Defense = defense;
        }

        public int MaxHealth { get; }
        public int CurrentHealth { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        // Negative or zero: an attack never heals.
        public int CalculateDamageFrom(int attack, int defenseBonus = 0) => Math.Min(Defense + defenseBonus - attack, 0);

        // Each change returns the amount actually applied, or null when the unit is dead.
        public int? ChangeHealth(int delta)
        {
            if (IsDead) return null;

            var before = CurrentHealth;
            CurrentHealth = Math.Min(CurrentHealth + delta, MaxHealth);
            return CurrentHealth - before;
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
