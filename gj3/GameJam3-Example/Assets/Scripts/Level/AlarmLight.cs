using UnityEngine;

// =====================================================================
//  AlarmLight  - one of the listeners of the key's event (S1)
// ---------------------------------------------------------------------
//  Off at the start. TurnOn() makes it pulse red, so the moment you grab
//  the key the whole room changes mood.
// =====================================================================
[RequireComponent(typeof(Light))]
public class AlarmLight : MonoBehaviour
{
    [SerializeField] private float maxIntensity = 25f;
    [SerializeField] private float pulseSpeed = 4f;

    private Light lamp;
    private bool on;

    private void Awake()
    {
        lamp = GetComponent<Light>();
        lamp.intensity = 0f;
    }

    public void TurnOn() => on = true;

    private void Update()
    {
        if (on) lamp.intensity = maxIntensity * (0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed));
    }
}
