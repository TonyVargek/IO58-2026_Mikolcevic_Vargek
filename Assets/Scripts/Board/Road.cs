using UnityEngine;

public class Road : MonoBehaviour
{
    public Player Owner { get; set; }

    public HexEdge Edge;

    private Renderer modelRenderer;

    private void Awake()
    {
        modelRenderer = GetComponentInChildren<Renderer>();
    }

    public void UpdateColor()
    {
        modelRenderer.material.color = Owner.UnityColor;
    }
}