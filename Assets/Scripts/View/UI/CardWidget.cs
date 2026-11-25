using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat;
using System;

public class CardWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image cardFrame;
    [SerializeField] private Image cardImage;
    [SerializeField] private Image cardContentFrame;
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private TextMeshProUGUI cardNameShadowText;
    [SerializeField] private TextMeshProUGUI cardDescriptionText;
    [SerializeField] private Image O;
    [SerializeField] private Image X;

    public CardData CardData { get; private set; }
    public int CardId { get; private set; }

    private int? value;
    private LocalizedString localizedDescription;
    private string targetType;
    private Canvas canvas;
    private Func<string, IDropTarget, bool> canDrop;
    private Action<string, IDropTarget, bool> highlight;
    private Action<IDropTarget> dropped;
    private RectTransform rectTransform;
    private Vector3 originPos;
    private Vector2 originAnchorPos;
    private Vector3 originLocalRotation;
    private int originSiblingIndex;
    private IDropTarget hoveredTarget;
    private bool isFreeze = false;
    private bool uiOnly = false;
    private bool isInHand = false;
    private bool isHovered = false;
    private bool isDragging = false;

    void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();
    }
    void OnDestroy()
    {
        localizedDescription.StringChanged -= OnStringChanged;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.dragging || uiOnly || !isInHand) return;

        isHovered = true;
        originSiblingIndex = transform.GetSiblingIndex();
        transform.SetAsLastSibling();

        DOTween.Sequence()
            .Join(rectTransform.DOScale(2f, 0.2f))
            .Join(rectTransform.DOLocalMoveY(360f, 0.2f))
            .Join(rectTransform.DOLocalRotate(Vector3.zero, 0.2f));
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.dragging || uiOnly || !isHovered) return;

        isHovered = false;
        transform.SetSiblingIndex(originSiblingIndex);
        
        DOTween.Sequence()
            .Join(rectTransform.DOScale(1f, 0.2f))
            .Join(rectTransform.DOMove(originPos, 0.2f))
            .Join(rectTransform.DOAnchorPos(originAnchorPos, 0.2f))
            .Join(rectTransform.DOLocalRotate(originLocalRotation, 0.2f));
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isFreeze || !isInHand) return;

        isDragging = true;
        DOTween.Sequence()
            .Join(rectTransform.DOScale(0.5f, 0.2f))
            .Join(rectTransform.DOMove(eventData.position, 0))
            .Join(rectTransform.DOLocalRotate(new Vector3(0, 0, 30f), 0.2f));
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (isFreeze || !isDragging) return;
            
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
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        isDragging = false;
        if (isFreeze)
        {
            if (hoveredTarget != null)
                highlight(targetType, hoveredTarget, false);

            hoveredTarget = null;
            return;
        }
            
        if (canDrop(targetType, hoveredTarget))
        {
            var target = hoveredTarget;
            highlight(targetType, target, false);
            hoveredTarget = null;
            dropped(target);
        }
        else
        {
            ReturnToHand();
        }
    }
    public void ReturnToHand()
    {
        transform.SetSiblingIndex(originSiblingIndex);

        DOTween.Sequence()
            .Join(rectTransform.DOScale(1f, 0.1f))
            .Join(rectTransform.DOMove(originPos, 0.1f))
            .Join(rectTransform.DOAnchorPos(originAnchorPos, 0.1f))
            .Join(rectTransform.DOLocalRotate(originLocalRotation, 0.1f))
            .SetEase(Ease.OutQuad)
            .OnComplete(() => LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform.parent));
    }
    public void SetDropTarget(int cardId, Func<string, IDropTarget, bool> canDrop, Action<string, IDropTarget, bool> highlight, Action<IDropTarget> dropped)
    {
        CardId = cardId;
        this.canDrop = canDrop;
        this.highlight = highlight;
        this.dropped = dropped;
    }
    public void ShowValue(int value)
    {
        this.value = value;
        localizedDescription.RefreshString();
    }
    public void SetCardData(CardData data, int? value)
    {
        CardData = data;
        this.value = value;
        cardFrame.sprite = data.cardFrame;
        cardImage.sprite = data.cardImage;
        cardContentFrame.sprite = data.cardContentFrame;
        cardNameText.text = data.cardName;
        cardNameShadowText.text = data.cardName;
        targetType = data.targetType;

        localizedDescription = data.description;
        localizedDescription.StringChanged += OnStringChanged;
        localizedDescription.RefreshString();
    }
    public void MoveToHandSlot(Vector3 parentPos, Vector2 anchorPos, Vector3 localRotation)
    {
        originPos = parentPos;
        originAnchorPos = anchorPos;
        originLocalRotation = localRotation;
        isInHand = true;

        if (isHovered || isDragging) return;

        DOTween.Sequence()
            .Join(rectTransform.DOAnchorPos(anchorPos, 0.3f))
            .Join(rectTransform.DOLocalRotate(localRotation, 0.3f))
            .SetEase(Ease.InQuad);
    }
    public void Freeze()
    {
        isFreeze = true;
        cardFrame.color = ColorService.Get(ColorKey.StateBlocked);
    }
    public void Exhibit()
    {
        isFreeze = true;
        uiOnly = true;
    }
    public void Disable()
    {
        Exhibit();
        cardFrame.color = ColorService.Get(ColorKey.StateBlocked);
    }
    public void AddTeamTalkEvent(Action selectCard)
    {
        var eventTrigger = gameObject.AddComponent<EventTrigger>();
        var scale = transform.localScale;

        AddTrigger(eventTrigger, EventTriggerType.PointerEnter, () =>
        {
            transform.DOScale(scale * 1.06f, 0.1f);
            InterfaceSound.Play(SoundKey.Focus);
        });
        AddTrigger(eventTrigger, EventTriggerType.PointerExit, () => transform.DOScale(scale, 0.1f));
        AddTrigger(eventTrigger, EventTriggerType.PointerClick, () =>
        {
            InterfaceSound.Play(SoundKey.Click);
            selectCard();
        });
    }
    public void SetOX(bool isO, bool activate)
    {
        if (isO) O.gameObject.SetActive(activate);
        else X.gameObject.SetActive(activate);
    }

    private static void AddTrigger(EventTrigger eventTrigger, EventTriggerType type, Action action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        eventTrigger.triggers.Add(entry);
    }
    private void OnStringChanged(string value)
    {
        cardDescriptionText.text = value.FormatSmart(GetCardValue());
    }
    private int GetCardValue()
    {
        return value ?? CardData.baseValue;
    }
}
