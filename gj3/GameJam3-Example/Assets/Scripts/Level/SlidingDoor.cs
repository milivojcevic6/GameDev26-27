using UnityEngine;

// =====================================================================
//  SlidingDoor  (rubric S3 - carving NavMesh Obstacle)
// ---------------------------------------------------------------------
//  The door has a NavMeshObstacle with "Carve" ticked. While the door is
//  closed it cuts a hole in the NavMesh, so enemies plan a path AROUND
//  it (through the other doorway) instead of walking into it.
//  When it slides open, the hole disappears and the short way is back.
//
//  Used twice:
//    - the side door: the player toggles it with E / gamepad X
//    - the exit door: locked, opened by the key's event (S1)
// =====================================================================
public class SlidingDoor : MonoBehaviour
{
    [SerializeField] private Vector3 openOffset = new Vector3(2f, 0f, 0f);  // where it slides to
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool startOpen = true;

    [Header("Player can use it?")]
    [SerializeField] private PlayerController player;   // leave empty for a locked door
    [SerializeField] private float useDistance = 2.5f;

    private Vector3 closedPosition;
    private bool open;

    private void Start()
    {
        closedPosition = transform.position;
        open = startOpen;
        if (open) transform.position = closedPosition + openOffset;

        if (player != null)
            player.Controls.Gameplay.Interact.performed += ctx => TryToggle();
    }

    private void Update()
    {
        Vector3 target = open ? closedPosition + openOffset : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    private void TryToggle()
    {
        if (Vector3.Distance(player.transform.position, closedPosition) > useDistance) return;
        open = !open;
        Debug.Log(open ? "Door opened." : "Door closed - the NavMesh is carved, enemies go around.");
    }

    public void Open() => open = true;
    public void Close() => open = false;
}
