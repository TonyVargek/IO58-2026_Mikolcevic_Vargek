using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class TradePanelUI : MonoBehaviour
{
    [Header("Offer")]
    [SerializeField] private TMP_Text offerWoodText;
    [SerializeField] private TMP_Text offerBrickText;
    [SerializeField] private TMP_Text offerSheepText;
    [SerializeField] private TMP_Text offerWheatText;
    [SerializeField] private TMP_Text offerOreText;

    [Header("Request")]
    [SerializeField] private TMP_Text requestWoodText;
    [SerializeField] private TMP_Text requestBrickText;
    [SerializeField] private TMP_Text requestSheepText;
    [SerializeField] private TMP_Text requestWheatText;
    [SerializeField] private TMP_Text requestOreText;

    private int offerWood;
    private int offerBrick;
    private int offerSheep;
    private int offerWheat;
    private int offerOre;

    private int requestWood;
    private int requestBrick;
    private int requestSheep;
    private int requestWheat;
    private int requestOre;

    private void OnEnable()
    {
        ResetOffer();
    }

    public void ResetOffer()
    {
        offerWood = 0;
        offerBrick = 0;
        offerSheep = 0;
        offerWheat = 0;
        offerOre = 0;

        requestWood = 0;
        requestBrick = 0;
        requestSheep = 0;
        requestWheat = 0;
        requestOre = 0;

        Refresh();
    }

    private void Refresh()
    {
        offerWoodText.text = offerWood.ToString();
        offerBrickText.text = offerBrick.ToString();
        offerSheepText.text = offerSheep.ToString();
        offerWheatText.text = offerWheat.ToString();
        offerOreText.text = offerOre.ToString();

        requestWoodText.text = requestWood.ToString();
        requestBrickText.text = requestBrick.ToString();
        requestSheepText.text = requestSheep.ToString();
        requestWheatText.text = requestWheat.ToString();
        requestOreText.text = requestOre.ToString();
    }

    public void SendOffer()
    {
        bool offeringSomething =
            offerWood > 0 ||
            offerBrick > 0 ||
            offerSheep > 0 ||
            offerWheat > 0 ||
            offerOre > 0;

        bool requestingSomething =
            requestWood > 0 ||
            requestBrick > 0 ||
            requestSheep > 0 ||
            requestWheat > 0 ||
            requestOre > 0;

        if (!offeringSomething)
        {
            Debug.Log("You must offer at least one resource.");
            return;
        }

        if (!requestingSomething)
        {
            Debug.Log("You must request at least one resource.");
            return;
        }


        Debug.Log("Trade offer is valid!");

        Dictionary<ResourceType, int> offeredResources = new()
        {
            { ResourceType.Wood, offerWood },
            { ResourceType.Brick, offerBrick },
            { ResourceType.Sheep, offerSheep },
            { ResourceType.Wheat, offerWheat },
            { ResourceType.Ore, offerOre }
        };


        Dictionary<ResourceType, int> requestedResources = new()
        {
            { ResourceType.Wood, requestWood },
            { ResourceType.Brick, requestBrick },
            { ResourceType.Sheep, requestSheep },
            { ResourceType.Wheat, requestWheat },
            { ResourceType.Ore, requestOre }
        };

        TradeOffer offer = new TradeOffer(
            GameManager.Instance.CurrentPlayer,
            offeredResources,
            requestedResources);
        
        
        GameManager.Instance.SetTradeOffer(offer);
        gameObject.SetActive(false);
    }








    public void AddOfferWood()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        if (offerWood < player.Resources[ResourceType.Wood])
            offerWood++;

        Refresh();
    }

    public void RemoveOfferWood()
    {
        if (offerWood > 0)
            offerWood--;

        Refresh();
    }

    public void AddOfferBrick()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        if (offerBrick < player.Resources[ResourceType.Brick])
            offerBrick++;

        Refresh();
    }

    public void RemoveOfferBrick()
    {
        if (offerBrick > 0)
            offerBrick--;

        Refresh();
    }

    public void AddOfferSheep()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        if (offerSheep < player.Resources[ResourceType.Sheep])
            offerSheep++;

        Refresh();
    }

    public void RemoveOfferSheep()
    {
        if (offerSheep > 0)
            offerSheep--;

        Refresh();
    }

    public void AddOfferWheat()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        if (offerWheat < player.Resources[ResourceType.Wheat])
            offerWheat++;

        Refresh();
    }

    public void RemoveOfferWheat()
    {
        if (offerWheat > 0)
            offerWheat--;

        Refresh();
    }

    public void AddOfferOre()
    {
        Player player = GameManager.Instance.CurrentPlayer;

        if (offerOre < player.Resources[ResourceType.Ore])
            offerOre++;

        Refresh();
    }

    public void RemoveOfferOre()
    {
        if (offerOre > 0)
            offerOre--;

        Refresh();
    }

    public void AddRequestWood()
    {
        requestWood++;
        Refresh();
    }

    public void RemoveRequestWood()
    {
        if (requestWood > 0)
            requestWood--;

        Refresh();
    }

    public void AddRequestBrick()
    {
        requestBrick++;
        Refresh();
    }

    public void RemoveRequestBrick()
    {
        if (requestBrick > 0)
            requestBrick--;

        Refresh();
    }

    public void AddRequestSheep()
    {
        requestSheep++;
        Refresh();
    }

    public void RemoveRequestSheep()
    {
        if (requestSheep > 0)
            requestSheep--;

        Refresh();
    }

    public void AddRequestWheat()
    {
        requestWheat++;
        Refresh();
    }

    public void RemoveRequestWheat()
    {
        if (requestWheat > 0)
            requestWheat--;

        Refresh();
    }

    public void AddRequestOre()
    {
        requestOre++;
        Refresh();
    }

    public void RemoveRequestOre()
    {
        if (requestOre > 0)
            requestOre--;

        Refresh();
    }
}