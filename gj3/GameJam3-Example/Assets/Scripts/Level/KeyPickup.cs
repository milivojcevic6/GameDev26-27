using UnityEngine;
using UnityEngine.Events;

// =====================================================================
//  KeyPickup  (rubric S1 - one event, several listeners)
// ---------------------------------------------------------------------
//  The key doesn't know about the door, the alarm or the enemy. It only
//  says "I was picked up!". Who reacts is wired in the Inspector, under
//  "On Picked Up":
//     1. Exit Door        -> SlidingDoor.Open()
//     2. Alarm Light      -> AlarmLight.TurnOn()
//     3. Enemy - Stalker  -> EnemyAI.HearAlarm()
//  Want a sound too? Click + and drag in an AudioSource -> Play().
//  No code change needed - that's the whole point of events.
// =====================================================================
public class KeyPickup : MonoBehaviour
{
    public UnityEvent onPickedUp = new UnityEvent();   // "= new" so it also works when added from code

    private void Update()
    {
        transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);   // spin so it catches the eye
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Key picked up!");
        onPickedUp.Invoke();
        Destroy(gameObject);
    }
}
