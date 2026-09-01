using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public string Name;
    public PlayerColor PlayerColor;

    public Dictionary<ResourceType, int> Resources = new();

    public int VictoryPoints;

    public int RoadsBuilt;
    public int SettlementsBuilt;
    public int CitiesBuilt;
    public int LongestRoadLength;
    public bool HasLongestRoad;

    public bool HasLargestArmy { get; set; }

    public int KnightsPlayed { get; private set; }

    public List<DevelopmentCard> DevelopmentCards { get; } = new();

    public int VictoryPointCards { get; private set; }

    public List<PortType> Ports { get; } = new List<PortType>();


    public Player(string name, PlayerColor color)
    {
        Name = name;
        PlayerColor = color;

        foreach (ResourceType resource in System.Enum.GetValues(typeof(ResourceType)))
        {
            Resources[resource] = 0;
        }
    }

    public Color UnityColor
    {
        get
        {
            return PlayerColor switch
            {
                PlayerColor.Red => Color.red,
                PlayerColor.Blue => Color.blue,
                PlayerColor.White => Color.white,
                PlayerColor.Orange => new Color(1f, 0.5f, 0f),
                _ => Color.magenta
            };
        }
    }

    public void AddResource(ResourceType resource, int amount)
    {
        if (resource == ResourceType.None)
            return;

        Resources[resource] += amount;

        Debug.Log($"{Name} received {amount} {resource}");

        GameManager.Instance.RefreshUI();
    }

    public bool CanAfford(ResourceType resource, int amount)
    {
        return Resources[resource] >= amount;
    }

    public bool SpendResource(ResourceType resource, int amount)
    {
        if (!CanAfford(resource, amount))
            return false;

        Resources[resource] -= amount;
        return true;
    }

    public bool HasAnyResources()
    {
        foreach (int amount in Resources.Values)
        {
            if (amount > 0)
                return true;
        }

        return false;
    }

    public ResourceType TakeRandomResource()
    {
        List<ResourceType> available = new();

        foreach (var pair in Resources)
        {
            if (pair.Value > 0)
                available.Add(pair.Key);
        }

        if (available.Count == 0)
            return ResourceType.None;

        ResourceType resource =
            available[Random.Range(0, available.Count)];

        Resources[resource]--;

        return resource;
    }

    public void AddDevelopmentCard(DevelopmentCard card)
    {
        if (card == null)
            return;

        DevelopmentCards.Add(card);

        if (card.Type == DevelopmentCardType.VictoryPoint)
        {
            VictoryPointCards++;
            VictoryPoints++;
        }

        Debug.Log(
            $"{Name} received development card: {card.Type}");
    }

    public bool RemoveDevelopmentCard(DevelopmentCard card)
    {
        if (card == null)
            return false;

        return DevelopmentCards.Remove(card);
    }

    public bool CanAffordDevelopmentCard()
    {
        return Resources[ResourceType.Sheep] >= 1 &&
                Resources[ResourceType.Wheat] >= 1 &&
                Resources[ResourceType.Ore] >= 1;
    }

    public void PlayedKnight()
    {
        KnightsPlayed++;
    }

    public void AddPort(PortType port)
    {
        if (Ports.Contains(port))
            return;

        Ports.Add(port);

        Debug.Log(
            $"{Name} gained access to port: {port}");
    }

    public bool HasPort(PortType port)
    {
        return Ports.Contains(port);
    }

    public int GetBankTradeRate(ResourceType resource)
    {
        // Specific 2:1 port
        switch (resource)
        {
            case ResourceType.Wood:
                if (HasPort(PortType.Wood2To1))
                    return 2;
                break;

            case ResourceType.Brick:
                if (HasPort(PortType.Brick2To1))
                    return 2;
                break;

            case ResourceType.Sheep:
                if (HasPort(PortType.Sheep2To1))
                    return 2;
                break;

            case ResourceType.Wheat:
                if (HasPort(PortType.Wheat2To1))
                    return 2;
                break;

            case ResourceType.Ore:
                if (HasPort(PortType.Ore2To1))
                    return 2;
                break;
        }

        // Generic 3:1 port
        if (HasPort(PortType.Generic3To1))
            return 3;

        // Normal bank rate
        return 4;
    }
}