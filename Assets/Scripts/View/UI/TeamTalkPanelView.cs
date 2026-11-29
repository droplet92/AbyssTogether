using System;
using System.Collections.Generic;
using AbyssTogether.Definitions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class TeamTalkPanelView : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private Transform content;
        [SerializeField] private GameObject cardPrefab;
        [SerializeField] private TMP_Text label;
        [SerializeField] private LocalizedString removeString;
        [SerializeField] private LocalizedString copyString;
        [SerializeField] private Button okButton;

        void Awake() => ConnectControls();

        void OnEnable() => ShowCards();
        void Update() => ScrollWithMouseWheel();
        void OnDestroy() => copyString.StringChanged -= OnLabelChanged;

        public event Action<int, int> ReplacementChosen;

        public void Show(IReadOnlyList<CardData> cards)
        {
            this.cards = cards;
            gameObject.SetActive(true);
        }

        private IReadOnlyList<CardData> cards;
        private CardWidget selected;
        private bool isRemoveCardPhase = true;
        private int removeIndex = -1;
        private int copyIndex = -1;

        private void ConnectControls()
        {
            removeString.StringChanged += OnLabelChanged;
            removeString.RefreshString();

            okButton.onClick.AddListener(Confirm);
        }

        private void ShowCards()
        {
            CreateCards();
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private void CreateCards()
        {
            for (var i = 0; i < cards.Count; i++)
            {
                var card = Instantiate(cardPrefab, content).GetComponent<CardWidget>();
                card.SetCardData(cards[i], null);
                card.SetDisplayOnly();

                var index = i;
                card.MakeSelectable(() => SelectCard(card, index));
            }
        }

        private void ScrollWithMouseWheel() => scrollRect.verticalNormalizedPosition += Input.mouseScrollDelta.y * 0.1f;

        private void OnLabelChanged(string value) => label.text = value;

        private void SelectCard(CardWidget card, int index)
        {
            if (selected != null)
                selected.SetMarkVisible(isCopyMark: !isRemoveCardPhase, visible: false);

            selected = card;
            selected.SetMarkVisible(isCopyMark: !isRemoveCardPhase, visible: true);

            if (isRemoveCardPhase)
                removeIndex = index;
            else
                copyIndex = index;
        }

        private void Confirm()
        {
            if (isRemoveCardPhase && removeIndex >= 0)
            {
                StartCopyPhase();
            }
            else if (copyIndex >= 0)
            {
                gameObject.SetActive(false);
                ReplacementChosen?.Invoke(removeIndex, copyIndex);
            }
        }

        private void StartCopyPhase()
        {
            selected = null;
            isRemoveCardPhase = false;
            removeString.StringChanged -= OnLabelChanged;
            copyString.StringChanged += OnLabelChanged;
            copyString.RefreshString();
        }
    }
}
