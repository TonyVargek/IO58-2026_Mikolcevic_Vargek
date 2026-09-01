using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TradeOfferPanelUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text offerTitleText;

    [SerializeField]
    private TMP_Text offeredText;

    [SerializeField]
    private TMP_Text requestedText;

    [SerializeField]
    private Transform playerOffersContainer;

    [SerializeField]
    private PlayerOfferUI playerOfferPrefab;

    [SerializeField]
    private Button declineButton;



    private void Awake()
    {
        declineButton.onClick.AddListener(OnDeclineClicked);
    }

    private void OnDeclineClicked()
    {
        GameManager.Instance.DeclineTradeOffer();
    }
    public void ShowOffer(TradeOffer offer)
    {
        Debug.Log("TradeOfferPanelUI.ShowOffer() was called.");

        gameObject.SetActive(true);

        offerTitleText.text =
            $"{offer.Sender.Name}'s Trade Offer";

        offeredText.text =
            "Offers:\n" +
            FormatResources(offer.OfferedResources);

        requestedText.text =
            "Wants:\n" +
            FormatResources(offer.RequestedResources);

        ClearPlayerOffers();

        foreach (Player player in GameManager.Instance.Players)
        {
            if (player == offer.Sender)
                continue;

            PlayerOfferUI playerOffer =
                Instantiate(
                    playerOfferPrefab,
                    playerOffersContainer);

            playerOffer.Setup(player);
        }
    }

    private string FormatResources(
        System.Collections.Generic.Dictionary<ResourceType, int> resources)
    {
        string result = "";

        foreach (var pair in resources)
        {
            if (pair.Value > 0)
            {
                result += $"{pair.Value} {pair.Key}\n";
            }
        }

        return result;
    }

    private void ClearPlayerOffers()
    {
        foreach (Transform child in playerOffersContainer)
        {
            Destroy(child.gameObject);
        }
    }
}