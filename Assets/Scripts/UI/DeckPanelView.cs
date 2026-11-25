using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeckPanelView : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Button okButton;

    private IReadOnlyList<CardData> cards;

    void OnEnable()
    {
        ScrollToTop();
    }
    void Start()
    {
        CreateCards();
        ScrollToTop();
        okButton.onClick.AddListener(Close);
    }
    void Update()
    {
        scrollRect.verticalNormalizedPosition += Input.mouseScrollDelta.y * 0.1f;
    }

    public void Initialize(IReadOnlyList<CardData> cards)
    {
        this.cards = cards;
    }

    private void CreateCards()
    {
        foreach (var cardData in cards)
        {
            var cardUI = Instantiate(cardPrefab, content).GetComponent<CardWidget>();
            cardUI.SetCardData(cardData, null);
            cardUI.Exhibit();
        }
    }

    private void ScrollToTop()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
        scrollRect.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
