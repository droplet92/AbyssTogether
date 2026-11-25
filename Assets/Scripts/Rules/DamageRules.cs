using System;

public static class DamageRules
{
    public static int Damage(int attack, int defense)
    {
        return Math.Min(defense - attack, 0);
    }
}
