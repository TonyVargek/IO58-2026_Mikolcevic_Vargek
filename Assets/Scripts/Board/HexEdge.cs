using UnityEngine;
using System.Collections;

public class HexEdge : MonoBehaviour
{
    [SerializeField] private Road redRoadPrefab;
    [SerializeField] private Road blueRoadPrefab;
    [SerializeField] private Road whiteRoadPrefab;
    [SerializeField] private Road orangeRoadPrefab;

    public int Id;

    public HexVertex A;
    public HexVertex B;

    private Renderer modelRenderer;
    private Color originalColor;

    public Road Road;

    private void OnMouseDown()
    {
        BuildRoad();
    }

    private void Awake()
    {
        modelRenderer = GetComponent<Renderer>();
        originalColor = modelRenderer.material.color;
    }

    private IEnumerator FlashRed()
    {
        modelRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.25f);

        modelRenderer.material.color = originalColor;
    }

    private void OnMouseEnter()
    {
        if (Road != null)
            return;

        modelRenderer.material.color = CanBuildRoad() ? Color.green : Color.red;
    }

    private void OnMouseExit()
    {
        if (Road != null)
            return;

        modelRenderer.material.color = originalColor;
    }

    private Road GetRoadPrefab(Player player)
    {
        return player.PlayerColor switch
        {
            PlayerColor.Red => redRoadPrefab,
            PlayerColor.Blue => blueRoadPrefab,
            PlayerColor.White => whiteRoadPrefab,
            PlayerColor.Orange => orangeRoadPrefab,
            _ => null
        };
    }

    private void BuildRoad()
    {
        if (GameManager.Instance.CurrentState != TurnState.Building &&
            GameManager.Instance.CurrentState != TurnState.InitialRoad &&
            GameManager.Instance.CurrentState != TurnState.RoadBuilding)
        {
            Debug.Log("You cannot build a road right now.");
            return;
        }
        if (Road != null)
            return;

        if (!CanBuildRoad())
        {
            Debug.Log("Illegal road placement.");
            StartCoroutine(FlashRed());
            return;
        }

        Player player = GameManager.Instance.CurrentPlayer;

        bool initialPlacement =
            GameManager.Instance.CurrentState == TurnState.InitialRoad;

        bool roadBuilding =
            GameManager.Instance.CurrentState == TurnState.RoadBuilding;

        if (!initialPlacement && !roadBuilding)
        {
            if (!player.CanAfford(ResourceType.Wood, 1) ||
                !player.CanAfford(ResourceType.Brick, 1))
            {
                Debug.Log("Not enough resources to build a road!");
                return;
            }

            player.SpendResource(ResourceType.Wood, 1);
            player.SpendResource(ResourceType.Brick, 1);
        }

        Road roadPrefab = GetRoadPrefab(player);

        if (roadPrefab == null)
        {
            Debug.LogError(
                $"No road prefab assigned for {player.PlayerColor}");
            return;
        }

        Road = Instantiate(
            roadPrefab,
            transform.position + Vector3.up * 0.4f,
            Quaternion.Euler(
                transform.eulerAngles.x,
                transform.eulerAngles.y + 90f,
                transform.eulerAngles.z));

        Road.Owner = player;
        Road.Edge = this;

        if (roadBuilding)
        {
            GameManager.Instance.RoadBuildingRoadPlaced();
        }
        
        LongestRoadManager.Instance.Recalculate();

        GameManager.Instance.RefreshUI();

        if (GameManager.Instance.CurrentState == TurnState.InitialRoad)
        {
            GameManager.Instance.InitialRoadPlaced();
        }

        modelRenderer.material.color = originalColor;
    }

    private bool CanBuildRoad()
    {
        Player currentPlayer = GameManager.Instance.CurrentPlayer;

        if (GameManager.Instance.CurrentState == TurnState.InitialRoad)
        {
            HexVertex settlementVertex =
                GameManager.Instance.InitialSettlementVertex;

            return A == settlementVertex || B == settlementVertex;
        }

        // Connected to one of your settlements?
        if (A.Settlement != null && A.Settlement.Owner == currentPlayer)
            return true;

        if (B.Settlement != null && B.Settlement.Owner == currentPlayer)
            return true;

        // Connected to one of your roads?
        foreach (HexEdge edge in A.Edges)
        {
            if (edge == this)
                continue;

            if (edge.Road != null && edge.Road.Owner == currentPlayer)
                return true;
        }

        foreach (HexEdge edge in B.Edges)
        {
            if (edge == this)
                continue;

            if (edge.Road != null && edge.Road.Owner == currentPlayer)
                return true;
        }

        return false;
    }
}