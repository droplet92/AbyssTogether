using System;
using System.Collections.Generic;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class LevelData
    {
        public List<MonsterData> monsters = new List<MonsterData>();

        public bool IsCamp => monsters.Count == 0;
    }
}
