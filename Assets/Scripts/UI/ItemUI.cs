using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Transform statusBar;
    [SerializeField] private Image portrait;
    [SerializeField] private Image marker;
    [SerializeField] private Image image;
    [SerializeField] private GameObject tooltipPrefab;
    [SerializeField] private string itemName;

    public string ItemName => itemName;

    private Character character;
    private Tooltip tooltip;
    private bool isActive = false;

    public void Initialize(IReadOnlyList<Character> characters)
    {
        var owner = ContentService.Instance.FindEquipment(itemName).owner.ToString();
        character = characters?.FirstOrDefault(c => c.name == owner);

        SetItemData();
        
        bool isPlayerCharacter = name == $"ItemSlot{Party.Instance.PlayerCharacter}";
        if (isPlayerCharacter)
            marker.gameObject.SetActive(true);
    }
    void Update()
    {
        if (IsCharacterDead())
        {
            isActive = false;
            tooltip?.gameObject.SetActive(false);

            DisableColor();
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isActive) return;
        tooltip.gameObject.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isActive) return;
        tooltip.gameObject.SetActive(false);
    }

    private bool IsCharacterDead()
    {
        if (character == null) return Party.Instance.GetHealth(ContentService.Instance.FindEquipment(itemName).owner) <= 0;
        return character.IsDead();
    }
    private void DisableColor()
    {
        image.color = ColorService.Get(ColorKey.StateInactive);
        portrait.color = ColorService.Get(ColorKey.StateInactive);
    }
    public void SetItemData()
    {
        if (!Party.Instance.HasItem(itemName)) return;

        isActive = true;
        image.gameObject.SetActive(true);

        var item = ContentService.Instance.FindEquipment(itemName);
        tooltip = Tooltip.FromPrefab(tooltipPrefab, statusBar, transform.localPosition + new Vector3(150f, 0f));
        tooltip.SetTooltipData(item.equipmentName, item.description);
    }
}
