using System.Collections.Generic;
using AbyssTogether.Keys;
using AbyssTogether.Rules;
using NUnit.Framework;

public class SideTests
{
    static Team NewTeam(bool sword = false, bool necklace = false, MemberKey player = MemberKey.Swordsman)
    {
        var members = new List<Combatant>
        {
            new Combatant(30, 30, 3, 0),
            new Combatant(30, 30, 4, 0),
            new Combatant(30, 30, 9, 0),
            new Combatant(30, 30, 2, 0),
        };
        return new Team(members, player, necklace, sword, ring: false, magicBook: false);
    }

    [Test]
    public void Bonus_DropsWhenTheCarrierFalls()
    {
        var team = NewTeam(sword: true);
        team.RefreshBonus();
        Assert.AreEqual(1, team.Bonus.Attack);

        team[MemberKey.Swordsman].ChangeHealth(-40);
        team.RefreshBonus();

        Assert.AreEqual(0, team.Bonus.Attack);
    }

    [Test]
    public void CardValue_UsesDefenseBonusForTheWarrior()
    {
        var team = NewTeam(sword: true, necklace: true);
        team.RefreshBonus();

        Assert.AreEqual(3 + 1, team.GetCardValue(MemberKey.Warrior));
        Assert.AreEqual(4 + 1, team.GetCardValue(MemberKey.Swordsman));
    }

    [Test]
    public void Enemy_RotatesItsActions()
    {
        var enemy = new Enemy(new Combatant(10, 10, 1, 0), new[] { EnemyActionKey.ActionAttack, EnemyActionKey.ActionShield });

        Assert.AreEqual(EnemyActionKey.ActionAttack, enemy.TakeAction());
        Assert.AreEqual(EnemyActionKey.ActionShield, enemy.NextAction);
        Assert.AreEqual(EnemyActionKey.ActionShield, enemy.TakeAction());
        Assert.AreEqual(EnemyActionKey.ActionAttack, enemy.NextAction);
    }

    [Test]
    public void PickTarget_IndexesLivingMembersHealerFirst()
    {
        var team = NewTeam();
        var enemies = new EnemyTeam(new Enemy[0]);
        team[MemberKey.Magician].ChangeHealth(-40);

        Assert.AreEqual(MemberKey.Healer, enemies.PickTarget(team.IsDown, (min, max) => 0));
        Assert.AreEqual(MemberKey.Swordsman, enemies.PickTarget(team.IsDown, (min, max) => 1));
        Assert.AreEqual(MemberKey.Warrior, enemies.PickTarget(team.IsDown, (min, max) => max - 1));
    }

    [Test]
    public void PickTarget_IsNullWhenEveryoneIsDown()
    {
        var team = NewTeam();
        foreach (MemberKey member in System.Enum.GetValues(typeof(MemberKey)))
            team[member].ChangeHealth(-40);

        Assert.IsNull(new EnemyTeam(new Enemy[0]).PickTarget(team.IsDown, (min, max) => 0));
    }

    [Test]
    public void Enemy_WithoutActions_IsRejected()
    {
        Assert.Throws<System.ArgumentException>(() => new Enemy(new Combatant(10, 10, 1, 0), new EnemyActionKey[0]));
    }

    [Test]
    public void ItemBonus_Subtraction_GivesTheChangeOfEachStat()
    {
        var change = new ItemBonus(1, 1, 0, 1) - new ItemBonus(0, 1, 1, 0);

        Assert.AreEqual((1, 0, -1, 1), (change.Attack, change.Defense, change.ResistDebuff, change.HealerAttack));
    }
}
