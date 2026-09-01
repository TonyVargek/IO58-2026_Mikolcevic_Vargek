using System.Collections.Generic;

public class TradeOffer
{
    public Player Sender { get; }

    public Dictionary<ResourceType, int> OfferedResources { get; }
    public Dictionary<ResourceType, int> RequestedResources { get; }

    public TradeOffer(
        Player sender,
        Dictionary<ResourceType, int> offeredResources,
        Dictionary<ResourceType, int> requestedResources)
    {
        Sender = sender;
        OfferedResources = offeredResources;
        RequestedResources = requestedResources;
    }
}