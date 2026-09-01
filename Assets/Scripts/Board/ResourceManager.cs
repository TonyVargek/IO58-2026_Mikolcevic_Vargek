using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    [SerializeField]
    private HexBoard board;

    private void Awake()
    {
        Instance = this;
    }

    public void DistributeResources(int rolledNumber)
    {
        foreach (HexTile tile in board.Tiles)
        {
            if (tile.Number != rolledNumber)
                continue;

            if (tile.hasRobber)
                continue;

            ResourceType resource = tile.terrain.GetResource();

            foreach (HexVertex vertex in tile.Vertices)
            {
                if (vertex.Settlement == null)
                    continue;

                int amount = vertex.Settlement.IsCity ? 2 : 1;

                vertex.Settlement.Owner.AddResource(resource, amount);
            }
        }
    }
}