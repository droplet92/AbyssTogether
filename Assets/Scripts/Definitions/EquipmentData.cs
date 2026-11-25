using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "NewEquipment", menuName = "Equipment System/Equipment")]
public class EquipmentData : ScriptableObject, IKeyed<string>
{
    public LocalizedString equipmentName;
    public Sprite equipmentImage;
    public LocalizedString description;
    public MemberKey owner;

    public string Key => name;
}
