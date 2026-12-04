using UnityEngine;

// =====================================================================
//  PlayerRigidbodyMover  (rubric M1 + M2 + M5)
// ---------------------------------------------------------------------
//  Version #1 of our movement: we DON'T move the capsule ourselves.
//  We just push it with forces and let the physics engine decide where
//  it ends up. That's why it feels a bit "floaty" and has momentum,
//  but it can also shove blocks and smash the breakable plank.
//
//  Golden rule from the lecture:
//      read input in Update()  ->  apply physics in FixedUpdate()
// =====================================================================
[RequireComponent(typeof(Rigidbody))]
public class PlayerRigidbodyMover : MonoBehaviour
{
    // [SerializeField] private = visible in the Inspector, but other scripts
    // can't mess with it. Try changing moveForce while in Play mode (M5)!
    [SerializeField] private float moveForce = 25f;     // how hard we push the capsule
    [SerializeField] private float maxSpeed = 6f;       // so we don't accelerate forever
    [SerializeField] private float jumpImpulse = 5f;    // one-time kick upwards
    [SerializeField] private float groundCheckDistance = 1.1f; // capsule is 2 tall -> 1 + a little

    private Rigidbody rb;
    private Vector3 input;        // filled in Update, used in FixedUpdate
    private bool jumpRequested;   // "remember" the jump until the next physics step

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // A capsule with physics would happily tip over and roll away.
        // Freezing rotation keeps it standing up like a little character.
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // Legacy Input Manager (M2). "Horizontal" = A/D or arrows, "Vertical" = W/S.
        // GetAxis is smoothed between -1 and 1, also works with a gamepad stick.
        input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        // GetButtonDown is true only in the ONE frame the key went down.
        // FixedUpdate may not run that frame, so we store it in a bool.
        if (Input.GetButtonDown("Jump"))
            jumpRequested = true;
    }

    private void FixedUpdate()
    {
        // Push the capsule in the input direction. ForceMode.Force is
        // "continuous push", scaled by mass - like a real push.
        rb.AddForce(input * moveForce, ForceMode.Force);

        // Clamp only the horizontal speed - we still want gravity to work freely.
        Vector3 flat = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flat.magnitude > maxSpeed)
        {
            flat = flat.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(flat.x, rb.linearVelocity.y, flat.z);
        }

        if (jumpRequested)
        {
            // Simple ground check: is there something right under our feet?
            if (Physics.Raycast(transform.position, Vector3.down, groundCheckDistance))
                rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            jumpRequested = false;
        }
    }
}
