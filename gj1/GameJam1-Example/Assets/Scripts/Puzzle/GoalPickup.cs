using UnityEngine;

// =====================================================================
//  GoalPickup  (end of the puzzle + another Destroy for B3)
// ---------------------------------------------------------------------
//  A spinning golden orb behind the gate. Walk into it and it's
//  consumed - the puzzle is solved.
// =====================================================================
public class GoalPickup : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 90f;   // degrees per second

    private void Update()
    {
        // Pure visuals -> frame logic -> Update, not FixedUpdate (M5).
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Puzzle solved!");
        Destroy(gameObject);
    }
}
