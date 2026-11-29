using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "NewMonster", menuName = "Monster System/Monster")]
    public class MonsterData : ScriptableObject, ITableEntry<string>
    {
        public string Id => name;

        public Sprite body;
        public Sprite bodyHightlight;
        public int health;
        public int attack;
        public int defense;
        public List<string> actions;

        public IEnumerable<EnemyActionKey> ActionKeys => actions.Select(KeyParser.Parse<EnemyActionKey>);
    }
}
