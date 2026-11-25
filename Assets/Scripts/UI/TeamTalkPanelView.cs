using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class TeamTalkPanelView : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_Text label;
    [SerializeField] private LocalizedString removeString;
    [SerializeField] private LocalizedString copyString;
    [SerializeField] private Button okButton;

    public event Action<int, int> Swapped;

    private IReadOnlyList<CardData> cards;
    private CardWidget selected;
    private bool isRemoveCardPhase = true;
    private int removeIndex = -1;
    private int copyIndex = -1;

    void Awake()
    {
        removeString.StringChanged += OnLabelChanged;
        removeString.RefreshString();
        
        okButton.onClick.AddListener(Confirm);
    }
    public void Show(IReadOnlyList<CardData> cards)
    {
        this.cards = cards;
        gameObject.SetActive(true);
    }
    void OnEnable()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            var cardUI = Instantiate(cardPrefab, content).GetComponent<CardWidget>();
            cardUI.SetCardData(cards[i], null);
            cardUI.Exhibit();

            int index = i;
            cardUI.AddTeamTalkEvent(() => SelectCard(cardUI, index));
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        scrollRect.verticalNormalizedPosition = 1f;
    }
    void Update()
    {
        scrollRect.verticalNormalizedPosition += Input.mouseScrollDelta.y * 0.1f;
    }
    void OnDestroy()
    {
        copyString.StringChanged -= OnLabelChanged;
    }
    
    private void OnLabelChanged(string value)
    {
        label.text = value;
    }
    private void SelectCard(CardWidget card, int index)
    {
        selected?.SetOX(!isRemoveCardPhase, false);
        selected = card;
        selected.SetOX(!isRemoveCardPhase, true);

        if (isRemoveCardPhase) removeIndex = index;
        else copyIndex = index;
    }
    private void Confirm()
    {
        if (isRemoveCardPhase && removeIndex >= 0)
        {
            UpdatePanelToCopy();
        }
        else if (copyIndex >= 0)
        {
            gameObject.SetActive(false);
            Swapped?.Invoke(removeIndex, copyIndex);
        }
    }
    private void UpdatePanelToCopy()
    {
        selected = null;
        isRemoveCardPhase = false;
        removeString.StringChanged -= OnLabelChanged;
        copyString.StringChanged += OnLabelChanged;
        copyString.RefreshString();
    }
}
