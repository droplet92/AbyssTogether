using System;

namespace AbyssTogether.Rules
{
    public static class DamageRules
    {
        public static int CalculateDamage(int attack, int defense) => Math.Min(defense - attack, 0);
    }
}
