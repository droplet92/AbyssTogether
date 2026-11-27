using System;
using AbyssTogether.Keys;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class MemberData : IKeyed<MemberKey>
    {
        public MemberKey key;
        public int maxHealth;
        public int attack;
        public int defense;

        public MemberKey Key => key;
    }
}
