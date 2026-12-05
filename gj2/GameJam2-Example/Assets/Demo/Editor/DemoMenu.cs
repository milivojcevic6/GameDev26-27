using UnityEditor;
using UnityEditor.SceneManagement;

// =====================================================================
//  DemoMenu  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Demo > Record 80 s gameplay video   -> plays the autopilot and saves
//                                         Tutorial/demo_video.mp4
//  Demo > Play the autopilot           -> the same run, nothing saved
//
//  It opens the scene and enters Play mode. The autopilot's
//  [RuntimeInitializeOnLoadMethod] sees the flag below and takes over.
// =====================================================================
public static class DemoMenu
{
    private const string ScenePath = "Assets/Scenes/Platformer.unity";
    public const string ModeKey = "Demo.Mode";      // 0 = off, 1 = play, 2 = record

    [MenuItem("Demo/Record 80 s gameplay video")]
    private static void Record() => Begin(2);

    [MenuItem("Demo/Play the autopilot (no recording)")]
    private static void PlayOnly() => Begin(1);

    private static void Begin(int mode)
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(ScenePath);
        SessionState.SetInt(ModeKey, mode);   // survives the domain reload when Play starts
        EditorApplication.isPlaying = true;
    }
}
