using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.Localization;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "NewCard", menuName = "Card System/Card")]
    public class CardData : ScriptableObject, ITableEntry<string>
    {
        public string Id => name;

        public Sprite cardFrame;
        public Sprite cardImage;
        public Sprite cardContentFrame;
        public string cardName;
        public LocalizedString description;
        public string targetType;
        public MemberKey owner;

        [Tooltip("Value shown when the card is not held by a party member, such as in the deck view.")]
        public int baseValue;

        public CardEffectKey Effect => KeyParser.Parse<CardEffectKey>(cardName);
        public TargetKey Target => KeyParser.Parse<TargetKey>(targetType);
    }
}
