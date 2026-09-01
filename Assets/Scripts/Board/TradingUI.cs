using UnityEngine;

public class TradingUI : MonoBehaviour
{
    [SerializeField]
    private GameObject tradeTypeSelection;

    [SerializeField]
    private GameObject playerTradePanel;

    [SerializeField]
    private GameObject bankTradePanel;

    private void Awake()
    {
        ShowTradeTypeSelection();
    }

    public void ShowTradeTypeSelection()
    {
        tradeTypeSelection.SetActive(true);
        playerTradePanel.SetActive(false);
        bankTradePanel.SetActive(false);
    }

    public void ShowPlayerTrade()
    {
        tradeTypeSelection.SetActive(false);
        playerTradePanel.SetActive(true);
        bankTradePanel.SetActive(false);
    }

    public void ShowBankTrade()
    {
        tradeTypeSelection.SetActive(false);
        playerTradePanel.SetActive(false);
        bankTradePanel.SetActive(true);
    }

    public void CloseTrading()
    {
        gameObject.SetActive(false);

        if (GameManager.Instance.CurrentState == TurnState.Trading)
        {
            GameManager.Instance.BeginBuildingPhase();
        }
    }
}