# Game Jam 4: UI, Audio & Visual Polish

Grading criteria and preparation material. Slovenska različica: [README.sl.md](README.sl.md)

> **Genre theme:** First-Person Shooter (mandatory) · **Core tech:** menus and HUD, Shader Graph, baked lighting, Audio Mixer · **Duration:** 180 min · **Points:** 25

| Group | When | Where | Submission due (cutoff) |
|---|---|---|---|
| Slovenian | Monday, 7 December 2026, 9:00 to 12:00 | RLab2 | 11:20 (11:50) |
| English | Wednesday, 9 December 2026, 8:30 to 11:30 | RLab1 | 10:50 (11:20) |

> **e-classroom isn't working at the moment**, so the material is here as well. For submission, ask me in person (see [Submission](#submission)).

## Contents

1. [Scope & rules](#scope--rules)
2. [Grading criteria](#grading-criteria)
3. [Main menu (M1)](#main-menu-m1)
4. [Live HUD (M2)](#live-hud-m2)
5. [Shader Graph driven from a script (M3)](#shader-graph-driven-from-a-script-m3)
6. [Baked lighting (M4)](#baked-lighting-m4)
7. [Pause menu and results screen (S1, S2)](#pause-menu-and-results-screen-s1-s2)
8. [Audio Mixer (S3)](#audio-mixer-s3)
9. [UI scaling (S4)](#ui-scaling-s4)
10. [Probes, animated UI and a vertex shader (B1, B2, B3)](#probes-animated-ui-and-a-vertex-shader-b1-b2-b3)
11. [Demo](#demo)
12. [Submission](#submission)

The jams so far were about how the game works. This one is about how it looks, sounds and is packaged: a menu the game starts from, a HUD that tells the player what is going on, a shader that reacts when something gets hit, lighting that is baked instead of computed live, and sound whose volume the player can set. This is what separates a prototype from a game.

The genre is mandatory: the game must read as a first-person shooter in the demo. A camera at the player's eyes, a weapon or at least a crosshair, something to shoot at, and health or ammo you keep an eye on. If an instructor can't tell it's an FPS in the first 30 seconds, the theme requirement isn't met.

## Scope & rules

* **The FPS controller is not graded.** You can write your own (camera as a child of the player, mouse look through the Input System) or use Unity's free *Starter Assets - FirstPerson* package from the Asset Store. The points are for UI, shader, lighting and sound, not for movement. A simple mouse-look script for the new Input System is in this folder: [`FpsLook.cs`](FpsLook.cs). Put it on the player and drag the child camera into *Camera Transform*.
* **Shooting can be simple.** One `Physics.Raycast` from the centre of the camera on click is enough. Targets can be static, or you can reuse your enemy from Jam 3.
* **We use uGUI (Canvas).** Menus and the HUD are built with a Canvas, Buttons and TextMeshPro text, not with UI Toolkit.
* **Stay inside what we've covered.** Time spent on uncovered tools (your own 3D models, multiplayer, a complicated weapon system) earns no points and eats your jam.
* **Pass condition:** present the game and score ≥ 15 points with every Must item at full points. Musts are all-or-nothing; Should and Bonus allow partial credit.

> **Click Import the first time.** The first time you add TextMeshPro text, Unity asks about TMP Essential Resources. Click **Import TMP Essentials**, or the text won't show. If you closed that window, the command is in **Window → TextMeshPro → Import TMP Essential Resources**.

## Grading criteria

25 points: 15 Must, 7 Should, 3 Bonus.

| # | Criterion | Pts | Show in the demo |
|---|---|---|---|
| | **MUST: 15 POINTS (ALL-OR-NOTHING PER ITEM)** | | |
| M1 | **Main menu.** A separate scene with buttons to start the game and to quit. Start loads the game scene. | 4 | Start the demo in the menu and launch the game with the button. |
| M2 | **Live HUD.** At least two values on screen (for example health and ammo) that update while you play. | 4 | Shoot and lose some health, so both values visibly change. |
| M3 | **Shader Graph shader driven from a script.** Your own Shader Graph with an exposed property that a script changes during play, for example a flash when something is hit. | 4 | Hit a target, show the effect, then open the graph and point at the property on the Blackboard. |
| M4 | **Baked lighting.** Static objects, lights set to Baked or Mixed, and generated lightmaps. | 3 | Open the Lighting window and show the baked lightmaps. |
| | **SHOULD: 7 POINTS (PARTIAL ALLOWED)** | | |
| S1 | **Pause menu.** A key (e.g. Esc) stops the game and opens a menu with buttons to resume and to go back to the main menu. | 2 | Press Esc during play, show that the game stopped, and resume. |
| S2 | **Results screen.** At the end of the game (win or lose) a screen with the outcome, such as score, time or number of hits, and a button to play again. | 2 | Finish the game and show the results screen. |
| S3 | **Audio Mixer with SFX and music groups and volume settings.** A mixer with SFX and Music groups, exposed volume parameters, and sliders in a menu that change them. | 2 | Move the music slider, then the SFX slider, so the difference is audible. |
| S4 | **UI scaling at two aspect ratios.** Canvas Scaler set to Scale With Screen Size, and UI that stays readable and in place at two different aspect ratios. | 1 | Switch the Game view between e.g. 16:9 and 4:3. |
| | **BONUS: 3 POINTS (PARTIAL ALLOWED)** | | |
| B1 | **Light or reflection probes.** Light Probes (or an Adaptive Probe Volume) for moving objects, or a Reflection Probe for reflections on shiny surfaces. | 1 | Show a moving object picking up baked light, or a reflection. |
| B2 | **Animated UI transitions.** Menus that don't just appear but appear with a transition, such as a fade or a slide. | 1 | Open and close a menu. |
| B3 | **Vertex-displacement shader.** A Shader Graph that moves vertices, for example a waving flag, water, or a pulsing object. | 1 | Show an object moving because of the shader. |

## Main menu (M1)

1. Create a new scene, for example `MainMenu`, and add a Canvas (right-click in the Hierarchy → **UI → Canvas**).
2. Add a title (**UI → Text - TextMeshPro**) and two buttons (**UI → Button - TextMeshPro**).
3. Put the script below on an empty GameObject and connect it under the button's **On Click ()** in the Inspector.
4. Add both scenes to **File → Build Profiles → Scene List**, with the menu first.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {
    public void Play() { SceneManager.LoadScene("Game"); }
    public void Quit() { Application.Quit(); }
}
```

> **The scene must be in the Scene List.** `LoadScene` only finds scenes added to **Build Profiles → Scene List**. If it isn't there, you get an error that the scene doesn't exist, even though you can see it in the Project window. `Application.Quit()` does nothing in the editor; it only works in a build.

**Further reading:**

* [Canvas (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/UICanvas.html)
* [Button (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Button.html)
* [SceneManager.LoadScene](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scenemanagement/scenemanager/loadscene)

## Live HUD (M2)

The HUD is a Canvas in the game scene with a few texts that a script updates. Update the text when the value changes (on a shot, on a hit), not every frame.

```csharp
using TMPro;

[SerializeField] TMP_Text healthText;
[SerializeField] TMP_Text ammoText;

public void UpdateHud(int health, int ammo) {
    healthText.text = "HP " + health;
    ammoText.text = ammo + " / 30";
}
```

If you made an event in Jam 3 (S1), you can reuse it here: the "hit" event gets the HUD as one more listener.

For a crosshair in the middle of the screen, a small image or a `+` in a TextMeshPro text anchored to the centre of the Canvas is enough.

**Further reading:**

* [TextMesh Pro in uGUI](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html)

## Shader Graph driven from a script (M3)

A shader decides how a surface looks. Once the shader has a property a script can set, the look can react to what happens in the game.

In a URP project Shader Graph is already available. Example: a flash when something is hit.

1. Right-click in the Project window → **Create → Shader Graph → URP → Lit Shader Graph**. Double-click to open it.
2. On the **Blackboard**, add a **Float** property called `Flash Amount`. In the **Graph Inspector**, check its **Reference** name, for example `_FlashAmount`.
3. Add a Base Color (Color) or a texture, then a **Lerp** node: A is the base colour, B is white, T is Flash Amount. Connect the output to **Base Color** (or **Emission**, to make it glow).
4. Save (**Save Asset**), make a material from the graph and assign it to a target.

```csharp
[SerializeField] Renderer rend;
static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

public void Hit() { StartCoroutine(Flash()); }

IEnumerator Flash() {
    rend.material.SetFloat(FlashId, 1f);
    yield return new WaitForSeconds(0.1f);
    rend.material.SetFloat(FlashId, 0f);
}
```

The shot that triggers it can be a single raycast from the camera:

```csharp
if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 100f)
    && hit.collider.TryGetComponent(out Target target)) {
    target.Hit();
}
```

> **Use the Reference, not the display name.** `SetFloat("Flash Amount", ...)` does nothing and reports no error. The script must use the Reference name from the Graph Inspector, for example `_FlashAmount`. And save the graph before you test it.

**Further reading:**

* [Create a shader graph and use it with a material](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/First-Shader-Graph.html)
* [Blackboard and properties](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Blackboard.html)
* [Material.SetFloat](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/material/setfloat)
* [Material.SetColor](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/material/setcolor)

## Baked lighting (M4)

Baked lighting computes light and shadows ahead of time and stores them in textures (lightmaps). The game looks better and runs faster; the cost is that baked light doesn't change during play.

1. Select all the non-moving objects in your level (floor, walls, crates) and tick **Static** at the top right of the Inspector (at least **Contribute GI**).
2. Set the **Mode** of your lights to **Baked** or **Mixed**.
3. Open **Window → Rendering → Lighting** and click **Generate Lighting**.

> **Baking takes time.** Start your first bake early and work on the menu meanwhile. While iterating, lower **Lightmap Resolution** in the Lighting window for faster bakes. Moving objects (the player, targets) get no light from lightmaps; that's what probes are for (B1).

**Further reading:**

* [Lightmaps (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/direct-and-indirect-lighting/lightmapping)

## Pause menu and results screen (S1, S2)

### Pause menu (S1)

The pause menu is a panel on the HUD Canvas that stays hidden until a key shows it. Stop the game with `Time.timeScale`, and free the cursor so the buttons can be clicked.

```csharp
[SerializeField] GameObject pauseMenu;
bool paused;

public void TogglePause() {
    paused = !paused;
    pauseMenu.SetActive(paused);
    Time.timeScale = paused ? 0f : 1f;
    Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
    Cursor.visible = paused;
}
```

The "back to main menu" button should set `Time.timeScale = 1f` before `LoadScene`, or the next game starts frozen.

### Results screen (S2)

One more hidden panel that appears when the game ends: all targets hit, time runs out, or health reaches zero. It shows the outcome (score, time, accuracy) and has a button that reloads the scene.

**Further reading:**

* [Time and timeScale](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time)
* [Cursor.lockState](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/cursor/lockstate)

## Audio Mixer (S3)

1. Right-click in the Project window → **Create → Audio Mixer**. Open it (**Window → Audio → Audio Mixer**).
2. Under **Master**, add two groups: **Music** and **SFX**.
3. On every AudioSource, set **Output** to the matching group. (You can quickly download free sound effects without signing up from [Pixabay](https://pixabay.com/sound-effects/), [Mixkit](https://mixkit.co/free-sound-effects/) and [Kenney.nl](https://kenney.nl/assets), or make your own in the browser with [jsfxr](https://jsfxr.me/).)
4. Select a group, right-click **Volume** in the Inspector → **Expose ... to script**. In the mixer window (**Exposed Parameters**, top right), rename it, for example to `MusicVolume`.
5. Add a slider to a menu (**UI → Slider**) with **Min Value** 0.0001 and **Max Value** 1, and connect it to the script.

```csharp
using UnityEngine.Audio;

[SerializeField] AudioMixer mixer;

public void SetMusicVolume(float value) {   // slider 0.0001 to 1
    mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
}
```

> **Volume is in decibels.** The mixer expects values from about -80 dB (silent) to 0 dB (full), so the slider is converted with `Log10(value) * 20`. Keep the slider's minimum at 0.0001, not 0, because the log of zero doesn't exist.

**Further reading:**

* [Audio Mixer (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/audio/mixer)
* [AudioMixer.SetFloat and exposed parameters](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audio/audiomixer/setfloat)
* [Slider (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Slider.html)

## UI scaling (S4)

On every Canvas, set **Canvas Scaler → UI Scale Mode** to **Scale With Screen Size** and the reference resolution to e.g. 1920 × 1080. Anchor elements to the corners or centre they belong to. Then use the aspect dropdown in the Game view to switch between e.g. 16:9 and 4:3 and check that nothing falls off the screen.

**Further reading:**

* [Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html)
* [Designing UI for multiple resolutions](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/HOWTO-UIMultiResolution.html)

## Probes, animated UI and a vertex shader (B1, B2, B3)

### Light or reflection probes (B1)

Moving objects get no light from lightmaps, so in a baked scene they look dark. **Light Probes** store baked light at points in space, and moving objects read from them. In URP the quickest way is an **Adaptive Probe Volume**, which places the probes for you. A **Reflection Probe** captures the surroundings, so shiny surfaces (a weapon, metal, water) reflect the room instead of the sky.

### Animated UI transitions (B2)

Add a **CanvasGroup** to the panel and animate its alpha. Watch out for `Time.unscaledDeltaTime`: the pause menu opens exactly when `timeScale` is zero, so normal `deltaTime` would freeze the animation.

```csharp
IEnumerator Fade(CanvasGroup group, float to) {
    float from = group.alpha, t = 0f;
    while (t < 0.3f) {
        t += Time.unscaledDeltaTime;
        group.alpha = Mathf.Lerp(from, to, t / 0.3f);
        yield return null;
    }
    group.alpha = to;
}
```

An Animator on the panel also counts, as long as its **Update Mode** is set to **Unscaled Time**.

### Vertex-displacement shader (B3)

In Shader Graph the **Master Stack** has a **Vertex** part with a **Position** input, next to the Fragment part. Take a **Position** node (Object), add a **Normal Vector** multiplied by the sine of a **Time** node and a small factor, and connect the result to **Vertex → Position**. The object will pulse or wave.

**Further reading:**

* [Light Probes (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/direct-and-indirect-lighting/light-probes)
* [Adaptive Probe Volumes in URP](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/lighting/probevolumes)
* [Reflection Probes (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/reflections/reflection-probes)
* [Master Stack (Vertex and Fragment)](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Master-Stack.html)
* [Position node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Position-Node.html)

## Demo

* About **2 minutes**: around 90 seconds of play plus one instructor question.
* Present items **in rubric order** (M1 to B3) so each can be checked inside the time.
* Start in the main menu, launch the game and shoot a target. That shows M1, M2, M3 and the genre in the first 20 seconds. Have the Lighting and Audio Mixer windows ready.
* Record a **60 to 90 second** screen capture in the last minutes and upload it with your project.

## Submission

e-classroom is down, so this time **ask me in person** how to submit. [SUBMISSION LINK](https://univerzaupr-my.sharepoint.com/:f:/g/personal/89243015_student_upr_si/IgAuqm2OMWYXSojJlXJcN808AbS2B2xnL9U6dzw8O1PQaNk?e=BaLlgW)

Meanwhile you can already fill in the [submission slip](Jam_4_Submission_Slip.html): open it, click **Download raw file**, open the downloaded file in your browser, fill it in and click *Copy text*.

---

*Game Jam 4 · First-Person Shooter (UI, Audio & Visual Polish) · 25 points · FPS controller not graded · Starter Assets and free assets allowed. Links point to the Unity 6.3 Manual and Scripting API and the uGUI and Shader Graph package documentation.*
