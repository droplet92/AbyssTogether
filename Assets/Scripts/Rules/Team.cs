using System.Collections.Generic;
using System.Linq;

public class Team
{
    private readonly Combatant[] members;
    private readonly bool necklace;
    private readonly bool sword;
    private readonly bool ring;
    private readonly bool magicBook;

    public MemberKey Player { get; }
    public ItemBonus Bonus { get; private set; }

    public Team(IReadOnlyList<Combatant> members, MemberKey player, bool necklace, bool sword, bool ring, bool magicBook)
    {
        this.members = members.ToArray();
        Player = player;
        this.necklace = necklace;
        this.sword = sword;
        this.ring = ring;
        this.magicBook = magicBook;
    }

    public Combatant this[MemberKey member] => members[(int)member];
    public bool IsDown(MemberKey member) => this[member].IsDead;
    public bool PlayerDown => IsDown(Player);

    public ItemBonus RefreshBonus()
    {
        var next = ItemBonus.From(necklace, sword, ring, magicBook,
            !IsDown(MemberKey.Warrior), !IsDown(MemberKey.Swordsman), !IsDown(MemberKey.Magician), !IsDown(MemberKey.Healer));
        var delta = new ItemBonus(next.Attack - Bonus.Attack, next.Defense - Bonus.Defense,
                                  next.ResistDebuff - Bonus.ResistDebuff, next.HealerAttack - Bonus.HealerAttack);
        Bonus = next;
        return delta;
    }

    public int CardValue(MemberKey owner)
    {
        int bonus = owner switch
        {
            MemberKey.Warrior => Bonus.Defense,
            MemberKey.Healer => Bonus.Attack + Bonus.HealerAttack,
            _ => Bonus.Attack,
        };
        return this[owner].Attack + bonus;
    }
}
