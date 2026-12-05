using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Media;
#endif

// =====================================================================
//  DemoRecorder  (demo tool - NOT part of the jam solution)
// ---------------------------------------------------------------------
//  Records the Game view into an .mp4 for the demo video.
//  Start it from the menu: Demo > Record 80 s gameplay video.
//
//  Two tricks:
//   * Time.captureFramerate = 30 makes the game step EXACTLY 1/30 s per
//     frame, however slow the recording is. The video never stutters, and
//     the autopilot plays the same way every time.
//   * UnityEditor.Media.MediaEncoder is built into the editor, so no
//     package or ffmpeg is needed. It only exists in the editor, which is
//     why that part is wrapped in #if UNITY_EDITOR.
// =====================================================================
public class DemoRecorder : MonoBehaviour
{
    public bool record = true;                    // false = just play the autopilot
    public float duration = 80f;                  // seconds of video
    public int frameRate = 30;
    public int width = 1280;                      // height follows the Game view's aspect
    public string outputPath = "Tutorial/demo_video.mp4";   // relative to the project folder

    private IEnumerator Start()
    {
        Time.captureFramerate = frameRate;
        int totalFrames = Mathf.RoundToInt(duration * frameRate);

#if UNITY_EDITOR
        if (record)
        {
            yield return new WaitForEndOfFrame();
            Texture2D probe = ScreenCapture.CaptureScreenshotAsTexture();
            int w = width;
            int h = Mathf.RoundToInt(width * (float)probe.height / probe.width) / 2 * 2;   // encoders want even sizes
            Destroy(probe);

            var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);   // Linear = copy the pixels as they are (sRGB would brighten them twice)
            var frame = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var attributes = new VideoTrackAttributes
            {
                frameRate = new MediaRational(frameRate),
                width = (uint)w,
                height = (uint)h,
                includeAlpha = false,
                bitRateMode = VideoBitrateMode.Low,       // keeps the file small enough for git
            };

            string path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", outputPath));
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            Debug.Log($"[Demo] Recording {duration} s at {w}x{h} to {path}");

            using (var encoder = new MediaEncoder(path, attributes))
            {
                for (int i = 0; i < totalFrames; i++)
                {
                    yield return new WaitForEndOfFrame();
                    Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
                    Graphics.Blit(shot, rt);                       // scale the Game view to the video size
                    Destroy(shot);

                    RenderTexture previous = RenderTexture.active;
                    RenderTexture.active = rt;
                    frame.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    frame.Apply();
                    RenderTexture.active = previous;

                    encoder.AddFrame(frame);
                }
            }
            Debug.Log("[Demo] Video saved: " + path);
        }
        else
#endif
        {
            for (int i = 0; i < totalFrames; i++) yield return null;
            Debug.Log("[Demo] Autopilot finished.");
        }

        Time.captureFramerate = 0;
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}
