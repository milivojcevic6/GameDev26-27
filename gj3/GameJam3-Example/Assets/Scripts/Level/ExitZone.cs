using UnityEngine;

// =====================================================================
//  ExitZone  - behind the exit door. Reach it and you've escaped.
// =====================================================================
public class ExitZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Debug.Log("YOU ESCAPED!");
    }
}
