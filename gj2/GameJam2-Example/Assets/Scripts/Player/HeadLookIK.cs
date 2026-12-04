using UnityEngine;

// =====================================================================
//  HeadLookIK  (rubric B1 - humanoid IK)
// ---------------------------------------------------------------------
//  Makes the character's head (and a bit of the body) turn towards an
//  interesting object when it's close. Press I / gamepad Y to switch it
//  off and on, so you can show the difference in the demo.
//
//  Two things must be true for OnAnimatorIK to be called:
//    1. this script sits on the SAME GameObject as the Animator
//    2. the Animator layer has "IK Pass" ticked
// =====================================================================
[RequireComponent(typeof(Animator))]
public class HeadLookIK : MonoBehaviour
{
    public bool useIK = true;

    [SerializeField] private Transform lookTarget;
    [SerializeField] private float lookRange = 7f;      // start looking when this close
    [SerializeField] private float blendSpeed = 3f;     // fade in/out instead of snapping

    private Animator animator;
    private float weight;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (lookTarget == null) return;

        bool inRange = Vector3.Distance(transform.position, lookTarget.position) < lookRange;
        float goal = (useIK && inRange) ? 1f : 0f;
        weight = Mathf.MoveTowards(weight, goal, blendSpeed * Time.deltaTime);

        // weight, bodyWeight, headWeight, eyesWeight, clampWeight
        animator.SetLookAtWeight(weight, 0.3f, 1f, 1f, 0.6f);
        animator.SetLookAtPosition(lookTarget.position);
    }
}
