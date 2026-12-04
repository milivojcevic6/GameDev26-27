using UnityEngine;

// =====================================================================
//  FollowCamera  (rubric M3 - hand-scripted, no Cinemachine)
// ---------------------------------------------------------------------
//  Sits at a fixed offset above/behind the player and smoothly
//  slides after it. We use LateUpdate because it runs AFTER all the
//  Update() calls, i.e. after the player already moved this frame.
//  -> no jitter, the camera never "lags one frame behind".
// =====================================================================
public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -6f);  // high + steep so walls don't hide the player
    [SerializeField] private float smooth = 5f;   // higher = snappier

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 goal = target.position + offset;
        // Lerp a little bit every frame = smooth "catch up" motion.
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
        transform.LookAt(target);
    }
}
