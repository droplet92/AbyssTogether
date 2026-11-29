using AbyssTogether.Rules;
using NUnit.Framework;

public class CombatantTests
{
    [TestCase(5, 0, 0, -5)]
    [TestCase(5, 3, 0, -2)]
    [TestCase(5, 5, 0, 0)]
    [TestCase(5, 9, 0, 0)]
    [TestCase(5, 3, 1, -1)]
    public void Damage_IsAttackMinusDefense_AndNeverHeals(int attack, int defense, int defenseBonus, int expected)
    {
        var target = new Combatant(10, 10, 0, defense);

        Assert.AreEqual(expected, target.CalculateDamageFrom(attack, defenseBonus));
    }

    [Test]
    public void Healing_StopsAtMaxHealth()
    {
        var combatant = new Combatant(maxHealth: 30, currentHealth: 28, attack: 3, defense: 0);

        int? applied = combatant.ChangeHealth(5);

        Assert.AreEqual(30, combatant.CurrentHealth);
        Assert.AreEqual(2, applied);
    }

    [Test]
    public void Damage_CanDropHealthBelowZero()
    {
        var combatant = new Combatant(30, 4, 3, 0);

        combatant.ChangeHealth(-6);

        Assert.AreEqual(-2, combatant.CurrentHealth);
        Assert.IsTrue(combatant.IsDead);
    }

    [Test]
    public void DeadUnit_IgnoresAllChanges()
    {
        var combatant = new Combatant(30, 0, 3, 2);

        Assert.IsNull(combatant.ChangeHealth(10));
        Assert.IsNull(combatant.ChangeAttack(1));
        Assert.IsNull(combatant.ChangeDefense(1));
        Assert.AreEqual(0, combatant.CurrentHealth);
        Assert.AreEqual(3, combatant.Attack);
        Assert.AreEqual(2, combatant.Defense);
    }

    [Test]
    public void Attack_DoesNotGoBelowZero_AndReportsActualChange()
    {
        var combatant = new Combatant(30, 30, attack: 2, defense: 0);

        int? applied = combatant.ChangeAttack(-3);

        Assert.AreEqual(0, combatant.Attack);
        Assert.AreEqual(-2, applied);
    }

    [Test]
    public void Defense_DoesNotGoBelowZero_AndReportsActualChange()
    {
        var combatant = new Combatant(30, 30, attack: 0, defense: 1);

        int? applied = combatant.ChangeDefense(-5);

        Assert.AreEqual(0, combatant.Defense);
        Assert.AreEqual(-1, applied);
    }
}
