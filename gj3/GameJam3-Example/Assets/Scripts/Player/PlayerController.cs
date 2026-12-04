using UnityEngine;

// =====================================================================
//  PlayerController  - COPIED FROM JAM 2 (the PDF says: reuse your player)
// ---------------------------------------------------------------------
//  Same movement, same generated input class, same Animator controller.
//  What changed for Jam 3:
//    - removed the moving-platform and head-IK bits (not needed here)
//    - ToggleIK became Flashlight, and there is a new Interact action
//      (Flashlight.cs and SlidingDoor.cs listen to those)
//    - Respawn() now goes to the LAST CHECKPOINT, not the level start (S2)
// =====================================================================
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5.5f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float turnSpeed = 12f;

    [Header("References")]
    [SerializeField] private Animator animator;

    private PlayerControls controls;
    private CharacterController cc;
    private float verticalVelocity;
    private float lastGroundedTime;
    private bool paused;
    private Vector3 spawnPoint;

    /// <summary>Other player scripts (flashlight, doors) read input through this.</summary>
    public PlayerControls Controls => controls;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        spawnPoint = transform.position;

        controls = new PlayerControls();
        controls.Gameplay.Jump.performed += ctx => TryJump();
        controls.Gameplay.Pause.performed += ctx => SetPaused(true);
        controls.Pause.Resume.performed += ctx => SetPaused(false);
        controls.Pause.Restart.performed += ctx => { Respawn(); SetPaused(false); };
    }

    private void OnEnable()  { controls.Gameplay.Enable(); }
    private void OnDisable() { controls.Gameplay.Disable(); controls.Pause.Disable(); }

    private void Update()
    {
        if (paused) return;

        Vector2 moveInput = controls.Gameplay.Move.ReadValue<Vector2>();
        bool sprintHeld = controls.Gameplay.Sprint.IsPressed();

        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 dir = forward * moveInput.y + right * moveInput.x;
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        Vector3 horizontal = dir * (sprintHeld ? runSpeed : walkSpeed);

        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);

        if (cc.isGrounded)
        {
            lastGroundedTime = Time.time;
            if (verticalVelocity < 0f) verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        cc.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);

        animator.SetFloat(SpeedHash, horizontal.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool(GroundedHash, Time.time - lastGroundedTime < 0.15f);
        animator.SetFloat(VerticalSpeedHash, verticalVelocity);
    }

    private void TryJump()
    {
        if (Time.time - lastGroundedTime > 0.15f || paused) return;
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        lastGroundedTime = -1f;
        animator.SetTrigger(JumpHash);
    }

    private void SetPaused(bool value)
    {
        paused = value;
        if (paused) { controls.Gameplay.Disable(); controls.Pause.Enable(); }
        else        { controls.Pause.Disable();    controls.Gameplay.Enable(); }
        Time.timeScale = paused ? 0f : 1f;
        Debug.Log(paused ? "Paused (Esc = resume, Space = back to last checkpoint)" : "Resumed");
    }

    // ---------------- checkpoints (S2) ----------------

    public void SetCheckpoint(Vector3 position) => spawnPoint = position;

    public void Respawn()
    {
        // From the PDF: a CharacterController ignores teleports while enabled.
        // Turn it off, move, turn it back on.
        cc.enabled = false;
        transform.position = spawnPoint;
        cc.enabled = true;
        verticalVelocity = 0f;
    }
}
