using UnityEngine;

// =====================================================================
//  PlayerSwitcher  (rubric M1: "both playable with a toggle key")
// ---------------------------------------------------------------------
//  We keep two capsules in the scene - one Rigidbody, one
//  CharacterController - and only one is active at a time.
//  Press TAB: the other one appears exactly where we were standing,
//  and the camera starts following it. The two capsules have different
//  colours (blue = Rigidbody, orange = CharacterController), so you can
//  see which one you are, and the Console logs every switch.
// =====================================================================
public class PlayerSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject rigidbodyPlayer;
    [SerializeField] private GameObject characterControllerPlayer;
    [SerializeField] private FollowCamera followCamera;
    [SerializeField] private KeyCode switchKey = KeyCode.Tab;

    private bool usingRigidbody = true;

    private void Start()
    {
        Activate(rigidbodyPlayer, characterControllerPlayer);
    }

    private void Update()
    {
        // GetKeyDown(KeyCode) is also part of the legacy Input class.
        if (!Input.GetKeyDown(switchKey)) return;

        usingRigidbody = !usingRigidbody;
        if (usingRigidbody) Activate(rigidbodyPlayer, characterControllerPlayer);
        else                Activate(characterControllerPlayer, rigidbodyPlayer);
    }

    private void Activate(GameObject on, GameObject off)
    {
        // Spawn the new capsule where the old one was standing.
        if (off.activeSelf)
        {
            // A CharacterController overrides transform changes while enabled,
            // so we teleport BEFORE activating it.
            on.transform.position = off.transform.position;
        }
        off.SetActive(false);
        on.SetActive(true);

        followCamera.SetTarget(on.transform);
        Debug.Log("Now playing: " + (usingRigidbody ? "RIGIDBODY (forces, FixedUpdate)" : "CHARACTER CONTROLLER (Move, Update)"));
    }
}
