using UnityEngine;
using System.Collections.Generic;

public class HexBoard : MonoBehaviour
{
    [SerializeField]
    private BoardGraph boardGraph;
    
    [SerializeField]
    private HexTile forestPrefab;

    [SerializeField]
    private HexTile hillsPrefab;

    [SerializeField]
    private HexTile pasturePrefab;

    [SerializeField]
    private HexTile fieldsPrefab;

    [SerializeField]
    private HexTile mountainsPrefab;

    [SerializeField]
    private HexTile desertPrefab;

    [SerializeField]
    private GameObject robberPrefab;

    private GameObject robber;

    private HexTile robberTile;

    [SerializeField]
    private int radius = 2;

    private List<HexTile> tiles = new();

    public IReadOnlyList<HexTile> Tiles => tiles;

    void Start()
    {
        Generate();
    }

    private void ClearBoard()
    {
        foreach (HexTile tile in tiles)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }

        tiles.Clear();

        if (robber != null)
        {
            Destroy(robber);
            robber = null;
        }

        robberTile = null;
    }

    public void Generate()
    {
        ClearBoard();

        ShuffleTerrain();
        ShuffleNumbers();

        int terrainIndex = 0;
        int numberIndex = 0;

        for (int q = -radius; q <= radius; q++)
        {
            int rMin = Mathf.Max(-radius, -q - radius);
            int rMax = Mathf.Min(radius, -q + radius);

            for (int r = rMin; r <= rMax; r++)
            {
                Vector3 pos = HexToWorld(q, r);

                TerrainType terrain = terrainBag[terrainIndex++];

                HexTile prefab = terrain switch
                    {
                        TerrainType.Forest => forestPrefab,
                        TerrainType.Hills => hillsPrefab,
                        TerrainType.Pasture => pasturePrefab,
                        TerrainType.Fields => fieldsPrefab,
                        TerrainType.Mountains => mountainsPrefab,
                        TerrainType.Desert => desertPrefab,
                        _ => forestPrefab
                    };

                HexTile tile = Instantiate(
                    prefab,
                    pos,
                    Quaternion.Euler(0f, 0f, 0f),
                    transform);

                tile.Init(q, r, terrain);
                if (terrain != TerrainType.Desert)
                {
                    tile.SetNumber(numberBag[numberIndex++]);
                }

                tiles.Add(tile);
            }
        }
        boardGraph.Generate(tiles);

        PlaceRobberOnDesert();
    }

    Vector3 HexToWorld(int q, int r)
    {
        float tileWidth = forestPrefab.Width;
        float tileHeight = forestPrefab.Height;

        float x = tileWidth * (q + r * 0.5f);
        float z = tileHeight * 0.75f * r;

        return new Vector3(x, 0f, z);
    }

    private TerrainType[] terrainBag =
    {
        TerrainType.Forest,
        TerrainType.Forest,
        TerrainType.Forest,
        TerrainType.Forest,

        TerrainType.Pasture,
        TerrainType.Pasture,
        TerrainType.Pasture,
        TerrainType.Pasture,

        TerrainType.Fields,
        TerrainType.Fields,
        TerrainType.Fields,
        TerrainType.Fields,

        TerrainType.Hills,
        TerrainType.Hills,
        TerrainType.Hills,

        TerrainType.Mountains,
        TerrainType.Mountains,
        TerrainType.Mountains,

        TerrainType.Desert
    };

    void ShuffleTerrain()
    {
        for (int i = 0; i < terrainBag.Length; i++)
        {
            int random = Random.Range(i, terrainBag.Length);

            TerrainType temp = terrainBag[i];
            terrainBag[i] = terrainBag[random];
            terrainBag[random] = temp;
        }
    }



    private readonly int[] numberBag =
    {
        2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12
    };
    
    void ShuffleNumbers()
    {
        for (int i = 0; i < numberBag.Length; i++)
        {
            int random = Random.Range(i, numberBag.Length);

            int temp = numberBag[i];
            numberBag[i] = numberBag[random];
            numberBag[random] = temp;
        }
    }

    private void PlaceRobberOnDesert()
    {
        foreach (HexTile tile in tiles)
        {
            if (tile.terrain == TerrainType.Desert)
            {
                tile.hasRobber = true;
                robberTile = tile;

                robber = Instantiate(
                    robberPrefab,
                    tile.transform.position + Vector3.up * 0.1f,
                    Quaternion.Euler(
                        transform.eulerAngles.x,
                        transform.eulerAngles.y + 180f,
                        transform.eulerAngles.z),
                    transform);

                return;
            }
        }
    }

    public void MoveRobber(HexTile newTile)
    {
        if (robberTile != null)
            robberTile.hasRobber = false;

        robberTile = newTile;
        robberTile.hasRobber = true;

        if (robber == null)
        {
            robber = Instantiate(
                robberPrefab,
                newTile.transform.position + Vector3.up * 0.1f,
                Quaternion.Euler(
                    transform.eulerAngles.x,
                    transform.eulerAngles.y + 180f,
                    transform.eulerAngles.z),
                transform);
        }
        else
        {
            robber.transform.position =
                newTile.transform.position + Vector3.up * 0.1f;
        }
    }
}