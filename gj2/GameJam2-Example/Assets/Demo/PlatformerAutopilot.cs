using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

// =====================================================================
//  PlatformerAutopilot  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Plays "Bot Hop" by itself for the 80 s demo video, with a virtual
//  gamepad (see GamepadAutopilot). Demo > Record 80 s gameplay video.
//  Order: head IK on/off, pause map, the jumps, the moving platform
//  (vista camera), the stairs, the gem, and pause -> restart at the end.
// =====================================================================
public class PlatformerAutopilot : GamepadAutopilot
{
    private Transform movingPlatform;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
#if UNITY_EDITOR
        int mode = UnityEditor.SessionState.GetInt("Demo.Mode", 0);
        if (mode == 0) return;
        UnityEditor.SessionState.SetInt("Demo.Mode", 0);

        var go = new GameObject("Demo Autopilot");
        go.AddComponent<PlatformerAutopilot>();
        go.AddComponent<DemoRecorder>().record = mode == 2;
#endif
    }

    protected override IEnumerator Run()
    {
        movingPlatform = FindFirstObjectByType<MovingPlatform>().transform;
        yield return Wait(1.5f);

        // M3 + B1: walk to the glowing orb, the head turns to look at it
        Log("walk to the orb (head IK)");
        yield return Go(new Vector3(-1.6f, 0, 0.8f), timeout: 4f);
        yield return Wait(1.5f);
        Log("Y: head IK off, then on");
        yield return Press(GamepadButton.North);
        yield return Wait(2f);
        yield return Press(GamepadButton.North);
        yield return Wait(1f);

        // S2: pause = the Pause action map, the game freezes
        Log("Start: pause, Start: resume");
        yield return Press(GamepadButton.Start);
        yield return Wait(2f);
        yield return Press(GamepadButton.Start);
        yield return Wait(0.5f);

        // M3: idle -> walk -> run (stick press = Shift) -> idle, watch the blend tree
        Log("walk, run, stop (blend tree)");
        yield return Go(new Vector3(2.5f, 0, -1.5f), timeout: 4f);
        yield return Go(new Vector3(2.5f, 0, -3.0f), timeout: 2f);
        yield return Go(new Vector3(-2.8f, 0, -3.0f), true, timeout: 3f);
        yield return Wait(1f);
        Log("run and jump the first gap");
        yield return Go(new Vector3(0f, 0, 1.0f), timeout: 3f);
        yield return Hop(new Vector3(0f, 0, 2.6f), new Vector3(0f, 0, 8.5f));

        Log("up the steps");
        yield return Go(new Vector3(1.0f, 0, 10.0f), timeout: 2f);
        yield return Wait(0.8f);
        yield return Hop(new Vector3(1.4f, 0, 10.6f), new Vector3(4f, 0, 14f));
        yield return Go(new Vector3(3.4f, 0, 14.6f), true, timeout: 2f);
        yield return Hop(new Vector3(3.0f, 0, 15.2f), new Vector3(0.3f, 0, 19f));
        yield return Go(new Vector3(0f, 0, 19.6f), timeout: 2f);

        // the moving platform: wait until it comes close, jump on, ride (B2 vista camera)
        Log("wait for the moving platform");
        while (movingPlatform.position.z > 24.2f) yield return null;
        yield return Hop(new Vector3(0f, 0, 20.2f), movingPlatform.position + Vector3.forward * 0.3f);
        Log("riding there and back (vista camera)");
        yield return Ride(z => z > 30.6f);     // out...
        yield return Ride(z => z < 24.4f);     // ...back...
        yield return Ride(z => z > 30.6f);     // ...and out again
        Log("jump off to the far platform");
        yield return Hop(movingPlatform.position + Vector3.forward * 1.2f, new Vector3(0f, 0, 36.5f));
        yield return Go(new Vector3(1.2f, 0, 38.5f), true, timeout: 2f);

        Log("stairs to the goal");
        yield return Hop(new Vector3(1.6f, 0, 39.2f), new Vector3(3f, 0, 41.5f));
        yield return Hop(new Vector3(3.9f, 0, 42.1f), new Vector3(6f, 0, 43.5f));
        yield return Hop(new Vector3(6f, 0, 44.4f), new Vector3(6f, 0, 46.5f));
        yield return Go(new Vector3(4f, 0, 46.5f), timeout: 2f);
        yield return Go(new Vector3(4f, 0, 49.5f), timeout: 3f);
        yield return Wait(0.6f);
        yield return Go(new Vector3(6f, 0, 48f), timeout: 3f);
        yield return Wait(2f);

        // S3: walk off the edge without jumping -> Fall state; below the world -> back to the start
        Log("walk off the edge (Fall), respawn");
        yield return Go(new Vector3(8.2f, 0, 50f), timeout: 3f);
        yield return Wait(0.8f);
        Hold(Vector3.right);
        yield return Wait(3.5f);
        Release();
        yield return Wait(1f);

        // S2 again: same button, different map -> South = Restart while paused
        Log("pause, then restart with A");
        yield return Press(GamepadButton.Start);
        yield return Wait(1.5f);
        yield return Press(GamepadButton.South);
        yield return Wait(1f);
        Log("back at the start");
        yield return Go(new Vector3(-1.6f, 0, 0.8f), timeout: 4f);
        Log("second run");
        yield return Go(new Vector3(0f, 0, 1.0f), timeout: 3f);
        yield return Hop(new Vector3(0f, 0, 2.6f), new Vector3(0f, 0, 8.5f));
        yield return Go(new Vector3(1.0f, 0, 10.0f), true, timeout: 2f);
        yield return Hop(new Vector3(1.4f, 0, 10.6f), new Vector3(4f, 0, 14f));
        yield return Go(new Vector3(3.4f, 0, 14.6f), true, timeout: 2f);
        yield return Hop(new Vector3(3.0f, 0, 15.2f), new Vector3(0.3f, 0, 19f));
        yield return Go(new Vector3(0f, 0, 19.6f), timeout: 2f);
        while (movingPlatform.position.z > 24.2f) yield return null;
        yield return Hop(new Vector3(0f, 0, 20.2f), movingPlatform.position + Vector3.forward * 0.3f);
        yield return Ride(z => z > 30.6f);
        yield return Hop(movingPlatform.position + Vector3.forward * 1.2f, new Vector3(0f, 0, 36.5f));
        yield return Go(new Vector3(1.2f, 0, 38.5f), timeout: 3f);
        Log("done");
    }

    // Stand in the middle of the moving platform until its z passes the test.
    private IEnumerator Ride(System.Func<float, bool> until)
    {
        while (!until(movingPlatform.position.z))
        {
            Vector3 to = Flat(movingPlatform.position - player.position);
            Hold(to.magnitude > 0.3f ? to : Vector3.zero);
            yield return null;
        }
        Release();
    }

    // Run to "takeOff", press jump there, keep steering to "landing" until we're down.
    private IEnumerator Hop(Vector3 takeOff, Vector3 landing)
    {
        float end = clock + 4f;
        while (clock < end)
        {
            Vector3 to = Flat(takeOff - player.position);
            if (to.magnitude < 0.35f) break;
            Hold(to.normalized, true);
            yield return null;
        }
        yield return Press(GamepadButton.South);
        end = clock + 2.5f;
        float minAir = clock + 0.2f;
        while (clock < end)
        {
            Vector3 to = Flat(landing - player.position);
            Hold(to.magnitude > 0.4f ? to.normalized : Vector3.zero, true);
            if (clock > minAir && playerCC.isGrounded) break;
            yield return null;
        }
        Release();
        Log($"  landed at {player.position:F1}");
    }
}
