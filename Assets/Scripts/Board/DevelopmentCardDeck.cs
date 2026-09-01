using System.Collections.Generic;
using UnityEngine;

public class DevelopmentCardDeck
{
    private List<DevelopmentCardType> cards = new();

    public int RemainingCards => cards.Count;

    public DevelopmentCardDeck()
    {
        CreateDeck();
        Shuffle();
    }

    private void CreateDeck()
    {
        cards.Clear();

        // 14 Knight cards
        for (int i = 0; i < 14; i++)
        {
            cards.Add(
                    DevelopmentCardType.Knight);
        }

        // 5 Victory Point cards
        for (int i = 0; i < 5; i++)
        {
            cards.Add(
                    DevelopmentCardType.VictoryPoint);
        }

        // 2 Road Building cards
        for (int i = 0; i < 2; i++)
        {
            cards.Add(
                    DevelopmentCardType.RoadBuilding);
        }

        // 2 Year of Plenty cards
        for (int i = 0; i < 2; i++)
        {
            cards.Add(
                    DevelopmentCardType.YearOfPlenty);
        }

        // 2 Monopoly cards
        for (int i = 0; i < 2; i++)
        {
            cards.Add(
                    DevelopmentCardType.Monopoly);
        }
    }

    private void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            int random = Random.Range(i, cards.Count);

            (cards[random], cards[i]) = (cards[i], cards[random]);
        }
    }

    public DevelopmentCardType? DrawCard()
    {
        if (cards.Count == 0)
        {
            Debug.Log("Development card deck is empty.");
            return null;
        }

        DevelopmentCardType type = cards[0];

        cards.RemoveAt(0);

        return type;
    }
}