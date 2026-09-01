using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private float panSpeed = 1f;

    [SerializeField]
    private float zoomSpeed = 20f;

    [SerializeField]
    private float minZoom = 5f;

    [SerializeField]
    private float maxZoom = 20f;

    [SerializeField]
    private float minTargetX = -12f;

    [SerializeField]
    private float maxTargetX = 12f;

    [SerializeField]
    private float minTargetZ = -12f;

    [SerializeField]
    private float maxTargetZ = 12f;

    private Camera cam;

    [SerializeField]
    private Transform cameraTarget;

    [SerializeField]
    private float rotationSpeed = 5f;

    [SerializeField]
    private float minRotationAngle = 25f;

    [SerializeField]
    private float maxRotationAngle = 89f;

    private float currentRotationAngle = 45f;
    private float currentRotationAroundTarget = 0f;

    private float targetDistance;

    [SerializeField]
    private Vector3 baseTargetPosition = Vector3.zero;

    [SerializeField]
    private float baseRotationAngle = 45f;

    [SerializeField]
    private float baseRotationAroundTarget = 0f;

    private float baseTargetDistance;

    private float lastRightClickTime;

    [SerializeField]
    private float doubleClickTime = 0.3f;



    private void Awake()
    {
        cam = GetComponent<Camera>();

        if (cameraTarget != null)
        {
            baseTargetPosition =
                cameraTarget.position;

            Vector3 offset =
                transform.position -
                cameraTarget.position;

            targetDistance =
                offset.magnitude;

            baseTargetDistance =
                targetDistance;

            currentRotationAroundTarget = 0f;
            currentRotationAngle = 45f;

            baseRotationAroundTarget = 0f;
            baseRotationAngle = 45f;
        }
    }

    private void Update()
    {
        HandlePan();
        HandleZoom();
        HandleRotation();
        HandleReset();
    }

    private void HandlePan()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (!mouse.middleButton.isPressed)
            return;

        Vector2 mouseDelta =
            mouse.delta.ReadValue();

        float horizontal =
            -mouseDelta.x * panSpeed * 0.02f;

        float vertical =
            -mouseDelta.y * panSpeed * 0.02f;

        Vector3 right = transform.right;
        Vector3 forward = transform.forward;

        right.y = 0f;
        forward.y = 0f;

        right.Normalize();
        forward.Normalize();

        Vector3 movement =
            right * horizontal +
            forward * vertical;

        Vector3 oldTargetPosition =
            cameraTarget.position;

        cameraTarget.position += movement;

        ClampTargetPosition();

        Vector3 actualMovement =
            cameraTarget.position -
            oldTargetPosition;

        transform.position += actualMovement;
    }

    private void HandleZoom()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        float scroll = mouse.scroll.ReadValue().y;

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        targetDistance -=
            scroll * zoomSpeed * Time.deltaTime;

        targetDistance = Mathf.Clamp(
            targetDistance,
            minZoom,
            maxZoom);

        UpdateCameraPosition();
    }

    private void ClampZoom()
    {
        Vector3 position = transform.position;

        position.y = Mathf.Clamp(
            position.y,
            minZoom,
            maxZoom);

        transform.position = position;
    }

    private void HandleRotation()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (!mouse.rightButton.isPressed)
            return;

        Vector2 mouseDelta = mouse.delta.ReadValue();

        currentRotationAroundTarget +=
            mouseDelta.x * rotationSpeed * 0.02f;

        currentRotationAngle -=
            mouseDelta.y * rotationSpeed * 0.02f;

        currentRotationAngle = Mathf.Clamp(
            currentRotationAngle,
            minRotationAngle,
            maxRotationAngle);

        UpdateCameraPosition();
    }

    private void UpdateCameraPosition()
    {
        if (cameraTarget == null)
            return;

        Quaternion rotation =
            Quaternion.Euler(
                currentRotationAngle,
                currentRotationAroundTarget,
                0f);

        Vector3 offset =
            rotation * Vector3.back * targetDistance;

        transform.position =
            cameraTarget.position + offset;

        transform.LookAt(cameraTarget);
    }

    private void HandleReset()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        if (!mouse.rightButton.wasPressedThisFrame)
            return;

        float currentTime = Time.time;

        if (currentTime - lastRightClickTime <= doubleClickTime)
        {
            ResetCamera();
            lastRightClickTime = 0f;
        }
        else
        {
            lastRightClickTime = currentTime;
        }
    }

    private void ResetCamera()
    {
        if (cameraTarget == null)
            return;

        cameraTarget.position =
            baseTargetPosition;

        targetDistance =
            baseTargetDistance;

        currentRotationAngle =
            baseRotationAngle;

        currentRotationAroundTarget =
            baseRotationAroundTarget;

        UpdateCameraPosition();

        Debug.Log("Camera reset.");
    }

    private void ClampTargetPosition()
    {
        Vector3 position =
            cameraTarget.position;

        position.x = Mathf.Clamp(
            position.x,
            minTargetX,
            maxTargetX);

        position.z = Mathf.Clamp(
            position.z,
            minTargetZ,
            maxTargetZ);

        cameraTarget.position =
            position;
    }
}