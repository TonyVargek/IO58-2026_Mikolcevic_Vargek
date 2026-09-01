using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class HexTile : MonoBehaviour
{
    [SerializeField] private float width = 1.732f; //zasad 1.732f
    [SerializeField] private float height = 2.00f; //zasad 2.00f

    public int q;
    public int r;
    public int Number { get; private set; }


    public bool hasRobber;
    public TerrainType terrain;
    public List<HexVertex> Vertices { get; } = new();

    [SerializeField]
    private TMP_Text numberText;

    public float Width => width;
    public float Height => height;

    public void Init(int q, int r, TerrainType terrain)
    {
        this.q = q;
        this.r = r;
        this.terrain = terrain;

        gameObject.name = $"{terrain} ({q}, {r})";
    }

    private void OnMouseDown()
    {
        if (GameManager.Instance.CurrentState != TurnState.MoveRobber)
            return;

        GameManager.Instance.MoveRobberTo(this);
    }

    public void SetNumber(int value)
    {
        Number = value;

        gameObject.name += $"[{Number}]";
        numberText.text = Number.ToString();
    }

    [ContextMenu("Create Hex Collider")]
    public void CreateHexCollider()
    {
        var mc = GetComponent<MeshCollider>();
        if (mc == null) mc = gameObject.AddComponent<MeshCollider>();

        var mesh = new Mesh { name = "Catan Hex Collider" };
        var vertices = new Vector3[7];
        var triangles = new int[18];

        vertices[0] = Vector3.zero;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.Deg2Rad * (30f + i * 60f);
            vertices[i + 1] = new Vector3(
                Mathf.Cos(a) * 1f, 0f, Mathf.Sin(a) * 1f);
        }
        for (int i = 0; i < 6; i++)
        {
            triangles[i*3] = 0;
            triangles[i*3+1] = i+1;
            triangles[i*3+2] = (i+1)%6+1;
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        mc.sharedMesh = null;
        mc.sharedMesh = mesh;
        mc.convex = false;
    }
}