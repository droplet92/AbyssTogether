using System;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Progress
{
    public class Party
    {
        private const int PotionSlotCount = 3;
        private static readonly int MemberCount = Enum.GetValues(typeof(MemberKey)).Length;

        public static Party Instance { get; private set; }

        public static void Open(SaveService save, ContentService content)
        {
            if (Instance != null) throw new System.InvalidOperationException("Party is already open.");
            Instance = new Party(save, content);
        }

        [Serializable]
        private class DeckJson
        {
            public List<string> cards;
        }

        private readonly SaveService save;
        private readonly ContentService content;

        private Party(SaveService save, ContentService content)
        {
            this.save = save;
            this.content = content;
        }

        // 1 Healer, 2 Magician, 3 Swordsman, 4 Warrior: the reverse of MemberKey.
        public int PlayerCharacter
        {
            get => save.GetInt("PlayerCharacter");
            set => save.SetInt("PlayerCharacter", value);
        }
        public MemberKey PlayerMember => (MemberKey)(MemberCount - PlayerCharacter);

        public int GetHealth(MemberKey member) => save.GetInt($"Hp{member}");
        public int GetHealth(MemberKey member, int defaultValue) => save.GetInt($"Hp{member}", defaultValue);
        public void SetHealth(MemberKey member, int value) => save.SetInt($"Hp{member}", value);
        public int MaxHealth(MemberKey member) => content.FindMember(member).maxHealth;

        public bool HasItem(string item) => save.GetInt($"Item{item}") != 0;
        private void SetItem(string item, bool owned) => save.SetInt($"Item{item}", owned ? 1 : 0);

        public string GetPotion(int slot) => save.GetString($"Potion{slot}");
        public void SetPotion(int slot, string potion) => save.SetString($"Potion{slot}", potion);

        // Returns the slot the potion went into, or 0 when every slot is full and it is thrown away.
        public int AddPotion(string potion)
        {
            for (var slot = 1; slot <= PotionSlotCount; slot++)
            {
                if (GetPotion(slot).Length != 0) continue;
                SetPotion(slot, potion);
                return slot;
            }
            return 0;
        }
        public bool AddItem(string item)
        {
            var owned = HasItem(item);
            SetItem(item, true);
            return owned;
        }

        public List<string> LoadDeck()
        {
            var data = save.GetString("Deck");
            if (data.Length == 0) return ResetDeck();

            if (TryReadDeck(data, out var deck)) return deck;

            Debug.LogError($"Saved deck is broken, starting over with the starting deck: {data}");
            return ResetDeck();
        }

        public List<CardData> DeckCards() => LoadDeck().Select(content.FindCard).ToList();
        public void SaveDeck(List<string> cards)
            => save.SetString("Deck", JsonUtility.ToJson(new DeckJson { cards = cards }));

        public void StartNew()
        {
            save.SetString("Deck", null);

            foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
                SetHealth(member, MaxHealth(member));

            foreach (var item in content.Equipments)
                SetItem(item.name, false);

            for (var slot = 1; slot <= PotionSlotCount; slot++)
                SetPotion(slot, null);
        }

        private List<string> ResetDeck()
        {
            var deck = content.StartingDeck.Select(card => card.name).ToList();
            SaveDeck(deck);
            return deck;
        }

        private static bool TryReadDeck(string data, out List<string> deck)
        {
            try
            {
                deck = JsonUtility.FromJson<DeckJson>(data)?.cards;
            }
            catch (ArgumentException)
            {
                deck = null;
            }
            return deck != null;
        }
    }
}
