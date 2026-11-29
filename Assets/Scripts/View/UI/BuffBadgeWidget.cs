using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class BuffBadgeWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Transform field;
        [SerializeField] private Image attackImage;
        [SerializeField] private Image defenseImage;
        [SerializeField] private GameObject tooltipPrefab;

        public void OnPointerEnter(PointerEventData eventData) => ShowTooltip();
        public void OnPointerExit(PointerEventData eventData) => HideTooltip();

        public void Initialize(Vector3 tooltipOffset)
        {
            tooltipPosition = transform.parent.localPosition + tooltipOffset;
            ApplyChange(0, 0);
        }

        public void ApplyChange(int attackDelta, int defenseDelta)
        {
            attack += attackDelta;
            defense += defenseDelta;

            isActive = attack != 0 || defense != 0;
            if (isActive)
                UpdateIconColor();

            TooltipDisplay.Hide(this, tooltipPrefab);
            attackImage.gameObject.SetActive(attack != 0);
            defenseImage.gameObject.SetActive(defense != 0);
        }

        private Vector3 tooltipPosition;
        private bool isActive = false;
        private int attack = 0;
        private int defense = 0;

        private void ShowTooltip()
        {
            if (!isActive) return;
            TooltipDisplay.ShowBuff(this, tooltipPrefab, field, tooltipPosition, attack, defense);
        }

        private void HideTooltip()
        {
            if (!isActive) return;
            TooltipDisplay.Hide(this, tooltipPrefab);
        }

        private void UpdateIconColor()
        {
            attackImage.color = ColorService.Get(GetBuffColor(attack));
            defenseImage.color = ColorService.Get(GetBuffColor(defense));
        }

        private static ColorKey GetBuffColor(int value)
            => value > 0
                ? ColorKey.StatusBuffUp
                : ColorKey.StatusBuffDown;
    }
}
