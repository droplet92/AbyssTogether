using System.Collections.Generic;
using AbyssTogether.Definitions;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class DeckPanelView : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private Transform content;
        [SerializeField] private GameObject cardPrefab;
        [SerializeField] private Button okButton;

        void Awake() => okButton.onClick.AddListener(Close);
        void OnEnable() => ScrollToTop();
        void Start() => ShowCards();
        void Update() => ScrollWithMouseWheel();

        public void Initialize(IReadOnlyList<CardData> cards) => this.cards = cards;

        public void Close() => gameObject.SetActive(false);

        private IReadOnlyList<CardData> cards;

        private void ShowCards()
        {
            CreateCards();
            ScrollToTop();
        }

        private void CreateCards()
        {
            foreach (var cardData in cards)
            {
                var card = Instantiate(cardPrefab, content).GetComponent<CardWidget>();
                card.SetCardData(cardData, null);
                card.SetDisplayOnly();
            }
        }

        private void ScrollWithMouseWheel() => scrollRect.verticalNormalizedPosition += Input.mouseScrollDelta.y * 0.1f;

        private void ScrollToTop()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }
}
