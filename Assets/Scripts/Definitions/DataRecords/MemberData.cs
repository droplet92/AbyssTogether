using System;
using AbyssTogether.Keys;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class MemberData : ITableEntry<MemberKey>
    {
        public MemberKey Id => key;

        public MemberKey key;
        public int maxHealth;
        public int attack;
        public int defense;
    }
}
