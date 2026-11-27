using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.Localization;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "NewPotion", menuName = "Potion System/Potion")]
    public class PotionData : ScriptableObject, IKeyed<string>
    {
        public LocalizedString potionName;
        public Sprite potionImage;
        public LocalizedString description;
        public string targetType;

        public string Key => name;
        public EffectKey Effect => KeyParser.Parse<EffectKey>(name);
        public TargetKey Target => KeyParser.Parse<TargetKey>(targetType);
    }
}
