using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DevelopmentCardUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text cardText;

    private DevelopmentCard card;

    [SerializeField]
    private Button cardButton;

    public void Setup(DevelopmentCard card)
    {
        this.card = card;

        cardText.text = FormatCardName(card.Type);

        int currentTurn = GameManager.Instance.CurrentTurnNumber;

        cardButton.interactable =
            card.Type != DevelopmentCardType.VictoryPoint &&
            card.CanBePlayed(currentTurn) &&
            !GameManager.Instance.HasPlayedDevelopmentCard;

        cardButton.onClick.RemoveAllListeners();

        cardButton.onClick.AddListener(OnCardClicked);
    }

    private void OnCardClicked()
    {
        GameManager.Instance.PlayDevelopmentCard(card);
    }

    private string FormatCardName(DevelopmentCardType type)
    {
        switch (type)
        {
            case DevelopmentCardType.Knight:
                return "Knight";

            case DevelopmentCardType.RoadBuilding:
                return "Road Building";

            case DevelopmentCardType.YearOfPlenty:
                return "Year of Plenty";

            case DevelopmentCardType.Monopoly:
                return "Monopoly";

            case DevelopmentCardType.VictoryPoint:
                return "Victory Point";

            default:
                return type.ToString();
        }
    }
}