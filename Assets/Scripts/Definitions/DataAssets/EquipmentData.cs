using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.Localization;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "NewEquipment", menuName = "Equipment System/Equipment")]
    public class EquipmentData : ScriptableObject, ITableEntry<string>
    {
        public string Id => name;

        public LocalizedString equipmentName;
        public Sprite equipmentImage;
        public LocalizedString description;
        public MemberKey owner;
    }
}
