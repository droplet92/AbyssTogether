using System.Collections.Generic;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [CreateAssetMenu(fileName = "CardTable", menuName = "Abyss Together/Card Table")]
    public class CardTable : Table<CardData>
    {
        [SerializeField] private List<CardData> startingDeck;

        public IReadOnlyList<CardData> StartingDeck => startingDeck;
    }
}
