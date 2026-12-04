using UnityEngine;
using UnityEngine.InputSystem;

// =====================================================================
//  PlayerController  (rubric M1, M3, S1, S2, S3)
// ---------------------------------------------------------------------
//  Moves the character with a CharacterController and feeds the
//  Animator. ALL input comes from the New Input System through the
//  generated C# class "PlayerControls" (made by ticking
//  "Generate C# Class" on Assets/Input/PlayerControls.inputactions).
//
//  No Input.GetAxis anywhere - that's the old system from Jam 1.
//
//  Action maps:
//    Gameplay : Move, Jump, Sprint, Pause, ToggleIK
//    Pause    : Resume, Restart
//  Space / Esc do DIFFERENT things depending on which map is enabled (S2).
// =====================================================================
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;      // matches the blend-tree threshold for Walk
    [SerializeField] private float runSpeed = 6f;       // matches the blend-tree threshold for Run
    [SerializeField] private float jumpHeight = 1.6f;
    [SerializeField] private float gravity = -25f;      // a bit stronger than real life = snappier jumps
    [SerializeField] private float turnSpeed = 12f;
    [SerializeField] private float fallLimitY = -8f;    // fell off the world? back to the start

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private HeadLookIK headLook;       // optional, for the IK toggle

    private PlayerControls controls;      // the generated class
    private CharacterController cc;
    private Vector2 moveInput;
    private bool sprintHeld;
    private float verticalVelocity;
    private Vector3 spawnPoint;
    private float lastGroundedTime;       // tiny "coyote time" so Grounded doesn't flicker
    private bool paused;
    private string lastDevice = "";

    // Animator parameter names as hashes - faster than strings and no typos.
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("Grounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        spawnPoint = transform.position;

        controls = new PlayerControls();

        // Buttons are events: "when Jump is performed, call TryJump".
        controls.Gameplay.Jump.performed += ctx => TryJump();
        controls.Gameplay.Pause.performed += ctx => SetPaused(true);
        controls.Gameplay.ToggleIK.performed += ctx =>
        {
            if (headLook == null) return;
            headLook.useIK = !headLook.useIK;
            Debug.Log("Head IK " + (headLook.useIK ? "ON" : "OFF"));
        };

        // The SAME keys in the Pause map mean something else (S2).
        controls.Pause.Resume.performed += ctx => SetPaused(false);
        controls.Pause.Restart.performed += ctx => { Respawn(); SetPaused(false); };

        // S1: log it whenever we switch between keyboard and gamepad, so you can
        // see in the Console that both control schemes drive the same actions.
        controls.Gameplay.Move.performed += ctx =>
        {
            string device = ctx.control.device is Gamepad ? "Gamepad" : "Keyboard&Mouse";
            if (device != lastDevice) Debug.Log("Control scheme in use: " + device);
            lastDevice = device;
        };
    }

    // The #2 silent failure from the lecture: forgetting to Enable() the map.
    private void OnEnable()  { controls.Gameplay.Enable(); }
    private void OnDisable() { controls.Gameplay.Disable(); controls.Pause.Disable(); }

    private void Update()
    {
        if (paused) return;

        // Continuous values are read every frame.
        moveInput = controls.Gameplay.Move.ReadValue<Vector2>();
        sprintHeld = controls.Gameplay.Sprint.IsPressed();

        // --- horizontal movement, relative to where the camera looks ---
        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 dir = forward * moveInput.y + right * moveInput.x;
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        float targetSpeed = sprintHeld ? runSpeed : walkSpeed;
        Vector3 horizontal = dir * targetSpeed;

        // Face the way we're walking.
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        // --- gravity ---
        if (cc.isGrounded)
        {
            lastGroundedTime = Time.time;
            if (verticalVelocity < 0f) verticalVelocity = -2f;  // keep us pressed to the floor
        }
        verticalVelocity += gravity * Time.deltaTime;

        // --- ride moving platforms: add whatever the platform under us moved this frame ---
        Vector3 platformDelta = Vector3.zero;
        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hit, 0.4f))
        {
            MovingPlatform platform = hit.collider.GetComponent<MovingPlatform>();
            if (platform != null) platformDelta = platform.Delta;
        }

        Vector3 motion = (horizontal + Vector3.up * verticalVelocity) * Time.deltaTime + platformDelta;
        cc.Move(motion);

        if (transform.position.y < fallLimitY) Respawn();

        // --- feed the Animator (M3, S3) ---
        bool grounded = Time.time - lastGroundedTime < 0.15f;
        // Use OUR walking speed, not cc.velocity: cc.velocity also contains the
        // moving platform, and we don't want to "walk" while standing on it.
        // (Found this one while testing - the bot was moonwalking on the platform.)
        // The last two arguments DAMP the value, so the blend tree slides
        // smoothly instead of snapping when you let go of the key.
        animator.SetFloat(SpeedHash, horizontal.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool(GroundedHash, grounded);
        animator.SetFloat(VerticalSpeedHash, verticalVelocity);
    }

    private void TryJump()
    {
        bool grounded = Time.time - lastGroundedTime < 0.15f;
        if (!grounded || paused) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);  // v = sqrt(2gh)
        lastGroundedTime = -1f;                                     // we're in the air now
        animator.SetTrigger(JumpHash);
    }

    private void SetPaused(bool value)
    {
        paused = value;
        // Swap action maps: only ONE of them listens at a time (S2).
        if (paused) { controls.Gameplay.Disable(); controls.Pause.Enable(); }
        else        { controls.Pause.Disable();    controls.Gameplay.Enable(); }
        Time.timeScale = paused ? 0f : 1f;
        // No pause menu yet (that's Jam 4): the frozen game IS the feedback,
        // and the Console tells you which map is active.
        Debug.Log(paused ? "Paused - action map: Pause (Esc = resume, Space = restart)" : "Resumed - action map: Gameplay");
    }

    public void Respawn()
    {
        // A CharacterController ignores teleports while it's enabled.
        cc.enabled = false;
        transform.position = spawnPoint;
        cc.enabled = true;
        verticalVelocity = 0f;
    }
}
