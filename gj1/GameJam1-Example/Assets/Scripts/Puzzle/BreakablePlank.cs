using UnityEngine;

// =====================================================================
//  BreakablePlank  (rubric S3 second joint type + B2 breakable joint)
// ---------------------------------------------------------------------
//  The plank is welded to the world with a FixedJoint. In the
//  Inspector we set the joint's "Break Force" to a finite number.
//  Hit it hard enough (Rigidbody player at full speed!) and Unity
//  removes the joint and calls OnJointBreak on this object.
//
//  The CharacterController player can't break it - it doesn't apply
//  real forces. That's exactly why the level needs both players.
// =====================================================================
public class BreakablePlank : MonoBehaviour
{
    [SerializeField] private Color brokenColor = new Color(0.35f, 0.25f, 0.15f);

    // Unity calls this automatically - the name has to match exactly.
    private void OnJointBreak(float breakForce)
    {
        Debug.Log($"Plank snapped! Force on the joint was {breakForce:F0} N");
        GetComponent<Renderer>().material.color = brokenColor;
    }
}
