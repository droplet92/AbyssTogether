using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using DG.Tweening;
using UnityEngine;

namespace AbyssTogether.View
{
    public class HandView : MonoBehaviour
    {
        [SerializeField] private GameObject cardPrefab;
        [SerializeField] private RectTransform deckTransform;
        [SerializeField] private RectTransform grave;

        public event Action<int, IDropTarget> CardDropped;

        public void Initialize(Func<TargetKey, IDropTarget, bool> canDrop, Action<TargetKey, IDropTarget, bool> highlight)
        {
            this.canDrop = canDrop;
            this.highlight = highlight;
        }

        public void AddCard(int cardId, CardData data, int value, bool blocked, bool frozen)
        {
            var card = CreateCard(cardId, data, value, blocked);
            DealToHand(card, frozen);
        }

        public void ShowValues(Func<MemberKey, int> valueOf)
        {
            foreach (var card in GetComponentsInChildren<CardWidget>())
                card.ShowValue(valueOf(card.CardData.owner));
        }

        public void Discard(int cardId)
        {
            var card = GetComponentsInChildren<CardWidget>().First(widget => widget.CardId == cardId);
            card.SetDisplayOnly();
            var cardRect = card.GetComponent<RectTransform>();

            handCards.Remove(cardRect);
            ArrangeHand();

            DOTween.Sequence()
                .Join(cardRect.DOScale(0.5f, 0.1f))
                .Join(cardRect.DOLocalMove(grave.localPosition, 0.1f))
                .SetEase(Ease.OutQuad)
                .OnComplete(() => Destroy(cardRect.gameObject));
        }

        public void Return(int cardId)
            => GetComponentsInChildren<CardWidget>().First(widget => widget.CardId == cardId).ReturnToHand();

        public IEnumerator DiscardAll()
        {
            foreach (var card in handCards)
                card.GetComponent<CardWidget>().SetDisplayOnly();

            foreach (var card in handCards)
            {
                var discardTween = DOTween.Sequence()
                    .Join(card.DOScale(0.5f, 0.1f))
                    .Join(card.DOLocalMove(grave.localPosition, 0.1f))
                    .SetEase(Ease.OutQuad);
                yield return discardTween.WaitForCompletion();

                Destroy(card.gameObject);
                yield return new WaitForSeconds(0.1f);
            }
            handCards.Clear();
        }

        private readonly List<RectTransform> handCards = new List<RectTransform>();
        private Func<TargetKey, IDropTarget, bool> canDrop;
        private Action<TargetKey, IDropTarget, bool> highlight;

        private CardWidget CreateCard(int cardId, CardData data, int value, bool blocked)
        {
            var card = Instantiate(cardPrefab, transform).GetComponent<CardWidget>();
            card.transform.localScale = Vector3.one / 2;
            card.transform.position = deckTransform.position;

            card.SetCardData(data, value);
            card.EnableDrop(cardId, canDrop, highlight, target => CardDropped?.Invoke(cardId, target));
            if (blocked)
                card.Disable();

            return card;
        }

        // Moves a new card from the deck into the hand; it joins the hand layout when it arrives.
        private void DealToHand(CardWidget card, bool frozen)
        {
            var cardRect = card.GetComponent<RectTransform>();
            DOTween.Sequence()
                .Join(card.transform.DOScale(1f, 0.5f))
                .Join(card.transform.DOMove(transform.position, 0.5f))
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    if (frozen)
                        card.Freeze();

                    handCards.Add(cardRect);
                    ArrangeHand();
                });
        }

        private void ArrangeHand()
        {
            const float angleStep = 15f;
            const float radius = 1000f;
            var startAngle = -180f + angleStep * (handCards.Count - 1) / 2;

            for (var i = 0; i < handCards.Count; i++)
            {
                var angle = startAngle - angleStep * i;
                var radians = angle * Mathf.Deg2Rad;
                var anchoredPosition = new Vector2(radius * Mathf.Sin(radians), -radius - radius * Mathf.Cos(radians));
                var localRotation = new Vector3(0, 0, angle + 180f);

                handCards[i].GetComponent<CardWidget>().MoveToHandSlot(transform.position, anchoredPosition, localRotation);
            }
        }
    }
}
