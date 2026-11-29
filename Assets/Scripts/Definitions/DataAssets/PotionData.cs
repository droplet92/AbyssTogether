using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.Localization;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "NewPotion", menuName = "Potion System/Potion")]
    public class PotionData : ScriptableObject, ITableEntry<string>
    {
        public LocalizedString potionName;
        public Sprite potionImage;
        public LocalizedString description;
        public string targetType;

        public string Id => name;
        public PotionEffectKey Effect => KeyParser.Parse<PotionEffectKey>(name);
        public TargetKey Target => KeyParser.Parse<TargetKey>(targetType);
    }
}
