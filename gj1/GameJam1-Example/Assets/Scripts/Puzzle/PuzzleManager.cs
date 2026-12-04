using UnityEngine;

// =====================================================================
//  PuzzleManager  (rubric S4 multi-element logic + S2 hinge as gameplay)
// ---------------------------------------------------------------------
//  Checks ALL the plates. Only when every single one is pressed do we
//  open the gate. Take a block off -> the gate swings shut again.
//
//  The gate is a HingeJoint with "Use Spring" turned on. We don't
//  rotate it by hand - we just move the spring's target angle and the
//  physics engine swings the door there for us.
// =====================================================================
public class PuzzleManager : MonoBehaviour
{
    // An array shown in the Inspector: drag your plates in, any number.
    [SerializeField] private PressurePlate[] plates;
    [SerializeField] private HingeJoint gateHinge;
    [SerializeField] private float openAngle = -90f;   // negative = swings away from the room
    [SerializeField] private float closedAngle = 0f;

    private bool wasSolved;

    private void Update()
    {
        bool solved = AllPlatesPressed();
        if (solved == wasSolved) return;   // nothing changed, nothing to do

        wasSolved = solved;
        Debug.Log(solved ? "All plates pressed - gate opening!" : "A plate was released - gate closing.");

        // JointSpring is a struct: copy it, change it, assign it back.
        JointSpring spring = gateHinge.spring;
        spring.targetPosition = solved ? openAngle : closedAngle;
        gateHinge.spring = spring;

        // A sleeping Rigidbody ignores the new target until something wakes it.
        gateHinge.GetComponent<Rigidbody>().WakeUp();
    }

    private bool AllPlatesPressed()
    {
        foreach (PressurePlate plate in plates)
        {
            if (!plate.IsPressed) return false;
        }
        return plates.Length > 0;
    }
}
