using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// =====================================================================
//  GamepadAutopilot  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Base class for the demo autopilots. It adds a VIRTUAL gamepad to the
//  Input System and "holds the stick / presses the buttons" on it.
//  The game can't tell the difference: the player script still reads
//  everything through the generated PlayerControls class, exactly as
//  with a real pad. (That's also how Input System tests work.)
// =====================================================================
public abstract class GamepadAutopilot : MonoBehaviour
{
    protected Transform player;
    protected CharacterController playerCC;
    protected float clock;                 // demo time, keeps running while the game is paused

    private Gamepad pad;
    private Vector3 wish;                  // world direction we want to walk, length 0..1
    private bool sprint;
    private GamepadButton? tap;            // a button to press for one frame
    private int tapFrames;

    protected abstract IEnumerator Run();

    protected virtual void Start()
    {
        pad = InputSystem.AddDevice<Gamepad>("Demo Gamepad");
        player = GameObject.FindWithTag("Player").transform;
        playerCC = player.GetComponent<CharacterController>();
        StartCoroutine(Run());
    }

    private void OnDestroy()
    {
        if (pad != null) InputSystem.RemoveDevice(pad);
    }

    private void Update()
    {
        // captureDeltaTime is fixed while recording, and it keeps ticking when timeScale = 0.
        clock += Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;

        // World direction -> stick, relative to the camera (the player script does the reverse).
        Transform cam = Camera.main.transform;
        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        var stick = new Vector2(Vector3.Dot(wish, right), Vector3.Dot(wish, fwd));

        var state = new GamepadState { leftStick = Vector2.ClampMagnitude(stick, 1f) };
        if (sprint) state = state.WithButton(GamepadButton.LeftStick);
        if (tap.HasValue)
        {
            if (tapFrames-- > 0) state = state.WithButton(tap.Value);
            else tap = null;
        }
        InputSystem.QueueStateEvent(pad, state);
    }

    // ------------------------------------------------------------ building blocks for Run()
    protected void Log(string message) => Debug.Log($"[Demo {clock:F1}s] {message}");

    protected static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    protected void Hold(Vector3 worldDirection, bool run = false) { wish = Vector3.ClampMagnitude(Flat(worldDirection), 1f); sprint = run; }

    protected void Release() { wish = Vector3.zero; sprint = false; }

    protected IEnumerator Press(GamepadButton button)
    {
        tap = button;
        tapFrames = 2;
        yield return Wait(0.15f);
    }

    protected IEnumerator Wait(float seconds)
    {
        float end = clock + seconds;
        while (clock < end) yield return null;
    }

    // Walk (or run) to a point on the ground and stop there.
    protected IEnumerator Go(Vector3 target, bool run = false, float radius = 0.3f, float timeout = 8f)
    {
        float end = clock + timeout;
        while (clock < end)
        {
            Vector3 to = Flat(target - player.position);
            if (to.magnitude < radius) break;
            Hold(to.magnitude < 1f ? to : to.normalized, run);
            yield return null;
        }
        Release();
    }
}
