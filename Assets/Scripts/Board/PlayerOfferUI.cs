using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerOfferUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text playerNameText;

    [SerializeField]
    private TMP_Text woodText;

    [SerializeField]
    private TMP_Text brickText;

    [SerializeField]
    private TMP_Text sheepText;

    [SerializeField]
    private TMP_Text wheatText;

    [SerializeField]
    private TMP_Text oreText;

    [SerializeField]
    private Button acceptButton;

    private Player player;

    public void Setup(Player player)
    {
        this.player = player;

        playerNameText.text = player.Name;

        woodText.text = $"Wood: {player.Resources[ResourceType.Wood]}";
        brickText.text = $"Brick: {player.Resources[ResourceType.Brick]}";
        sheepText.text = $"Sheep: {player.Resources[ResourceType.Sheep]}";
        wheatText.text = $"Wheat: {player.Resources[ResourceType.Wheat]}";
        oreText.text = $"Ore: {player.Resources[ResourceType.Ore]}";

        acceptButton.onClick.RemoveAllListeners();

        acceptButton.onClick.AddListener(OnAcceptClicked);
    }

    private void OnAcceptClicked()
    {
        GameManager.Instance.TryAcceptTrade(player);
    }
}