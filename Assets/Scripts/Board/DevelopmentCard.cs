public class DevelopmentCard
{
    public DevelopmentCardType Type { get; }

    public int PurchasedTurn { get; }

    public DevelopmentCard(
        DevelopmentCardType type,
        int purchasedTurn)
    {
        Type = type;
        PurchasedTurn = purchasedTurn;
    }

    public bool CanBePlayed(int currentTurn)
    {
        return PurchasedTurn < currentTurn;
    }
}