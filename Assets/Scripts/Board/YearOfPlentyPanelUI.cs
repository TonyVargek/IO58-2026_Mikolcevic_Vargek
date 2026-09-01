using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YearOfPlentyPanelUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text remainingText;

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
        Refresh();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Refresh()
    {
        remainingText.text =
            $"Choose {GameManager.Instance.YearOfPlentyResourcesRemaining} resource(s)";
    }

    private void SelectResource(ResourceType resourceType)
    {
        GameManager.Instance.SelectYearOfPlentyResource(resourceType);

        if (GameManager.Instance.CurrentState ==
            TurnState.YearOfPlenty)
        {
            Refresh();
        }
        else
        {
            Hide();
        }
    }
}