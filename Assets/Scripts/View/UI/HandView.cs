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

        private readonly List<RectTransform> handCards = new List<RectTransform>();
        private Func<TargetKey, IDropTarget, bool> canDrop;
        private Action<TargetKey, IDropTarget, bool> highlight;

        public void Initialize(Func<TargetKey, IDropTarget, bool> canDrop, Action<TargetKey, IDropTarget, bool> highlight)
        {
            this.canDrop = canDrop;
            this.highlight = highlight;
        }

        public void AddCard(int cardId, CardData data, int value, bool blocked, bool frozen)
        {
            var cardUI = Instantiate(cardPrefab, transform).GetComponent<CardWidget>();
            cardUI.transform.localScale = Vector3.one / 2;
            cardUI.transform.position = deckTransform.position;

            cardUI.SetCardData(data, value);
            cardUI.EnableDrop(cardId, canDrop, highlight, target => CardDropped?.Invoke(cardId, target));
            if (blocked)
                cardUI.Disable();

            var cardRect = cardUI.GetComponent<RectTransform>();

            DOTween.Sequence()
                .Join(cardUI.transform.DOScale(1f, 0.5f))
                .Join(cardUI.transform.DOMove(transform.position, 0.5f))
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    if (frozen)
                        cardUI.Freeze();

                    handCards.Add(cardRect);
                    ArrangeHand();
                });
        }

        public void ShowValues(Func<MemberKey, int> valueOf)
        {
            foreach (var card in GetComponentsInChildren<CardWidget>())
                card.ShowValue(valueOf(card.CardData.owner));
        }

        public void Discard(int cardId)
        {
            var cardUI = GetComponentsInChildren<CardWidget>().First(c => c.CardId == cardId);
            cardUI.SetDisplayOnly();
            var card = cardUI.GetComponent<RectTransform>();

            handCards.Remove(card);
            ArrangeHand();

            DOTween.Sequence()
                .Join(card.DOScale(0.5f, 0.1f))
                .Join(card.DOLocalMove(grave.localPosition, 0.1f))
                .SetEase(Ease.OutQuad)
                .OnComplete(() => Destroy(card.gameObject));
        }

        public void Return(int cardId)
            => GetComponentsInChildren<CardWidget>().First(c => c.CardId == cardId).ReturnToHand();

        public IEnumerator DiscardAll()
        {
            foreach (var card in handCards)
                card.GetComponent<CardWidget>().SetDisplayOnly();

            foreach (var card in handCards)
            {
                var seq = DOTween.Sequence()
                    .Join(card.DOScale(0.5f, 0.1f))
                    .Join(card.DOLocalMove(grave.localPosition, 0.1f))
                    .SetEase(Ease.OutQuad);
                yield return seq.WaitForCompletion();

                Destroy(card.gameObject);
                yield return new WaitForSeconds(0.1f);
            }
            handCards.Clear();
        }

        private void ArrangeHand()
        {
            const float angleStep = 15f;
            const float radius = 1000f;
            var startAngle = -180f + angleStep * (handCards.Count - 1) / 2;

            for (var i = 0; i < handCards.Count; i++)
            {
                var angle = startAngle - angleStep * i;
                var rad = angle * Mathf.Deg2Rad;
                var anchorPos = new Vector2(radius * Mathf.Sin(rad), -radius - radius * Mathf.Cos(rad));
                var localRotate = new Vector3(0, 0, angle + 180f);

                handCards[i].GetComponent<CardWidget>().MoveToHandSlot(transform.position, anchorPos, localRotate);
            }
        }
    }
}
