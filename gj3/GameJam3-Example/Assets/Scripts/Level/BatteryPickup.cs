using UnityEngine;

// =====================================================================
//  BatteryPickup  - scarce resource for the flashlight
// =====================================================================
public class BatteryPickup : MonoBehaviour
{
    [SerializeField] private float charge = 0.5f;   // half a battery

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        other.GetComponentInChildren<Flashlight>().AddCharge(charge);
        Debug.Log("Battery +" + Mathf.RoundToInt(charge * 100) + " %");
        Destroy(gameObject);
    }
}
