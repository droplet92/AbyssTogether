using System;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class PotionSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform statusBar;
        [SerializeField] private Image image;
        [SerializeField] private GameObject tooltipPrefab;
        [SerializeField] private int slotCount;
        [SerializeField] private bool isDraggable;

        public int Slot => slotCount;
        public string PotionName => potionName;
        public string TargetType => targetType;
        public event Action<int> Used;
        public event Action<PotionSlotWidget, IDropTarget> Dropped;

        private PotionData potion;
        private Canvas canvas;
        private Func<string, IDropTarget, bool> canDrop;
        private Action<string, IDropTarget, bool> highlight;
        private RectTransform rectTransform;
        private Vector3 originPosition;
        private Quaternion originLocalRotation;
        private IDropTarget hoveredTarget;
        private bool isActive = false;
        private string potionName;
        private string targetType;

        public void Initialize()
        {
            canvas = GetComponentInParent<Canvas>();
            rectTransform = GetComponent<RectTransform>();

            originPosition = transform.position;
            originLocalRotation = transform.localRotation;
        }
        public void EnableDrop(Func<string, IDropTarget, bool> canDrop, Action<string, IDropTarget, bool> highlight)
        {
            this.canDrop = canDrop;
            this.highlight = highlight;
        }
        public void OnPointerEnter(PointerEventData eventData) => ShowTooltip(eventData);
        public void OnPointerExit(PointerEventData eventData) => HideTooltip(eventData);
        public void OnBeginDrag(PointerEventData eventData) => PickUp(eventData);
        public void OnDrag(PointerEventData eventData) => FollowPointer(eventData);
        public void OnEndDrag(PointerEventData eventData) => Drop();

        private void ShowTooltip(PointerEventData eventData)
        {
            if (!isActive || eventData.dragging) return;
            TooltipDisplay.ShowItem(this, tooltipPrefab, statusBar, transform.parent.localPosition, potion.potionName, potion.description);

            if (isDraggable)
                transform.DOScale(1.15f, 0.1f);
        }
        private void HideTooltip(PointerEventData eventData)
        {
            if (!isActive || eventData.dragging) return;
            TooltipDisplay.Hide(this, tooltipPrefab);

            if (isDraggable)
                transform.DOScale(1f, 0.1f);
        }
        private void PickUp(PointerEventData eventData)
        {
            if (!isActive || !isDraggable) return;
            TooltipDisplay.Hide(this, tooltipPrefab);

            DOTween.Sequence()
                .Join(transform.DOScale(0.5f, 0.2f))
                .Join(transform.DOMove(eventData.position, 0))
                .Join(transform.DOLocalRotate(new Vector3(0, 0, 30f), 0.2f));
        }
        private void FollowPointer(PointerEventData eventData)
        {
            if (!isActive || !isDraggable) return;

            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

            var target = DropTargetFinder.Find(canvas);
            if (target != hoveredTarget)
            {
                if (hoveredTarget != null)
                    highlight(targetType, hoveredTarget, false);

                hoveredTarget = target;

                if (canDrop(targetType, hoveredTarget))
                    highlight(targetType, hoveredTarget, true);
            }
        }
        private void Drop()
        {
            if (!isActive || !isDraggable) return;

            if (canDrop != null && canDrop(targetType, hoveredTarget))
                UseOn(hoveredTarget);
            else
                ReturnToSlot();
        }

        private void UseOn(IDropTarget target)
        {
            isActive = false;
            image.color = ColorService.Get(ColorKey.TintIcon, 0f);

            Used?.Invoke(slotCount);
            TooltipDisplay.Hide(this, tooltipPrefab);
            highlight(targetType, target, false);
            hoveredTarget = null;
            Dropped?.Invoke(this, target);

            transform.position = originPosition;
            transform.localRotation = originLocalRotation;
            transform.localScale = Vector3.one;
        }

        private void ReturnToSlot()
        {
            DOTween.Sequence()
                .Join(transform.DOScale(1f, 0.1f))
                .Join(transform.DOMove(originPosition, 0.1f))
                .Join(transform.DOLocalRotateQuaternion(originLocalRotation, 0.1f))
                .SetEase(Ease.OutQuad)
                .OnComplete(() => LayoutRebuilder.ForceRebuildLayoutImmediate(statusBar));
        }

        public void Show(PotionData potion)
        {
            if (potion == null) return;

            isActive = true;
            image.color = ColorService.Get(ColorKey.TintIcon);

            this.potion = potion;
            potionName = potion.name;
            targetType = potion.targetType;
            image.sprite = potion.potionImage;
        }
    }
}
