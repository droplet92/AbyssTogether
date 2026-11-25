using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Transform statusBar;
    [SerializeField] private Image portrait;
    [SerializeField] private Image marker;
    [SerializeField] private Image image;
    [SerializeField] private GameObject tooltipPrefab;
    [SerializeField] private string itemName;

    public string ItemName => itemName;

    private EquipmentData item;
    private Func<bool> isOwnerDown;
    private bool isActive = false;

    public void Initialize(bool isPlayerOwner, Func<bool> isOwnerDown)
    {
        this.isOwnerDown = isOwnerDown;
        if (isPlayerOwner)
            marker.gameObject.SetActive(true);
    }
    void Update()
    {
        if (isOwnerDown != null && isOwnerDown())
        {
            isActive = false;
            TooltipDisplay.Hide(this, tooltipPrefab);

            DisableColor();
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isActive) return;
        TooltipDisplay.ShowItem(this, tooltipPrefab, statusBar, transform.localPosition + new Vector3(150f, 0f), item.equipmentName, item.description);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isActive) return;
        TooltipDisplay.Hide(this, tooltipPrefab);
    }

    public void Show(EquipmentData item)
    {
        this.item = item;
        isActive = true;
        image.gameObject.SetActive(true);
    }

    private void DisableColor()
    {
        image.color = ColorService.Get(ColorKey.StateInactive);
        portrait.color = ColorService.Get(ColorKey.StateInactive);
    }
}
