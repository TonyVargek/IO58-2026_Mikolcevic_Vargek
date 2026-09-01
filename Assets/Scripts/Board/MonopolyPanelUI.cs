using UnityEngine;
using UnityEngine.UI;

public class MonopolyPanelUI : MonoBehaviour
{
    [SerializeField]
    private Button woodButton;

    [SerializeField]
    private Button brickButton;

    [SerializeField]
    private Button sheepButton;

    [SerializeField]
    private Button wheatButton;

    [SerializeField]
    private Button oreButton;

    private void Awake()
    {
        woodButton.onClick.AddListener(
            () => SelectResource(ResourceType.Wood));

        brickButton.onClick.AddListener(
            () => SelectResource(ResourceType.Brick));

        sheepButton.onClick.AddListener(
            () => SelectResource(ResourceType.Sheep));

        wheatButton.onClick.AddListener(
            () => SelectResource(ResourceType.Wheat));

        oreButton.onClick.AddListener(
            () => SelectResource(ResourceType.Ore));
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void SelectResource(ResourceType resourceType)
    {
        GameManager.Instance.SelectMonopolyResource(resourceType);
    }
}