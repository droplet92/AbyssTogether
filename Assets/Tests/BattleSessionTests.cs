using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;
using AbyssTogether.Rules;
using NUnit.Framework;

public class BattleSessionTests
{
    static readonly (EffectKey, TargetKey, MemberKey)[] StartingDeck =
    {
        (EffectKey.Attack, TargetKey.Monster, MemberKey.Swordsman),
        (EffectKey.Attack, TargetKey.Monster, MemberKey.Swordsman),
        (EffectKey.AttackAll, TargetKey.MonsterAll, MemberKey.Swordsman),
        (EffectKey.Shield, TargetKey.Character, MemberKey.Warrior),
        (EffectKey.Shield, TargetKey.Character, MemberKey.Warrior),
        (EffectKey.ShieldAll, TargetKey.CharacterAll, MemberKey.Warrior),
        (EffectKey.Heal, TargetKey.Character, MemberKey.Healer),
        (EffectKey.Heal, TargetKey.Character, MemberKey.Healer),
        (EffectKey.HealAll, TargetKey.CharacterAll, MemberKey.Healer),
        (EffectKey.Buff, TargetKey.Character, MemberKey.Magician),
        (EffectKey.Debuff, TargetKey.Monster, MemberKey.Magician),
        (EffectKey.Skill, TargetKey.Monster, MemberKey.Magician),
    };

    static Func<int, int, int> First => (min, max) => min;

    static BattleSession.Setup NewSetup(Func<int, int, int> random = null, params BattleSession.Setup.Monster[] monsters)
    {
        var cards = StartingDeck
            .Select(card => new BattleSession.Setup.Card { Effect = card.Item1, Target = card.Item2, Owner = card.Item3 })
            .ToList();
        return new BattleSession.Setup
        {
            Members = new[]
            {
                new BattleSession.Setup.Member { MaxHealth = 30, Health = 30, Attack = 3 },
                new BattleSession.Setup.Member { MaxHealth = 30, Health = 30, Attack = 4 },
                new BattleSession.Setup.Member { MaxHealth = 30, Health = 30, Attack = 9 },
                new BattleSession.Setup.Member { MaxHealth = 30, Health = 30, Attack = 2 },
            },
            Player = MemberKey.Swordsman,
            Cards = cards,
            Monsters = monsters.Length > 0 ? monsters : new[] { Monster(12, 3, EffectKey.ActionAttack) },
            RandomRange = random ?? First,
        };
    }

    static BattleSession.Setup.Monster Monster(int health, int attack, params EffectKey[] actions) =>
        new BattleSession.Setup.Monster { Health = health, Attack = attack, Actions = actions };

    static BattleCard InHand(BattleSession session, EffectKey effect) => session.Hand.First(card => card.Effect == effect);

    static CombatantId FindTargetableEnemy(BattleSession session, BattleCard card)
        => Enumerable.Range(0, session.Enemies.Count)
            .Select(CombatantId.Enemy)
            .FirstOrDefault(enemy => session.CanTarget(card.Target, enemy));

    static List<BattleEvent> FinishTurn(BattleSession session)
    {
        var events = session.EndTurn().ToList();
        while (session.HasEnemyToAct)
            events.AddRange(session.ActNextEnemy());
        events.AddRange(session.StartTurn());
        return events;
    }

    [Test]
    public void Begin_DrawsFourCards_AndAppliesTheItemBonus()
    {
        var setup = NewSetup();
        setup.Sword = true;
        var session = new BattleSession(setup);

        var events = session.Begin();

        Assert.AreEqual(4, events.OfType<CardDrawn>().Count());
        Assert.AreEqual(1, events.OfType<BonusChanged>().Single().Attack);
        Assert.AreEqual(4 + 1, session.GetCardValue(MemberKey.Swordsman));
    }

    [Test]
    public void Shield_GivesTheWarriorsAttackAsDefense()
    {
        var setup = NewSetup();
        setup.Necklace = true;
        var session = new BattleSession(setup);
        session.Begin();

        var shield = InHand(session, EffectKey.Shield);
        var events = session.PlayCard(shield.Id, CombatantId.Member(MemberKey.Healer));

        Assert.AreEqual(3 + 1, events.OfType<DefenseChanged>().Single().Defense);
        Assert.IsInstanceOf<CardPlayed>(events.Last());
    }

    [Test]
    public void Attack_OnTheLastMonster_WinsWithTheHealthAtThatMoment()
    {
        var session = new BattleSession(NewSetup(First, Monster(4, 3, EffectKey.ActionAttack)));
        session.Begin();

        var events = session.PlayCard(InHand(session, EffectKey.Attack).Id, CombatantId.Enemy(0));

        Assert.AreEqual(-4, events.OfType<HealthChanged>().Single().Delta);
        Assert.IsInstanceOf<BattleWon>(events.Last());
        Assert.AreEqual(BattleSession.State.Won, session.Status);
        Assert.AreEqual(30, session.Outcome.Health[MemberKey.Warrior]);
    }

    [Test]
    public void EnemyTurn_RotatesActions_AndHitsThePickedMember()
    {
        var session = new BattleSession(NewSetup(First, Monster(50, 5, EffectKey.ActionAttack, EffectKey.ActionShield)));
        session.Begin();

        var events = FinishTurn(session);

        var hit = events.OfType<HealthChanged>().Single();
        Assert.AreEqual(MemberKey.Healer, hit.Who.AsMember);
        Assert.AreEqual(-5, hit.Delta);
        Assert.AreEqual(EffectKey.ActionShield, events.OfType<EnemyActed>().Single().NextAction);
        var afterEnemyActed = events
            .SkipWhile(battleEvent => !(battleEvent is EnemyActed))
            .ElementAt(1);
        Assert.IsInstanceOf<EnemyTurnEnded>(afterEnemyActed);
        var drawnAfterTurnStart = events
            .SkipWhile(battleEvent => !(battleEvent is TurnStarted))
            .OfType<CardDrawn>()
            .Count();
        Assert.AreEqual(4, drawnAfterTurnStart);
    }

    [Test]
    public void DebuffDraw_ShrinksTheNextDraw_AndTheRingResistsIt()
    {
        var plain = new BattleSession(NewSetup(First, Monster(50, 1, EffectKey.ActionDebuffDraw2)));
        plain.Begin();
        Assert.AreEqual(2, FinishTurn(plain).OfType<CardDrawn>().Count());

        var setup = NewSetup(First, Monster(50, 1, EffectKey.ActionDebuffDraw2));
        setup.Ring = true;
        var resisted = new BattleSession(setup);
        resisted.Begin();
        Assert.AreEqual(3, FinishTurn(resisted).OfType<CardDrawn>().Count());
    }

    [Test]
    public void FreezeHand_FreezesTheNextDrawnCards_WhichCannotBePlayed()
    {
        var session = new BattleSession(NewSetup(First, Monster(50, 1, EffectKey.ActionFreezeHand2)));
        session.Begin();

        var drawn = FinishTurn(session)
            .OfType<CardDrawn>()
            .Select(cardDrawn => cardDrawn.Card)
            .ToList();

        var frozenFlags = drawn
            .Select(card => card.Frozen)
            .ToArray();
        Assert.AreEqual(new[] { true, true, false, false }, frozenFlags);
        var frozen = drawn[0];
        Assert.AreEqual(EffectKey.Shield, frozen.Effect);
        Assert.IsEmpty(session.PlayCard(frozen.Id, CombatantId.Member(MemberKey.Healer)));
        Assert.IsNotEmpty(session.PlayCard(drawn[2].Id, CombatantId.Member(MemberKey.Healer)));
    }

    [Test]
    public void CardsOfAFallenOwner_AreDrawnBlocked()
    {
        var setup = NewSetup();
        var members = setup.Members.ToArray();
        members[(int)MemberKey.Swordsman].Health = 0;
        setup.Members = members;
        setup.Player = MemberKey.Healer;
        var session = new BattleSession(setup);

        var drawn = session.Begin()
            .OfType<CardDrawn>()
            .Select(cardDrawn => cardDrawn.Card)
            .ToList();

        var fallenOwnersBlocked = drawn
            .Where(card => card.Owner == MemberKey.Swordsman)
            .All(card => card.Blocked);
        var othersUnblocked = drawn
            .Where(card => card.Owner != MemberKey.Swordsman)
            .All(card => !card.Blocked);
        Assert.IsTrue(fallenOwnersBlocked);
        Assert.IsTrue(othersUnblocked);
    }

    [Test]
    public void ChosenMemberFalling_LosesAndStopsTheRemainingEnemies()
    {
        var setup = NewSetup(First, Monster(50, 40, EffectKey.ActionAttack), Monster(50, 40, EffectKey.ActionAttack));
        setup.Player = MemberKey.Healer;
        var session = new BattleSession(setup);
        session.Begin();

        var events = FinishTurn(session);

        Assert.IsInstanceOf<BattleLost>(events.Last());
        Assert.AreEqual(1, events.OfType<EnemyActed>().Count());
        Assert.IsFalse(session.HasEnemyToAct);
        Assert.IsEmpty(session.EndTurn());
    }

    [Test]
    public void EnemyTurn_ActsOneEnemyPerStep_AndSkipsTheFallen()
    {
        var session = new BattleSession(NewSetup(First, Monster(4, 3, EffectKey.ActionAttack), Monster(50, 3, EffectKey.ActionAttack)));
        session.Begin();
        session.PlayCard(InHand(session, EffectKey.Attack).Id, CombatantId.Enemy(0));

        session.EndTurn();
        var step = session.ActNextEnemy();

        Assert.AreEqual(1, step.OfType<EnemyActed>().Single().Enemy);
        Assert.IsFalse(session.HasEnemyToAct);
        Assert.IsInstanceOf<TurnStarted>(session.StartTurn().First());
    }

    [Test]
    public void AWholeBattle_RunsToAnEnd_WithoutUnity()
    {
        var random = new Random(1234);
        var session = new BattleSession(NewSetup((min, max) => random.Next(min, max),
            Monster(20, 4, EffectKey.ActionAttack, EffectKey.ActionShieldAttack),
            Monster(16, 3, EffectKey.ActionDebuffAttack, EffectKey.ActionAttack)));
        session.Begin();

        for (int turn = 0; turn < 50 && session.Status == BattleSession.State.Fighting; turn++)
        {
            foreach (var card in session.Hand.ToList())
            {
                var target = card.Target == TargetKey.Monster || card.Target == TargetKey.MonsterAll
                    ? FindTargetableEnemy(session, card)
                    : CombatantId.Member(MemberKey.Swordsman);
                session.PlayCard(card.Id, target);
                if (session.Status != BattleSession.State.Fighting)
                    break;
            }
            FinishTurn(session);
        }

        Assert.AreNotEqual(BattleSession.State.Fighting, session.Status);
    }

    [Test]
    public void UsePotion_WithACardEffect_IsRejected()
    {
        var session = new BattleSession(NewSetup(First, Monster(50, 1, EffectKey.ActionAttack)));
        session.Begin();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            session.UsePotion(EffectKey.Attack, TargetKey.Monster, CombatantId.Enemy(0)));
    }

    [Test]
    public void CarrierFalling_ReportsTheLostBonus()
    {
        var setup = NewSetup(First, Monster(50, 40, EffectKey.ActionAttack));
        setup.MagicBook = true;
        var session = new BattleSession(setup);
        session.Begin();

        var events = FinishTurn(session);

        Assert.IsTrue(session.Team.IsDown(MemberKey.Healer));
        Assert.AreEqual(-1, events.OfType<BonusChanged>().Single().HealerAttack);
    }

    [Test]
    public void PlayCard_OnTheWrongSide_DoesNothing()
    {
        var session = new BattleSession(NewSetup());
        session.Begin();
        var attack = InHand(session, EffectKey.Attack);

        Assert.IsEmpty(session.PlayCard(attack.Id, CombatantId.Member(MemberKey.Warrior)));
        Assert.Contains(attack, session.Hand.ToList());
    }

    [Test]
    public void Potions_ChangeTheTargetsStats()
    {
        var session = new BattleSession(NewSetup());
        session.Begin();
        var warrior = CombatantId.Member(MemberKey.Warrior);

        session.UsePotion(EffectKey.Gem, TargetKey.Character, warrior);
        session.UsePotion(EffectKey.Mushroom, TargetKey.Character, warrior);
        session.UsePotion(EffectKey.Twig, TargetKey.Monster, CombatantId.Enemy(0));

        Assert.AreEqual(99, session.Team[MemberKey.Warrior].Defense);
        Assert.AreEqual(3 + 2, session.Team[MemberKey.Warrior].Attack);
        Assert.AreEqual(3 - 2, session.Enemies[0].Combatant.Attack);
    }
}
