using System.Collections.Generic;
using UnityEngine;

public class BoardGraph : MonoBehaviour
{
    [SerializeField] private HexVertex vertexPrefab;
    [SerializeField] private HexEdge edgePrefab;

    private Dictionary<Vector3Int, HexVertex> vertices = new();
    private List<HexVertex> allVertices = new();

    public IReadOnlyList<HexVertex> Vertices => allVertices;

    private Dictionary<(int, int), HexEdge> edges = new();
    private List<HexEdge> allEdges = new();
 
    [SerializeField]
    private PortView portPrefab;

    public void Generate(IEnumerable<HexTile> tiles)
    {
        // Destroy old roads
        foreach (HexEdge edge in allEdges)
        {
            if (edge != null && edge.Road != null)
            {
                Destroy(edge.Road.gameObject);
            }
        }

        // Destroy old settlements and cities
        foreach (HexVertex vertex in allVertices)
        {
            if (vertex != null && vertex.Settlement != null)
            {
                Destroy(vertex.Settlement.gameObject);
            }
        }

        // Destroy old vertices and edges
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Clear graph data
        vertices.Clear();
        allVertices.Clear();

        edges.Clear();
        allEdges.Clear();

        // Generate new graph
        foreach (HexTile tile in tiles)
        {
            GenerateVertices(tile);
        }

        foreach (HexTile tile in tiles)
        {
            GenerateEdges(tile);
        }
        AssignPorts();
    }

    private void GenerateVertices(HexTile tile)
    {
        for (int i = 0; i < 6; i++)
        {
            Vector3 corner = GetCorner(tile.transform.position, tile.Height, i);

            corner.y += 0.05f;

            Vector3Int key = VertexKey(corner);

            HexVertex vertex;

            if (vertices.TryGetValue(key, out vertex))
            {
                tile.Vertices.Add(vertex);
            }
            else
            {
                vertex = Instantiate(
                    vertexPrefab,
                    corner,
                    Quaternion.identity,
                    transform);

                vertex.Id = allVertices.Count;

                vertices.Add(key, vertex);
                allVertices.Add(vertex);

                tile.Vertices.Add(vertex);
            }

            if (!vertex.AdjacentTiles.Contains(tile))
            {
                vertex.AdjacentTiles.Add(tile);
            }
        }
        
    }

    private void GenerateEdges(HexTile tile)
    {
        for (int i = 0; i < 6; i++)
        {
            HexVertex a = tile.Vertices[i];
            HexVertex b = tile.Vertices[(i + 1) % 6];

            int idA = Mathf.Min(a.Id, b.Id);
            int idB = Mathf.Max(a.Id, b.Id);

            var key = (idA, idB);

            if (edges.ContainsKey(key))
                continue;

            HexEdge edge = Instantiate(
                edgePrefab,
                (a.Position + b.Position) * 0.5f,
                Quaternion.identity,
                transform);

            Vector3 direction = b.Position - a.Position;

            edge.transform.rotation =
                Quaternion.LookRotation(direction, Vector3.up);

            edge.transform.Rotate(90f, 0f, 0f);

            edge.Id = allEdges.Count;
            edge.A = a;
            edge.B = b;

            edges.Add(key, edge);
            allEdges.Add(edge);

            if (!a.Neighbours.Contains(b))
            {
                a.Neighbours.Add(b);
            }

            if (!b.Neighbours.Contains(a))
            {
                b.Neighbours.Add(a);
            }

            if (!a.Edges.Contains(edge))
            {
                a.Edges.Add(edge);
            }

            if (!b.Edges.Contains(edge))
            {
                b.Edges.Add(edge);
            }
        }
    }

    private Vector3 GetCorner(Vector3 center, float hexHeight, int corner)
    {
        float angle = (60f * corner - 30f) * Mathf.Deg2Rad;
        float radius = hexHeight * 0.5f;

        return center + new Vector3(
            Mathf.Cos(angle) * radius,
            0f,
            Mathf.Sin(angle) * radius);
    }

    private Vector3Int VertexKey(Vector3 position)
    {
        return new Vector3Int(
            Mathf.RoundToInt(position.x * 1000),
            Mathf.RoundToInt(position.y * 1000),
            Mathf.RoundToInt(position.z * 1000));
    }

 



    private void SetPortPair(int aId, int bId, PortType type)
    {
        HexVertex a = FindVertexById(aId);
        HexVertex b = FindVertexById(bId);

        if (a == null || b == null)
        {
            Debug.LogError(
                $"Could not find vertices {aId} and/or {bId}!");

            return;
        }

        if (!a.Neighbours.Contains(b))
        {
            Debug.LogError(
                $"Vertices {aId} and {bId} are not neighbours!");

            return;
        }

        a.SetPort(type);
        b.SetPort(type);

        ///Debug.Log(
        ///    $"Assigned {type} to vertices {aId} and {bId}");

        PortView port = Instantiate(
            portPrefab,
            Vector3.zero,
            Quaternion.identity,
            transform);

        port.Setup(
            type,
            a.Position,
            b.Position);
    }

    private HexVertex FindVertexById(int id)
    { 
        foreach (HexVertex vertex in vertices.Values)
        {
            if (vertex.Id == id)
                return vertex;
        }

        return null;
    }

    private HexVertex FindVertex(Vector3 position)
    {
        Vector3Int key = VertexKey(position);

        if (vertices.TryGetValue(key, out HexVertex vertex))
            return vertex;

        return null;
    }


    private void AssignPorts()
    {
        SetPortPair(12, 13, PortType.Generic3To1);

        SetPortPair(36, 37, PortType.Wood2To1);
 
        SetPortPair(45, 46, PortType.Generic3To1);

        SetPortPair(48, 50, PortType.Brick2To1);

        SetPortPair(40, 38, PortType.Generic3To1);

        SetPortPair(27, 28, PortType.Sheep2To1);

        SetPortPair(4, 5, PortType.Generic3To1);

        SetPortPair(8, 9, PortType.Wheat2To1);

        SetPortPair(23, 24, PortType.Ore2To1);
    }
}