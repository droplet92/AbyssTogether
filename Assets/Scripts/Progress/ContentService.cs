using System.Collections.Generic;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Progress
{
    public class ContentService : MonoBehaviour
    {
        public static ContentService Instance { get; private set; }

        [SerializeField] private CardTable cardTable;
        [SerializeField] private EquipmentTable equipmentTable;
        [SerializeField] private PotionTable potionTable;
        [SerializeField] private MonsterTable monsterTable;
        [SerializeField] private LevelTable levelTable;
        [SerializeField] private MemberTable memberTable;
        [SerializeField] private ActionTable actionTable;

        public void Register()
        {
            if (Instance != null) throw new System.InvalidOperationException("ContentService is already registered.");
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public CardData FindCard(string name) => Find(cardTable, name);
        public EquipmentData FindEquipment(string name) => Find(equipmentTable, name);
        public PotionData FindPotion(string name) => Find(potionTable, name);
        public MonsterData FindMonster(string name) => Find(monsterTable, name);
        public MemberData FindMember(MemberKey member) => Find(memberTable, member);
        public ActionData FindAction(string action) => Find(actionTable, action);

        public IReadOnlyList<CardData> StartingDeck => cardTable.StartingDeck;
        public IReadOnlyList<EquipmentData> Equipments => equipmentTable.Items;
        public LevelData FindLevel(int level)
        {
            if (level < 1 || level > LastLevel)
                throw new System.ArgumentOutOfRangeException(nameof(level), level, $"Levels run from 1 to {LastLevel}.");
            return levelTable.Items[level - 1];
        }
        public int LastLevel => levelTable.Items.Count;

        public EquipmentData PickEquipment() => PickRandom(equipmentTable.Items);
        public PotionData PickPotion() => PickRandom(potionTable.Items);

        private static T Find<T, TKey>(Table<T> table, TKey key) where T : IKeyed<TKey>
        {
            foreach (var item in table.Items)
                if (EqualityComparer<TKey>.Default.Equals(item.Key, key)) return item;
            throw new KeyNotFoundException($"{table.name} has no {key}.");
        }
        private static T PickRandom<T>(IReadOnlyList<T> list) => list[Random.Range(0, list.Count)];
    }
}
