using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeckManager : MonoBehaviour
{

    public List<CardData> CardList { get; } = new List<CardData>();
    public Deck<DeckCard> Deck { get; private set; }

    public void Initialize()
    {
        foreach (var cardName in Party.Instance.LoadDeck())
            CardList.Add(ContentService.Instance.FindCard(cardName));

        Deck = new Deck<DeckCard>(CardList.Select(card => new DeckCard(card)), Random.Range);
    }
}
