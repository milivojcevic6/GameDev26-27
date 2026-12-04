using UnityEngine;

// =====================================================================
//  Flashlight  - the survival horror resource
// ---------------------------------------------------------------------
//  A Spot Light parented to the player. It drains its battery while it's
//  on, and starts to flicker when the battery is almost empty. Batteries
//  (BatteryPickup.cs) top it up. Press F / gamepad Y to switch it.
//
//  Scarce resource + darkness = the player has to think about where to go.
// =====================================================================
public class Flashlight : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Light spot;
    [SerializeField] private float secondsPerBattery = 90f;   // a full battery lasts this long

    [Range(0f, 1f)] public float charge = 1f;

    private float fullIntensity;
    private bool on = true;

    public bool IsOn => on && charge > 0f;

    private void Start()
    {
        fullIntensity = spot.intensity;
        player.Controls.Gameplay.Flashlight.performed += ctx => on = !on;
    }

    private void Update()
    {
        if (IsOn) charge = Mathf.Max(0f, charge - Time.deltaTime / secondsPerBattery);

        float intensity = IsOn ? fullIntensity : 0f;

        // Below 20 % the light starts flickering. Cheap, and very effective.
        if (IsOn && charge < 0.2f && Random.value < 0.08f)
            intensity *= Random.Range(0.1f, 0.6f);

        spot.intensity = intensity;
    }

    public void AddCharge(float amount) => charge = Mathf.Clamp01(charge + amount);
}
