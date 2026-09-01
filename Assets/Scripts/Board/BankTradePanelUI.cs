using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BankTradePanelUI : MonoBehaviour
{
    [Header("Selected Resources")]
    [SerializeField]
    private TMP_Text giveResourceText;

    [SerializeField]
    private TMP_Text receiveResourceText;

    [Header("Trade Information")]
    [SerializeField]
    private TMP_Text rateText;

    [Header("Trade Button")]
    [SerializeField]
    private Button tradeButton;

    private ResourceType giveResource;
    private ResourceType receiveResource;

    private bool giveSelected;
    private bool receiveSelected;

    private void OnEnable()
    {
        ResetTrade();
    }

    public void SelectGiveWood()
    {
        SelectGive(ResourceType.Wood);
    }

    public void SelectGiveBrick()
    {
        SelectGive(ResourceType.Brick);
    }

    public void SelectGiveSheep()
    {
        SelectGive(ResourceType.Sheep);
    }

    public void SelectGiveWheat()
    {
        SelectGive(ResourceType.Wheat);
    }

    public void SelectGiveOre()
    {
        SelectGive(ResourceType.Ore);
    }

    public void SelectReceiveWood()
    {
        SelectReceive(ResourceType.Wood);
    }

    public void SelectReceiveBrick()
    {
        SelectReceive(ResourceType.Brick);
    }

    public void SelectReceiveSheep()
    {
        SelectReceive(ResourceType.Sheep);
    }

    public void SelectReceiveWheat()
    {
        SelectReceive(ResourceType.Wheat);
    }

    public void SelectReceiveOre()
    {
        SelectReceive(ResourceType.Ore);
    }

    private void SelectGive(ResourceType resource)
    {
        giveResource = resource;
        giveSelected = true;

        Refresh();
    }

    private void SelectReceive(ResourceType resource)
    {
        receiveResource = resource;
        receiveSelected = true;

        Refresh();
    }

    private void Refresh()
    {
        if (giveSelected)
            giveResourceText.text = $"Give: {giveResource}";
        else
            giveResourceText.text = "Give: -";

        if (receiveSelected)
            receiveResourceText.text = $"Receive: {receiveResource}";
        else
            receiveResourceText.text = "Receive: -";

        if (giveSelected)
        {
            Player player = GameManager.Instance.CurrentPlayer;

            int rate = player.GetBankTradeRate(giveResource);

            rateText.text = $"Rate: {rate} : 1";
        }
        else
        {
            rateText.text = "Rate: -";
        }

        UpdateTradeButton();
    }

    private void UpdateTradeButton()
    {
        if (!giveSelected || !receiveSelected)
        {
            tradeButton.interactable = false;
            return;
        }

        if (giveResource == receiveResource)
        {
            tradeButton.interactable = false;
            return;
        }

        Player player = GameManager.Instance.CurrentPlayer;

        if (player == null)
        {
            tradeButton.interactable = false;
            return;
        }

        int rate = player.GetBankTradeRate(giveResource);

        tradeButton.interactable =
            player.CanAfford(giveResource, rate);
    }

    public void ExecuteBankTrade()
    {
        if (!giveSelected || !receiveSelected)
            return;

        if (giveResource == receiveResource)
            return;

        bool success =
            GameManager.Instance.TryBankTrade(
                GameManager.Instance.CurrentPlayer,
                giveResource,
                receiveResource);

        if (success)
        {
            ResetTrade();

            TradingUI tradingUI =
                GetComponentInParent<TradingUI>();

            if (tradingUI != null)
            {
                tradingUI.CloseTrading();
            }
        }
    }

    public void ResetTrade()
    {
        giveSelected = false;
        receiveSelected = false;

        giveResourceText.text = "Give: -";
        receiveResourceText.text = "Receive: -";
        rateText.text = "Rate: -";

        if (tradeButton != null)
            tradeButton.interactable = false;
    }
}