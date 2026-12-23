using System.Linq;
using UnityEngine;

// Small on-screen info: FPS, frame time and how many crates are visible.
// Tutorial 3: this script is also worth a look in the Profiler.
public class StatsHud : MonoBehaviour
{
    float fps = 60f;
    string text = "";

    void Update()
    {
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.05f);

        Spinner[] crates = FindObjectsByType<Spinner>(FindObjectsSortMode.None);
        var visible = crates.Where(c => c.GetComponent<Renderer>().isVisible).ToList();

        text = "FPS: " + fps.ToString("F0")
             + "\nFrame: " + (1000f / Mathf.Max(fps, 0.01f)).ToString("F1") + " ms"
             + "\nCrates: " + crates.Length + " (visible: " + visible.Count + ")"
             + "\nT: switch tour / free camera";
    }

    void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 260, 90), "");
        GUI.Label(new Rect(20, 15, 250, 85), text);
    }
}
