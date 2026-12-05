using System.Collections;
using System.Reflection;
using UnityEngine;

// =====================================================================
//  PuzzleAutopilot  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Solves the puzzle room by itself, so DemoRecorder can film an 80 s
//  demo video. Start it from the menu: Demo > Record 80 s gameplay video.
//
//  Our movers read the OLD Input class (Input.GetAxis), and a script
//  can't fake key presses there. So the autopilot hands the players the
//  same values a keyboard would:
//    * Rigidbody player -> we fill its "input" field (what GetAxis gives)
//    * CC player        -> we call cc.Move() with the mover's own speed
//  Those fields are private, so we reach them with reflection. That's OK
//  for a tool like this one, but don't do it in game code.
// =====================================================================
public class PuzzleAutopilot : MonoBehaviour
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

    private PlayerSwitcher switcher;
    private GameObject rbPlayer, ccPlayer;
    private PlayerRigidbodyMover rbMover;
    private Rigidbody rb;
    private CharacterController cc;
    private float ccSpeed;
    private BlockSpawner spawner;

    private Vector3 wish;          // where we "hold the stick", length 0..1
    private bool jump;             // "press Space" once
    private float clock;           // seconds since the demo started

    // ------------------------------------------------------------ start-up
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
#if UNITY_EDITOR
        int mode = UnityEditor.SessionState.GetInt("Demo.Mode", 0);
        if (mode == 0) return;
        UnityEditor.SessionState.SetInt("Demo.Mode", 0);

        var go = new GameObject("Demo Autopilot");
        go.AddComponent<PuzzleAutopilot>();
        go.AddComponent<DemoRecorder>().record = mode == 2;
#endif
    }

    private void Start()
    {
        switcher = FindFirstObjectByType<PlayerSwitcher>();
        rbPlayer = (GameObject)typeof(PlayerSwitcher).GetField("rigidbodyPlayer", Private).GetValue(switcher);
        ccPlayer = (GameObject)typeof(PlayerSwitcher).GetField("characterControllerPlayer", Private).GetValue(switcher);
        rbMover = rbPlayer.GetComponent<PlayerRigidbodyMover>();
        rb = rbPlayer.GetComponent<Rigidbody>();
        cc = ccPlayer.GetComponent<CharacterController>();
        ccSpeed = (float)typeof(PlayerCharacterControllerMover).GetField("speed", Private).GetValue(ccPlayer.GetComponent<PlayerCharacterControllerMover>());
        spawner = FindFirstObjectByType<BlockSpawner>();

        StartCoroutine(Run());
    }

    // ------------------------------------------------------------ the demo, step by step
    private IEnumerator Run()
    {
        yield return Wait(1.5f);

        // M1: both players, Tab to switch (blue <-> orange)
        Log("Tab: switch players");
        SwitchPlayer(); yield return Wait(1.5f);
        SwitchPlayer(); yield return Wait(1f);

        // B3: R destroys the light block and spawns a fresh one
        Log("R: respawn the light block");
        RespawnBlock(); yield return Wait(1.5f);

        // M4: walk straight through a bush (Decoration layer collides with nothing)
        Log("walk through a bush");
        yield return Go(new Vector3(-3f, 0, -5f), 0.4f, 5f);
        yield return Go(new Vector3(-4.2f, 0, -7f), 0.3f, 4f);

        // S3: hop onto the spring platform and let it bounce
        Log("jump onto the spring platform");
        yield return Wait(0.3f);
        wish = Vector3.left; yield return Wait(0.35f);
        jump = true;
        yield return Wait(0.6f);
        yield return Go(new Vector3(-7f, 0, -7f), 0.3f, 2f);
        yield return Wait(2f);

        // S4 part 1: push the light block onto plate A
        Log("push the light block onto plate A");
        yield return Go(new Vector3(-5.5f, 0, -4.5f), 0.4f, 4f);
        yield return Push(LightBlock, new Vector3(-5f, 0, 4.2f), 0.6f, 12f);
        yield return Wait(1f);

        // B2: smash the breakable plank with the Rigidbody player
        Log("smash the plank");
        yield return Go(new Vector3(-7f, 0, 6.5f), 0.5f, 3f);      // round the block, don't bump it
        yield return Go(new Vector3(-2f, 0, 6.5f), 0.6f, 4f);
        yield return Go(new Vector3(-0.5f, 0, -1f), 0.6f, 5f);
        yield return Go(new Vector3(1f, 0, -8f), 0.4f, 5f);
        yield return ChargeUntilPlankBreaks(4f);
        yield return Go(new Vector3(2.5f, 0, -8f), 0.4f, 3f);   // back off, the plank falls into the alcove
        yield return Wait(0.5f);
        Log($"plank now at {GameObject.Find("BreakablePlank").transform.position:F1}, player {Player.position:F1}");

        // M1 again: the CC player pushes the heavy crate (the Rigidbody one can't)
        Log($"light block {LightBlock().position:F2}");
        Log("switch to the CharacterController player");
        SwitchPlayer(); yield return Wait(1f);

        Transform heavy = HeavyBlock();
        Log("push the heavy crate out of the alcove");
        yield return Go(new Vector3(heavy.position.x - 2f, 0, -6.5f), 0.3f, 4f);
        yield return Go(new Vector3(heavy.position.x + 1.5f, 0, -6.5f), 0.3f, 4f);
        yield return Push(HeavyBlock, new Vector3(3f, 0, -8f), 0.75f, 10f);
        Log("push the heavy crate onto plate B");
        // walk round the crate's north side to get behind it (south)
        yield return Go(new Vector3(4.6f, 0, -6.2f), 0.3f, 3f);
        yield return Go(new Vector3(1.2f, 0, -6.2f), 0.3f, 3f);
        yield return Go(new Vector3(1.2f, 0, -9.5f), 0.3f, 3f);
        yield return Go(new Vector3(heavy.position.x, 0, -9.5f), 0.2f, 3f);
        yield return Push(HeavyBlock, new Vector3(4.7f, 0, 4.2f), 0.75f, 16f);
        yield return Wait(1.5f);

        // S2: the gate swings open on its HingeJoint -> collect the orb
        Log("through the gate to the orb");
        yield return Go(new Vector3(1.2f, 0, 8.5f), 0.3f, 6f);
        yield return Go(new Vector3(1.2f, 0, 13f), 0.3f, 4f);
        yield return Go(new Vector3(0f, 0, 15.5f), 0.2f, 3f);
        foreach (var plate in FindObjectsByType<PressurePlate>(FindObjectsSortMode.None))
            Log($"{plate.name} pressed: {plate.IsPressed}");
        Log("done");
        wish = Vector3.zero;

        // whatever time is left: back to the blue player, hop around the goal room
        yield return Wait(1f);
        SwitchPlayer();
        while (true)
        {
            yield return Wait(1.2f);
            jump = true;
        }
    }

    // ------------------------------------------------------------ feeding the players
    private Transform Player => rbPlayer.activeSelf ? rbPlayer.transform : ccPlayer.transform;
    private bool UsingRigidbody => rbPlayer.activeSelf;

    private void Update()
    {
        clock += Time.deltaTime;
        if (!UsingRigidbody && cc.enabled)
            cc.Move(wish * ccSpeed * Time.deltaTime);   // the mover adds gravity on its own
    }

    // LateUpdate runs AFTER the mover's Update has read the (empty) keyboard,
    // so our value is the one its next FixedUpdate uses.
    private void LateUpdate()
    {
        if (!UsingRigidbody) return;
        typeof(PlayerRigidbodyMover).GetField("input", Private).SetValue(rbMover, wish);
        if (jump)
        {
            typeof(PlayerRigidbodyMover).GetField("jumpRequested", Private).SetValue(rbMover, true);
            jump = false;
        }
    }

    private void SwitchPlayer()   // the same thing PlayerSwitcher does on Tab
    {
        var field = typeof(PlayerSwitcher).GetField("usingRigidbody", Private);
        bool nowRigidbody = !(bool)field.GetValue(switcher);
        field.SetValue(switcher, nowRigidbody);
        typeof(PlayerSwitcher).GetMethod("Activate", Private).Invoke(switcher,
            nowRigidbody ? new object[] { rbPlayer, ccPlayer } : new object[] { ccPlayer, rbPlayer });
    }

    private void RespawnBlock()   // the same thing BlockSpawner does on R
    {
        var current = typeof(BlockSpawner).GetField("currentBlock", Private);
        var prefab = (GameObject)typeof(BlockSpawner).GetField("blockPrefab", Private).GetValue(spawner);
        var point = (Transform)typeof(BlockSpawner).GetField("spawnPoint", Private).GetValue(spawner);
        if (current.GetValue(spawner) is GameObject old && old != null) Destroy(old);
        current.SetValue(spawner, Instantiate(prefab, point.position, point.rotation));
        Debug.Log("Spawned a fresh block.");
    }

    private Transform LightBlock() => FindBlock(heavy: false);
    private Transform HeavyBlock() => FindBlock(heavy: true);

    private static Transform FindBlock(bool heavy)
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("Pushable"))
            if ((go.transform.localScale.x > 1.3f) == heavy) return go.transform;
        return null;
    }

    // ------------------------------------------------------------ small movement helpers
    private IEnumerator Wait(float seconds)
    {
        float end = clock + seconds;
        while (clock < end) yield return null;
    }

    private Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    // Walk to a point and stop there. The Rigidbody has momentum, so we
    // also "steer against" its velocity to brake in time.
    private IEnumerator Go(Vector3 target, float radius, float timeout)
    {
        float end = clock + timeout;
        while (clock < end)
        {
            Vector3 to = Flat(target - Player.position);
            if (to.magnitude < radius) break;
            Vector3 brake = UsingRigidbody ? Flat(rb.linearVelocity) * 0.25f : Vector3.zero;
            wish = Vector3.ClampMagnitude(to * 0.8f - brake, 1f);
            yield return null;
        }
        wish = Vector3.zero;
    }

    // Run full speed at the plank until its FixedJoint snaps.
    private IEnumerator ChargeUntilPlankBreaks(float timeout)
    {
        var plank = GameObject.Find("BreakablePlank");
        float end = clock + timeout;
        wish = Vector3.right;
        while (clock < end && plank.GetComponent<FixedJoint>() != null) yield return null;
        yield return Wait(0.4f);                 // follow through, so the plank falls over
        wish = Vector3.zero;
    }

    // Push a block until its centre reaches "target". If we're not standing
    // behind it, first walk around to the side and then behind it.
    private IEnumerator Push(System.Func<Transform> block, Vector3 target, float half, float timeout)
    {
        float end = clock + timeout;
        float nextLog = clock;
        while (clock < end)
        {
            Vector3 b = Flat(block().position);
            if (clock >= nextLog) { nextLog += 1f; Log($"  push: block {b:F1} player {Flat(Player.position):F1} wish {wish:F1}"); }
            Vector3 d = Flat(target) - b;
            if (d.magnitude < 0.35f) break;
            d.Normalize();

            Vector3 rel = Flat(Player.position) - b;
            float along = Vector3.Dot(rel, d);               // negative = behind the block
            Vector3 side = rel - d * along;                  // sideways offset from the push line

            if (along > -half - 0.2f || side.magnitude > 0.6f)
            {
                // Not behind it: go round. Side point first, so we don't push it the wrong way.
                Vector3 sideDir = side.magnitude > 0.05f ? side.normalized : Vector3.Cross(Vector3.up, d);
                Vector3 sidePoint = b + sideDir * (half + 1.1f);
                Vector3 behind = b - d * (half + 0.9f);
                bool besideAlready = along < 0.3f && side.magnitude > half + 0.8f;
                Vector3 goal = (along > -half - 0.2f && !besideAlready) ? sidePoint : behind;
                Vector3 to = Flat(goal - Player.position);
                Vector3 brake = UsingRigidbody ? Flat(rb.linearVelocity) * 0.25f : Vector3.zero;
                wish = Vector3.ClampMagnitude(to * 1.2f - brake, 1f);
            }
            else
            {
                // Behind it: push, and correct any sideways drift. Slow down near the end.
                float dist = Vector3.Distance(Flat(target), b);
                float speed = Mathf.Clamp(dist * 0.6f, 0.35f, UsingRigidbody ? 0.7f : 1f);
                wish = (d - side * 2.5f).normalized * speed;
            }
            yield return null;
        }
        wish = Vector3.zero;
        string plates = "";
        foreach (var plate in FindObjectsByType<PressurePlate>(FindObjectsSortMode.None)) plates += $" {plate.name}={plate.IsPressed}";
        Log($"block at {block().position:F1},{plates}");
    }

    private void Log(string message) => Debug.Log($"[Demo {clock:F1}s] {message}");
}
