using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text currentPlayerText;
    [SerializeField]
    private TMP_Text diceText;

    [SerializeField]
    private UnityEngine.UI.Button endTurnButton;

    [SerializeField]
    private UnityEngine.UI.Button rollDiceButton;

    [SerializeField]
    private TMP_Text resourcesText;

    [SerializeField]
    private TMP_Text victoryPointsText;

    [SerializeField]
    private GameObject victimSelectionPanel;

    [SerializeField]
    private Transform victimButtonContainer;

    [SerializeField]
    private Button victimButtonPrefab;  

    [SerializeField]
    private GameObject winnerPanel;

    [SerializeField]
    private TMP_Text winnerText;

    [SerializeField]
    private UnityEngine.UI.Button replayButton;

    [SerializeField]
    private Button tradeButton;

    [SerializeField]
    private GameObject tradePanel;

    [SerializeField]
    private TradeOfferPanelUI tradeOfferPanelUI;

    [SerializeField]
    private Button buyDevelopmentCardButton;

    [SerializeField]
    private GameObject developmentCardPanel;

    [SerializeField]
    private Transform developmentCardContainer;

    [SerializeField]
    private DevelopmentCardUI developmentCardPrefab;

    [SerializeField]
    private YearOfPlentyPanelUI yearOfPlentyPanelUI;

    [SerializeField]
    private MonopolyPanelUI monopolyPanelUI;


    public void Refresh()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        resourcesText.text =
            $"Wood: {player.Resources[ResourceType.Wood]}\n" +
            $"Brick: {player.Resources[ResourceType.Brick]}\n" +
            $"Sheep: {player.Resources[ResourceType.Sheep]}\n" +
            $"Wheat: {player.Resources[ResourceType.Wheat]}\n" +
            $"Ore: {player.Resources[ResourceType.Ore]}";

        victoryPointsText.text =
            $"Victory Points: {player.VictoryPoints}";

        currentPlayerText.text = $"{player.Name} ({player.PlayerColor})";

        currentPlayerText.color = player.UnityColor;

        if (DiceManager.Instance == null) 
        {
            diceText.text = "Last Roll: -";
        }
        else if (!DiceManager.Instance.HasRolledThisTurn)
        {
            diceText.text = "Last Roll: -";
        }
        else
        {
            diceText.text = $"Last Roll: {DiceManager.Instance.LastRoll}";
        }

        endTurnButton.interactable = GameManager.Instance.CurrentState == TurnState.Building;
        rollDiceButton.interactable = GameManager.Instance.CurrentState == TurnState.WaitingForRoll;
        tradeButton.interactable =
            GameManager.Instance.CurrentState == TurnState.Building;

        buyDevelopmentCardButton.interactable =
            GameManager.Instance.CurrentState == TurnState.Building &&
            player.CanAffordDevelopmentCard() &&
            GameManager.Instance.HasDevelopmentCards;
        
        RefreshDevelopmentCards();
    }

    public void ShowVictimSelection(List<Player> victims)
    {
        victimSelectionPanel.SetActive(true);

        foreach (Transform child in victimButtonContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (Player victim in victims)
        {
            Button button = Instantiate(
                victimButtonPrefab,
                victimButtonContainer);

            TMP_Text text = button.GetComponentInChildren<TMP_Text>();

            if (text != null)
                text.text = victim.Name;

            button.onClick.AddListener(() =>
            {
                SelectVictim(victim);
            });
        }
    }

    private void SelectVictim(Player victim)
    {
        victimSelectionPanel.SetActive(false);

        GameManager.Instance.StealResourceFrom(victim);

        GameManager.Instance.BeginBuildingPhase();
    }

    public void ShowWinner(Player player)
    {
        winnerPanel.SetActive(true);

        winnerText.text =
            $"{player.Name} Wins!\n" +
            $"{player.VictoryPoints} Victory Points";

        rollDiceButton.interactable = false;
        endTurnButton.interactable = false;
        replayButton.interactable = true;
        tradeButton.interactable = false;
    }

    public void HideWinner()
    {
        winnerPanel.SetActive(false);
        replayButton.interactable = false;
    }

    public void HideVictimSelection()
    {
        victimSelectionPanel.SetActive(false);
    }

    public void HideTradePanel()
    {
        tradePanel.SetActive(false);

        if (GameManager.Instance.CurrentState == TurnState.Trading)
        {
            GameManager.Instance.BeginBuildingPhase();
        }
    }

    public void TradeButtonClicked()
    {
        GameManager.Instance.BeginTrading();

        tradePanel.SetActive(true);

        TradingUI tradingUI =
            tradePanel.GetComponent<TradingUI>();

        tradingUI.ShowTradeTypeSelection();
    }

    public void ShowTradeOffer(TradeOffer offer)
    {
        Debug.Log("GameUI.ShowTradeOffer() was called.");

        if (tradeOfferPanelUI == null)
        {
            Debug.LogError("TradeOfferPanelUI reference is NULL!");
            return;
        }

        Debug.Log("TradeOfferPanelUI reference exists.");

        tradeOfferPanelUI.ShowOffer(offer);
    }

    public void HideTradeOffer()
    {
        tradeOfferPanelUI.gameObject.SetActive(false);
    }

    public void BuyDevelopmentCardClicked()
    {
        GameManager.Instance.BuyDevelopmentCard();
    }

    private void RefreshDevelopmentCards()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        foreach (Transform child in developmentCardContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (DevelopmentCard card in player.DevelopmentCards)
        {
            DevelopmentCardUI cardUI =
                Instantiate(
                    developmentCardPrefab,
                    developmentCardContainer);

            cardUI.Setup(card);
        }
    }

    public void ShowYearOfPlenty()
    {
        yearOfPlentyPanelUI.Show();
    }

    public void HideYearOfPlenty()
    {
        yearOfPlentyPanelUI.Hide();
    }

    public void ShowMonopoly()
    {
        monopolyPanelUI.Show();
    }

    public void HideMonopoly()
    {
        monopolyPanelUI.Hide();
    }
}