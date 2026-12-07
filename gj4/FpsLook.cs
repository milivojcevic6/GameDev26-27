using UnityEngine;
using UnityEngine.InputSystem;


/// Simple FPS mouse look for Unity's new Input System.
/// Put this on the player object (the capsule / character root) and
/// drag the child camera into the Camera Transform field.
/// Yaw rotates the player, pitch rotates only the camera.

public class FpsLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Look Settings")]
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float minPitch = -89f;
    [SerializeField] private float maxPitch = 89f;
    [SerializeField] private bool invertY = false;

    [Header("Input")]
    [Tooltip("Action Type: Value, Control Type: Vector2, bound to <Mouse>/delta")]
    [SerializeField] private InputAction lookAction = new InputAction(
        name: "Look",
        type: InputActionType.Value,
        binding: "<Mouse>/delta",
        expectedControlType: "Vector2");

    [Header("Cursor")]
    [SerializeField] private bool lockCursor = true;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = cameraTransform != null ? cameraTransform.localEulerAngles.x : 0f;
        if (pitch > 180f) pitch -= 360f;
    }

    private void OnEnable()
    {
        lookAction.Enable();

        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        lookAction.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        Vector2 delta = lookAction.ReadValue<Vector2>() * sensitivity;

        yaw += delta.x;
        pitch += invertY ? delta.y : -delta.y;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Yaw on the body, pitch on the camera.
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
