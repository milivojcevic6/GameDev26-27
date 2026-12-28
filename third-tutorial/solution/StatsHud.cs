using UnityEngine;

// Small on-screen info: FPS, frame time and how many crates are visible.
// Tutorial 3, fixed version. See solution/walkthrough.md, fix 2.
public class StatsHud : MonoBehaviour
{
    const float RefreshInterval = 0.25f;   // 4 updates per second is plenty to read

    float fps = 60f;
    string text = "";
    float nextRefresh;

    // Fix 2a: find the crates once and keep their Renderers, instead of
    // FindObjectsByType plus a GetComponent per crate on every frame.
    Renderer[] crateRenderers;

    void Start()
    {
        Spinner[] crates = FindObjectsByType<Spinner>(FindObjectsSortMode.None);
        crateRenderers = new Renderer[crates.Length];
        for (int i = 0; i < crates.Length; i++)
            crateRenderers[i] = crates[i].GetComponent<Renderer>();
    }

    void Update()
    {
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.05f);

        // Fix 2b: the counting and the string building happen 4 times a second,
        // not 60+. Both used to allocate garbage on every single frame.
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + RefreshInterval;

        // Fix 2c: a plain loop instead of LINQ Where(...).ToList(),
        // which allocated an iterator and a new List every frame.
        int visible = 0;
        for (int i = 0; i < crateRenderers.Length; i++)
            if (crateRenderers[i] != null && crateRenderers[i].isVisible) visible++;

        text = "FPS: " + fps.ToString("F0")
             + "\nFrame: " + (1000f / Mathf.Max(fps, 0.01f)).ToString("F1") + " ms"
             + "\nCrates: " + crateRenderers.Length + " (visible: " + visible + ")"
             + "\nT: switch tour / free camera";
    }

    void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 260, 90), "");
        GUI.Label(new Rect(20, 15, 250, 85), text);
    }
}
