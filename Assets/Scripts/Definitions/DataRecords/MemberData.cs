using System;
using AbyssTogether.Keys;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class MemberData : ITableEntry<MemberKey>
    {
        public MemberKey key;
        public int maxHealth;
        public int attack;
        public int defense;

        public MemberKey Id => key;
    }
}
