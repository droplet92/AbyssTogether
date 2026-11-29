using System;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class ItemSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Transform statusBar;
        [SerializeField] private Image portrait;
        [SerializeField] private Image marker;
        [SerializeField] private Image image;
        [SerializeField] private GameObject tooltipPrefab;
        [SerializeField] private string itemName;

        void Update() => DisableWhenOwnerDown();

        public void OnPointerEnter(PointerEventData eventData) => ShowTooltip();
        public void OnPointerExit(PointerEventData eventData) => HideTooltip();

        public string ItemName => itemName;

        public void Initialize(bool isPlayerOwner, Func<bool> isOwnerDown)
        {
            this.isOwnerDown = isOwnerDown;
            if (isPlayerOwner)
                marker.gameObject.SetActive(true);
        }

        public void Show(EquipmentData item)
        {
            this.item = item;
            isActive = true;
            image.gameObject.SetActive(true);
        }

        private static readonly Vector3 TooltipOffset = new Vector3(150f, 0f);

        private EquipmentData item;
        private Func<bool> isOwnerDown = () => false;
        private bool isActive = false;

        private void DisableWhenOwnerDown()
        {
            if (!isOwnerDown()) return;

            isActive = false;
            TooltipDisplay.Hide(this, tooltipPrefab);
            DisableColor();

            enabled = false;  // A fallen member does not come back within a scene, so the slot stops checking.
        }

        private void ShowTooltip()
        {
            if (!isActive) return;
            TooltipDisplay.ShowItem(this, tooltipPrefab, statusBar, transform.localPosition + TooltipOffset, item.equipmentName, item.description);
        }

        private void HideTooltip()
        {
            if (!isActive) return;
            TooltipDisplay.Hide(this, tooltipPrefab);
        }

        private void DisableColor()
        {
            image.color = ColorService.Get(ColorKey.StateInactive);
            portrait.color = ColorService.Get(ColorKey.StateInactive);
        }
    }
}
