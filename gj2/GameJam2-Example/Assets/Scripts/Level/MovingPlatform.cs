using UnityEngine;

// =====================================================================
//  MovingPlatform  (platformer must-have: something that moves)
// ---------------------------------------------------------------------
//  Slides back and forth between its start position and an offset.
//  It also remembers how far it moved this frame (Delta) so the player
//  can ride along - a CharacterController isn't carried automatically.
// =====================================================================
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 travel = new Vector3(0f, 0f, 7f);  // how far to move
    [SerializeField] private float cycleTime = 4f;                       // seconds for one trip there

    public Vector3 Delta { get; private set; }

    private Vector3 start;
    private Vector3 lastPosition;

    private void Start()
    {
        start = transform.position;
        lastPosition = start;
    }

    private void Update()
    {
        // PingPong goes 0 -> 1 -> 0 -> 1 ...  SmoothStep eases at both ends.
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.time / cycleTime, 1f));
        transform.position = start + travel * t;

        Delta = transform.position - lastPosition;
        lastPosition = transform.position;
    }
}
