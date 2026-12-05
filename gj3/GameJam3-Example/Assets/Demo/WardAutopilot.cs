using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;

// =====================================================================
//  WardAutopilot  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Plays "The Ward" by itself for the 80 s demo video, with a virtual
//  gamepad (see GamepadAutopilot). Demo > Record 80 s gameplay video.
//  To find its way between rooms it asks the NavMesh for a path - the
//  same baked NavMesh the enemies use.
// =====================================================================
public class WardAutopilot : GamepadAutopilot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
#if UNITY_EDITOR
        int mode = UnityEditor.SessionState.GetInt("Demo.Mode", 0);
        if (mode == 0) return;
        UnityEditor.SessionState.SetInt("Demo.Mode", 0);

        var go = new GameObject("Demo Autopilot");
        go.AddComponent<WardAutopilot>();
        go.AddComponent<DemoRecorder>().record = mode == 2;
#endif
    }

    private EnemyAI stalker, runner;

    protected override IEnumerator Run()
    {
        foreach (var e in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
            if (e.name.Contains("Stalker")) stalker = e; else runner = e;
        yield return Wait(1.5f);

        // S4: the flashlight is the main light (Y = on/off)
        Log("flashlight off and on");
        yield return Press(GamepadButton.North);
        yield return Wait(1.2f);
        yield return Press(GamepadButton.North);
        yield return Wait(0.8f);

        // S2: checkpoint A, then a spare battery in the corner
        Log("checkpoint A, battery");
        yield return Walk(new Vector3(0f, 0, -8.5f), false);
        yield return Wait(0.5f);
        yield return Walk(new Vector3(12.6f, 0, -12.6f), true);
        yield return Wait(0.5f);

        // M1/M2: step into the hall, the Stalker spots us (red eyes) and chases.
        // We let it catch us once: S2, back to checkpoint A.
        Log("into the hall - let the Stalker catch us");
        yield return Walk(new Vector3(0f, 0, -4f), false);
        float give = clock + 14f;
        while (clock < give && Flat(player.position - new Vector3(0, 0, -8.5f)).magnitude > 1f)
        {
            Vector3 to = Flat(stalker.transform.position - player.position);
            Hold(to.magnitude > 2f ? to.normalized * 0.5f : Vector3.zero);   // walk towards it
            yield return null;
        }
        Release();
        Log($"  respawned at {player.position:F1}");
        yield return Wait(1.5f);

        // Sneak: wait in the doorway until the Stalker walks to the far east end,
        // then run west to checkpoint B.
        Log("wait for the Stalker to walk away");
        yield return Walk(new Vector3(0f, 0, -7f), false);
        yield return Until(() => stalker.CurrentState == EnemyAI.State.Patrol && stalker.transform.position.x > 6f, 20f);
        Log("run to checkpoint B");
        yield return Walk(new Vector3(-12.5f, 0, 4f), true, 10f);
        yield return Wait(1f);

        // pause (Start) - the game freezes, Start again resumes
        Log("pause, resume");
        yield return Press(GamepadButton.Start);
        yield return Wait(2.5f);
        yield return Press(GamepadButton.Start);
        yield return Wait(0.5f);

        // S3: into the key room through the west doorway and close the side door (X).
        // The NavMesh gets a hole there - the agents path through the west door instead.
        Log("into the key room, close the side door");
        yield return Walk(new Vector3(-10f, 0, 8f), true);
        yield return Walk(new Vector3(10f, 0, 7.4f), true, 10f);
        yield return Press(GamepadButton.West);
        yield return Wait(1.5f);

        // S1: the key - the alarm goes off, the exit opens, the Stalker comes to look
        Log("grab the key");
        yield return Walk(new Vector3(-12.3f, 0, 12.3f), true, 12f);
        yield return Wait(1.5f);

        Log("to the exit");
        yield return Walk(new Vector3(0f, 0, 16.6f), true, 14f);
        yield return Walk(new Vector3(0f, 0, 17.4f), false, 2f);   // step out of the doorway
        Log("done - stand outside while the alarm pulses");
        Release();
    }

    private IEnumerator Until(System.Func<bool> condition, float timeout)
    {
        float end = clock + timeout;
        while (clock < end && !condition()) yield return null;
    }

    // Follow a NavMesh path to the target. Re-plan twice a second, because
    // getting caught teleports us back to a checkpoint.
    private IEnumerator Walk(Vector3 target, bool run, float timeout = 10f)
    {
        var path = new NavMeshPath();
        float end = clock + timeout;
        float replan = 0f;
        int corner = 1;
        while (clock < end)
        {
            if (Flat(target - player.position).magnitude < 0.4f) break;
            if (clock >= replan)
            {
                replan = clock + 0.5f;
                NavMesh.CalculatePath(player.position, target, NavMesh.AllAreas, path);
                corner = 1;
            }
            if (path.status == NavMeshPathStatus.PathInvalid || path.corners.Length < 2)
            {
                Hold(Flat(target - player.position).normalized, run);   // no path: just head for it
            }
            else
            {
                while (corner < path.corners.Length - 1 && Flat(path.corners[corner] - player.position).magnitude < 0.4f) corner++;
                Vector3 to = Flat(path.corners[corner] - player.position);
                Hold(to.magnitude < 1f && corner == path.corners.Length - 1 ? to : to.normalized, run);
            }
            yield return null;
        }
        Release();
        Log($"  at {player.position:F1}");
    }
}
