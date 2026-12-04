using UnityEngine;

// =====================================================================
//  Checkpoint  (rubric S2)
// ---------------------------------------------------------------------
//  Walk through it and it becomes your respawn point. When an enemy
//  catches you, PlayerController.Respawn() puts you back HERE instead
//  of restarting the whole scene.
// =====================================================================
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Light glow;             // lights up when reached
    [SerializeField] private Color reachedColor = new Color(0.3f, 1f, 0.4f);

    private bool reached;

    private void OnTriggerEnter(Collider other)
    {
        if (reached || !other.CompareTag("Player")) return;

        other.GetComponent<PlayerController>().SetCheckpoint(transform.position);
        reached = true;
        if (glow != null) { glow.color = reachedColor; glow.intensity *= 2f; }
        Debug.Log("Checkpoint reached.");
    }
}
