using UnityEngine;

// =====================================================================
//  PlayerCharacterControllerMover  (rubric M1 + M2 + M5)
// ---------------------------------------------------------------------
//  Version #2 of the SAME movement. This time WE decide where the
//  capsule goes and the CharacterController only stops us at walls.
//  No forces, no momentum, no automatic gravity -> crisp control.
//
//  Everything happens in Update(), because CharacterController is NOT
//  part of the physics simulation.
// =====================================================================
[RequireComponent(typeof(CharacterController))]
public class PlayerCharacterControllerMover : MonoBehaviour
{
    [SerializeField] private float speed = 5f;          // metres per second
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;      // we have to do gravity ourselves with Move()
    [SerializeField] private float pushPower = 2f;      // how hard we nudge pushable blocks

    private CharacterController cc;
    private float verticalVelocity;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Same legacy input as the Rigidbody version (M2)...
        Vector3 dir = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        // ...but now we build the velocity ourselves.
        if (cc.isGrounded)
        {
            verticalVelocity = -1f; // small push down keeps us "glued" to the floor
            if (Input.GetButtonDown("Jump"))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // classic jump formula
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = dir * speed + Vector3.up * verticalVelocity;

        // Move() = "try to go here, stop if you hit something".
        // (SimpleMove would add gravity for us, but it can't jump.)
        cc.Move(velocity * Time.deltaTime);
    }

    // A CharacterController doesn't push Rigidbodies on its own.
    // This little bit of "extra code" (see the PDF) lets us nudge blocks,
    // but only things on the Pushable layer - NOT the breakable plank.
    // That's the trade-off students should notice in the demo!
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;
        if (hit.gameObject.layer != LayerMask.NameToLayer("Pushable")) return;
        if (hit.moveDirection.y < -0.3f) return; // don't push things we stand on

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
        body.linearVelocity = pushDir * pushPower;
    }
}
