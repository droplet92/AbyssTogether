using System;
using System.Collections.Generic;

namespace AbyssTogether.Rules
{
    public class Deck<T> where T : class
    {
        // randomRange(min, max) returns an int in [min, max), like UnityEngine.Random.Range.
        public Deck(IEnumerable<T> cards, Func<int, int, int> randomRange)
        {
            this.randomRange = randomRange;
            drawPile.AddRange(cards);
            Shuffle();
        }

        public IReadOnlyList<T> DrawPile => drawPile;
        public IReadOnlyList<T> Used => used;
        public IReadOnlyList<T> Hand => hand;

        // When the draw pile is empty, the used cards are shuffled back in first.
        public T Draw()
        {
            if (drawPile.Count == 0)
            {
                drawPile.AddRange(used);
                Shuffle();
                used.Clear();
            }
            if (drawPile.Count == 0) return null;

            var card = drawPile[0];
            drawPile.RemoveAt(0);
            hand.Add(card);
            return card;
        }

        public void Play(T card)
        {
            if (hand.Remove(card))
                used.Add(card);
        }

        public void DiscardHand()
        {
            used.AddRange(hand);
            hand.Clear();
        }

        public void SetFreeze(int count) => freeze = count;

        // Spends one freeze if any is left; the drawn card is frozen when it succeeds.
        public bool TryConsumeFreeze()
        {
            if (freeze <= 0) return false;

            freeze--;
            return true;
        }

        private readonly Func<int, int, int> randomRange;
        private readonly List<T> drawPile = new List<T>();
        private readonly List<T> used = new List<T>();
        private readonly List<T> hand = new List<T>();
        private int freeze = 0;

        private void Shuffle()
        {
            for (var i = 0; i < drawPile.Count; i++)
            {
                var randomIndex = randomRange(i, drawPile.Count);
                (drawPile[i], drawPile[randomIndex]) = (drawPile[randomIndex], drawPile[i]);
            }
        }
    }
}
