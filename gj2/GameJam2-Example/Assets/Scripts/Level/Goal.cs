using UnityEngine;

// =====================================================================
//  Goal  - the shiny gem at the top. Touch it to finish the level.
//  (A "LEVEL COMPLETE" screen is Jam 4 material. Here the gem simply
//  disappears and the Console says you made it.)
// =====================================================================
public class Goal : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private float bobHeight = 0.25f;

    private Vector3 start;

    private void Start() { start = transform.position; }

    private void Update()
    {
        // Pure decoration: spin and bob so it's obvious where to go.
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = start + Vector3.up * Mathf.Sin(Time.time * 2f) * bobHeight;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Debug.Log("LEVEL COMPLETE!");
        Destroy(gameObject);
    }
}
