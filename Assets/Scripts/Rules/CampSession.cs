using System;
using System.Collections.Generic;
using System.Linq;

namespace AbyssTogether.Rules
{
    public class CampSession
    {
        private const int RestHeal = 6;

        private readonly int[] health;
        private readonly int[] maxHealth;
        private readonly List<string> deck;

        public IReadOnlyList<int> Health => health;
        public IReadOnlyList<string> Deck => deck;

        public CampSession(IReadOnlyList<int> health, IReadOnlyList<int> maxHealth, IEnumerable<string> deck)
        {
            this.health = health.ToArray();
            this.maxHealth = maxHealth.ToArray();
            this.deck = deck.ToList();
        }

        public void Rest()
        {
            for (var i = 0; i < health.Length; i++)
            {
                if (health[i] <= 0)
                    continue;

                health[i] = Math.Min(health[i] + RestHeal, maxHealth[i]);
            }
        }

        public void ReplaceWithCopy(int removeIndex, int copyIndex) => deck[removeIndex] = deck[copyIndex];
    }
}
