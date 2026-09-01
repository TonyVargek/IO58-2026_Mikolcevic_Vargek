using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class HexVertex : MonoBehaviour
{
    //[SerializeField]
    //private Settlement settlementPrefab;
    [SerializeField] private Settlement redSettlementPrefab;
    [SerializeField] private Settlement blueSettlementPrefab;
    [SerializeField] private Settlement whiteSettlementPrefab;
    [SerializeField] private Settlement orangeSettlementPrefab;

    private Renderer modelRenderer;

    public int Id;

    public Vector3 Position => transform.position;

    public List<HexTile> AdjacentTiles = new();

    public List<HexEdge> Edges = new();

    public List<HexVertex> Neighbours = new();

    public Settlement Settlement;

    private Color originalColor;


    public PortType? Port { get; private set; }

    public void SetPort(PortType port)
    {
        Port = port;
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

    private Settlement GetSettlementPrefab(Player player)
    {
        return player.PlayerColor switch
        {
            PlayerColor.Red => redSettlementPrefab,
            PlayerColor.Blue => blueSettlementPrefab,
            PlayerColor.White => whiteSettlementPrefab,
            PlayerColor.Orange => orangeSettlementPrefab,
            _ => null
        };
    }

    private void OnMouseEnter()
    {
        if (Settlement == null)
        {
            modelRenderer.material.color =
                CanBuildSettlement() ? Color.green : Color.red;

            return;
        }

        modelRenderer.material.color =
            CanUpgradeToCity() ? Color.green : Color.red;
    }

    private void OnMouseExit()
    {
        if (Settlement != null)
            return;

        modelRenderer.material.color = originalColor;
    }

    public void HandleClick()
    {
        if (Settlement != null)
        {
            TryUpgradeToCity();
            return;
        }

        BuildSettlement();
    }

    private void OnMouseDown()
    {
        HandleClick();
    }

    private bool CanBuildSettlement()
    {
        // Already occupied
        if (Settlement != null)
            return false;

        // Distance rule
        foreach (HexVertex neighbour in Neighbours)
        {
            if (neighbour.Settlement != null)
                return false;
        }

        // During normal gameplay, settlement must connect to your road
        if (GameManager.Instance.CurrentState == TurnState.Building)
        {
            Player player = GameManager.Instance.CurrentPlayer;

            bool connectedToRoad = false;

            foreach (HexEdge edge in Edges)
            {
                if (edge.Road != null && edge.Road.Owner == player)
                {
                    connectedToRoad = true;
                    break;
                }
            }

            if (!connectedToRoad)
                return false;
        }

        return true;
    }

    private void BuildSettlement()
    {
        if (GameManager.Instance.CurrentState != TurnState.Building &&
            GameManager.Instance.CurrentState != TurnState.InitialSettlement)
        {
            Debug.Log("You cannot build a settlement right now.");
            return;
        }
        if (!CanBuildSettlement())
        {
            Debug.Log("Cannot build settlement here.");
            StartCoroutine(FlashRed());
            return;
        }

        Player player = GameManager.Instance.CurrentPlayer;

        bool initialPlacement =
            GameManager.Instance.CurrentState == TurnState.InitialSettlement;

        if (!initialPlacement)
        {
            if (!player.CanAfford(ResourceType.Wood, 1) ||
                !player.CanAfford(ResourceType.Brick, 1) ||
                !player.CanAfford(ResourceType.Sheep, 1) ||
                !player.CanAfford(ResourceType.Wheat, 1))
            {
                Debug.Log("Not enough resources to build a settlement!");
                StartCoroutine(FlashRed());
                return;
            }
        }

        if (!initialPlacement)
        {
            player.SpendResource(ResourceType.Wood, 1);
            player.SpendResource(ResourceType.Brick, 1);
            player.SpendResource(ResourceType.Sheep, 1);
            player.SpendResource(ResourceType.Wheat, 1);
        }

        Settlement settlementPrefab = GetSettlementPrefab(player);

        if (settlementPrefab == null)
        {
            Debug.LogError(
                $"No settlement prefab assigned for {player.PlayerColor}");
            return;
        }

        Settlement = Instantiate(
            settlementPrefab,
            transform.position + Vector3.up * 0.15f,
            Quaternion.identity);

        Settlement.Owner = player;
        Settlement.Vertex = this;

        if (Port.HasValue)
        {
            player.AddPort(Port.Value);

            Debug.Log(
                $"{player.Name} gained access to port: {Port.Value}");
        }

        player.VictoryPoints += 1;

        GameManager.Instance.RefreshUI();
        GameManager.Instance.CheckForWinner();

        if (GameManager.Instance.CurrentState == TurnState.InitialSettlement)
        {
            GameManager.Instance.InitialSettlementPlaced(this);
        }

        modelRenderer.material.color = originalColor;
    }

    public void GiveStartingResources(Player player)
    {
        foreach (HexTile tile in AdjacentTiles)
        {
            switch (tile.terrain)
            {
                case TerrainType.Forest:
                    player.AddResource(ResourceType.Wood, 1);
                    break;

                case TerrainType.Hills:
                    player.AddResource(ResourceType.Brick, 1);
                    break;

                case TerrainType.Pasture:
                    player.AddResource(ResourceType.Sheep, 1);
                    break;

                case TerrainType.Fields:
                    player.AddResource(ResourceType.Wheat, 1);
                    break;

                case TerrainType.Mountains:
                    player.AddResource(ResourceType.Ore, 1);
                    break;

                case TerrainType.Desert:
                    break;
            }
        }
    }

    private bool CanUpgradeToCity()
    {
        if (Settlement == null)
            return false;

        Player player = GameManager.Instance.CurrentPlayer;

        if (GameManager.Instance.CurrentState != TurnState.Building)
            return false;

        if (Settlement.Owner != player)
            return false;

        if (Settlement.IsCity)
            return false;

        if (!player.CanAfford(ResourceType.Ore, 3))
            return false;

        if (!player.CanAfford(ResourceType.Wheat, 2))
            return false;

        return true;
    }

    private void TryUpgradeToCity()
    {
        if (GameManager.Instance.CurrentState != TurnState.Building)
        {
            Debug.Log("Roll the dice first!");
            return;
        }
        if (Settlement == null)
        {
            Debug.Log("There is no settlement here.");
            return;
        }

        Player player = GameManager.Instance.CurrentPlayer;

        if (Settlement.Owner != player)
        {
            Debug.Log("You can only upgrade your own settlement!");
            StartCoroutine(FlashRed());
            return;
        }

        if (Settlement.IsCity)
        {
            Debug.Log("This settlement is already a city.");
            return;
        }

        if (!player.CanAfford(ResourceType.Ore, 3) ||
            !player.CanAfford(ResourceType.Wheat, 2))
        {
            Debug.Log("Not enough resources to build a city!");
            StartCoroutine(FlashRed());
            return;
        }

        player.SpendResource(ResourceType.Ore, 3);
        player.SpendResource(ResourceType.Wheat, 2);

        Settlement.UpgradeToCity();

        player.VictoryPoints += 1;

        GameManager.Instance.RefreshUI();
        GameManager.Instance.CheckForWinner();
    }
}