using UnityEngine;
using TMPro;

public class PortView : MonoBehaviour
{
    public PortType PortType { get; private set; }

    [SerializeField]
    private TMP_Text portLabel;

    [SerializeField]
    private GameObject dockingPlankPrefab;

    [SerializeField]
    private float portDistance = 1.2f;

    [SerializeField]
    private float plankHeight = 0.15f;


    // Enable this if the long axis of your Blender plank
    // is along LOCAL X instead of LOCAL Z.
    [SerializeField]
    private bool plankLengthAlongX = true;

    public void Setup(
        PortType type,
        Vector3 vertexA,
        Vector3 vertexB)
    {
        PortType = type;

        // Center of the port edge
        Vector3 midpoint = (vertexA + vertexB) * 0.5f;
        midpoint.y -= 0.05f;

        // Direction from board center toward port
        Vector3 outward = midpoint - Vector3.zero;
        outward.y = 0f;
        outward.Normalize();

        // Move port outside the board
        transform.position =
            midpoint +
            outward * portDistance +
            Vector3.up * 0.15f;

        // Rotate port outward
        transform.rotation =
            Quaternion.LookRotation(outward, Vector3.up);

        // Keep text facing a fixed direction
        portLabel.transform.rotation =
            Quaternion.Euler(90f, 0f, 0f);

        // Set text
        portLabel.text = GetPortLabel(type);

        // Create docking planks
        CreateDockingPlank(vertexA, transform.position);
        CreateDockingPlank(vertexB, transform.position);
    }

    private void CreateDockingPlank(
        Vector3 vertexPosition,
        Vector3 portPosition)
    {
        // Put both ends at the same height
        Vector3 start = vertexPosition;
        Vector3 end = portPosition;

        start.y = plankHeight;
        end.y = plankHeight;

        // Direction from vertex to port
        Vector3 direction = end - start;

        float desiredLength = direction.magnitude;

        if (desiredLength <= 0.001f)
            return;

        // Position exactly halfway between vertex and port
        Vector3 midpoint = (start + end) * 0.47f;
        midpoint.y = 0.15f;

        // Rotate the plank so its local Z axis points toward the port
        Quaternion rotation =
            Quaternion.LookRotation(
                direction.normalized,
                Vector3.up);

        if (plankLengthAlongX)
        {
            rotation *= Quaternion.Euler(0f, 90f, 0f);
        }

        // Spawn the plank
        GameObject plank = Instantiate(
            dockingPlankPrefab,
            midpoint,
            rotation,
            transform);

        // Get the plank's renderer
        Renderer renderer = plank.GetComponentInChildren<Renderer>();

        if (renderer == null)
        {
            Debug.LogError("Docking plank has no Renderer!");
            return;
        }

        // Determine how long the model is at scale 1
        float modelLength;

        if (plankLengthAlongX)
            modelLength = renderer.localBounds.size.x;
        else
            modelLength = renderer.localBounds.size.z;

        if (modelLength <= 0.001f)
        {
            Debug.LogError("Docking plank model length is too small!");
            return;
        }

        // Uniformly scale the entire plank
        float scaleFactor = desiredLength / modelLength;

        plank.transform.localScale =
            Vector3.one; //* scaleFactor;
    }

    private string GetPortLabel(PortType type)
    {
        return type switch
        {
            PortType.Generic3To1 => "3:1",
            PortType.Wood2To1 => "Wood 2:1",
            PortType.Brick2To1 => "Brick 2:1",
            PortType.Sheep2To1 => "Sheep 2:1",
            PortType.Wheat2To1 => "Wheat 2:1",
            PortType.Ore2To1 => "Ore 2:1",
            _ => ""
        };
    }
}