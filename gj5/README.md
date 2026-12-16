# Game Jam 5: Blender → Mixamo → Unity

STARTING AT 8:50

Grading criteria and preparation material. Slovenska različica: [README.sl.md](README.sl.md)

> **Genre theme:** Narrative Exploration (mandatory) · **Core tech:** modelling in Blender, FBX export, Mixamo rigging and animations, Humanoid import in Unity · **Duration:** 180 min (about 40 min intro, Blender is new) · **Points:** 25

| Group | When | Where | Submission due (cutoff) |
|---|---|---|---|
| Slovenian | Monday, 14 December 2026, 9:00 to 12:00 | RLab4 | 11:20 (11:50) |
| English | Wednesday, 16 December 2026, 8:30 to 11:30 | RLab1 | 10:50 (11:20) |

> **e-classroom isn't working at the moment**, so the material is here. For submission, ask me in person (see [Submission](#submission)).

## Before the jam (at home)

> **Install Blender 5.2 LTS.** The lab computers have **Blender 5.2.2 LTS**, so install any **5.2.x** version at home (the newest 5.2 is fine). Get it from [blender.org → Download → Long-term Support](https://www.blender.org/download/lts/), 5.2 ([installing on Windows](https://docs.blender.org/manual/en/5.2/getting_started/installing/windows.html)).
>
> **Don't use Blender 5.3.** A file saved in 5.3 may not open properly in 5.2 on the lab computers.

> **Create an Adobe account for Mixamo.** Mixamo is free, but you need an Adobe account. Sign in once on [mixamo.com](https://www.mixamo.com/) before the jam, so you don't lose time on it during the jam.

If you have 15 minutes, open Blender and try moving around the viewport (see [Modelling the character](#modelling-the-character-m1)). It makes the first part of the jam much easier.

## Contents

1. [Scope & rules](#scope--rules)
2. [Grading criteria](#grading-criteria)
3. [Modelling the character (M1)](#modelling-the-character-m1)
4. [Exporting FBX with the right scale and orientation (M2)](#exporting-fbx-with-the-right-scale-and-orientation-m2)
5. [Mixamo rig and animations in Unity (M3)](#mixamo-rig-and-animations-in-unity-m3)
6. [Playable character, own props and materials (S1, S2, S3)](#playable-character-own-props-and-materials-s1-s2-s3)
7. [Manual rig, keyframes and a Timeline cutscene (B1, B2, B3)](#manual-rig-keyframes-and-a-timeline-cutscene-b1-b2-b3)
8. [Demo](#demo)
9. [Submission](#submission)

So far you built games out of cubes, capsules and free assets. This time the main character is yours: you model it in Blender, let Mixamo rig and animate it, and bring it into Unity as a Humanoid that walks around your level. This is the pipeline behind most 3D characters in games, just in a small version.

The genre is mandatory: the game must read as a **narrative exploration** game in the demo. You walk around a small space as your character and discover a story: a note on a table, a voice line when you enter a room, a door that opens after you found something. Slow pace, no combat needed. If an instructor can't tell within the first 30 seconds that you explore and something tells a story, the theme requirement isn't met.

## Scope & rules

* **Your character and the scored props must be your own Blender models.** Simple is fine: a blocky low-poly humanoid made from a few cubes is enough. Art quality is not graded, the pipeline is.
* **Mixamo rigging and Mixamo animations are allowed.** That's the point of M3.
* **The rest can be reused.** Use your controller and camera from Jam 2 (Input System, Cinemachine, blend tree) or the [example solutions](https://github.com/milivojcevic6/GameDev26-27/tree/gj-examples). The environment can use free Asset Store assets.
* **Stay inside what we've covered.** Sculpting, detailed textures, hair or clothing simulation earn no points and eat your jam.
* **Pass condition:** present the game and score ≥ 15 points with every Must item at full points. Musts are all-or-nothing; Should and Bonus allow partial credit.

## Grading criteria

25 points: 15 Must, 7 Should, 3 Bonus.

| # | Criterion | Pts | Show in the demo |
|---|---|---|---|
| | **MUST: 15 POINTS (ALL-OR-NOTHING PER ITEM)** | | |
| M1 | **Own humanoid model in Blender.** A character you modelled yourself: head, body, two arms, two legs, in T-pose (or A-pose). | 5 | Show the model in Blender for a moment. |
| M2 | **Correct FBX scale and orientation.** In Unity the character is about human size and faces forward, without fixing rotation or scale on the GameObject. | 3 | Put a default capsule next to it, select the character and show Rotation 0, 0, 0 and Scale 1, 1, 1. |
| M3 | **Mixamo rig with 2+ animations in Unity.** Auto-rigged in Mixamo, imported as Humanoid, with at least two Mixamo animations (e.g. idle and walk) in an Animator Controller. | 7 | Show the character switching between the animations. |
| | **SHOULD: 7 POINTS (PARTIAL ALLOWED)** | | |
| S1 | **Playable character.** You control your own character, and the animations match the movement. | 3 | Walk around, stop, walk again. |
| S2 | **2+ own props.** At least two props you modelled in Blender, used in the level (e.g. a lamp, a chest, a signpost). | 2 | Point them out while walking. |
| S3 | **Materials on the model.** At least two different materials on your character (e.g. skin and clothes) that show in Unity. | 2 | Show the character up close. |
| | **BONUS: 3 POINTS (PARTIAL ALLOWED)** | | |
| B1 | **Manual rig and weight painting.** A model rigged by hand in Blender: armature, Automatic Weights, and fixes in Weight Paint mode. | 1 | Pose it in Blender. |
| B2 | **Hand-keyed animation.** An animation you keyframed yourself, in Blender or in Unity's Animation window. | 1 | Trigger it in the game. |
| B3 | **Timeline cutscene.** A short cutscene made with Timeline (camera move and something happening). | 1 | Play it (intro or at a story moment). |

## Modelling the character (M1)

**Moving around in Blender:** middle mouse button to orbit, **Shift** + middle mouse to pan, scroll to zoom. Numpad **1** / **3** / **7** give front, side and top views. **Tab** switches between Object Mode and Edit Mode. **G**, **R** and **S** move, rotate and scale; type **X**, **Y** or **Z** afterwards to lock an axis.

1. Start from the default cube. In Edit Mode cut it in half along X and add a **Mirror** modifier, so you only model one side.
2. Build the body by **extruding** faces (**E**): torso, then the arms out to the side (T-pose), then the legs down. **Ctrl+R** (loop cut) adds edges where you need joints (elbows, knees), which helps the rig bend later.
3. The head can be part of the same mesh or a separate cube that you join with **Ctrl+J** at the end.
4. Make it about **1.8 m tall** (check *Dimensions* in the **N** panel), with the **feet at Z = 0** and the character **facing −Y**, so you see its face in the front view (numpad 1).
5. Apply the Mirror modifier, then **Object → Apply → All Transforms** (**Ctrl+A**), so the location, rotation and scale are clean before export.

> **What Mixamo's auto-rigger likes:** one mesh, T-pose (or A-pose), facing forward, arms and legs clearly apart from the body and from each other. No armature yet. Keep it simple: a few hundred to a few thousand faces is plenty.

**Further reading:**

* [Mirror modifier (Blender Manual)](https://docs.blender.org/manual/en/5.2/modeling/modifiers/generate/mirror.html)
* [Loop Cut and Slide (Blender Manual)](https://docs.blender.org/manual/en/5.2/modeling/meshes/editing/edge/loopcut_slide.html)
* [Apply transforms (Blender Manual)](https://docs.blender.org/manual/en/5.2/scene_layout/object/editing/apply.html)

## Exporting FBX with the right scale and orientation (M2)

Blender uses Z as up, Unity uses Y. The FBX export settings fix that, so you never have to rotate or scale the model in Unity. Use the same settings for everything you export (the character for Mixamo and the props for Unity).

1. Select the object(s), then **File → Export → FBX (.fbx)**.
2. **Include:** tick *Selected Objects*, Object Types *Mesh* (and *Armature* for B1).
3. **Transform:** Scale **1.0**, *Apply Scalings* **FBX All**, Forward **−Z Forward**, Up **Y Up**, tick *Apply Unit* and **Apply Transform**.
4. Drag the FBX into Unity's Project window. In the Inspector's **Model** tab keep *Scale Factor* 1 and *Convert Units* on.
5. Drop it into the scene next to a default **Capsule** (2 m tall). Your character should be a bit shorter, stand on the ground and look along the blue Z arrow.

> **Fix it in Blender, not in Unity.** If the model is lying down, is tiny or huge, or looks backwards, change the export settings (or apply transforms) and export again. Rotating the GameObject in Unity hides the problem and doesn't count for M2.

**Further reading:**

* [FBX export (Blender Manual)](https://docs.blender.org/manual/en/5.2/files/import_export/fbx_legacy.html)
* [Importing a model (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/importing-model-files)
* [Model tab: Scale Factor and Convert Units (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/fbximporter-model)

## Mixamo rig and animations in Unity (M3)

### In Mixamo

1. On [mixamo.com](https://www.mixamo.com/) click **Upload Character** and choose your FBX.
2. The auto-rigger asks you to place markers on the **chin, wrists, elbows, knees and groin**. Use *Skeleton LOD: Standard* and click Next. Check the preview: if the arms or legs bend strangely, go back and move the markers.
3. **Download the character first:** *Format* **FBX for Unity (.fbx)**, *Pose* **T-pose**, which gives you the rigged model **with skin**.
4. Pick animations (search for *Idle* and *Walking*). Tick **In Place** for walking and running, because your controller moves the character, not the animation. Download each with **Without Skin** (only the animation, much smaller files).

### In Unity

1. Import the character FBX. In the **Rig** tab set *Animation Type* **Humanoid**, *Avatar Definition* **Create From This Model**, and click Apply. Unity checks the bones and builds the Avatar.
2. For each animation FBX: **Rig** tab, *Animation Type* **Humanoid**, *Avatar Definition* **Copy From Other Avatar**, pick your character's avatar, Apply. In the **Animation** tab tick **Loop Time** for idle and walk.
3. Create an **Animator Controller** with *Idle* and *Walk* states and a float parameter **Speed** (or reuse the blend tree from Jam 2). Put it on the character's **Animator**.
4. If you use *In Place* animations, turn **Apply Root Motion** off on the Animator.

> **Skin once, animations without skin.** Only the character needs the mesh. Downloading every animation with skin makes the project big for nothing, which is also the main reason zips go over 100 MB.

**Further reading:**

* [Mixamo rigging and animation (Adobe Help)](https://helpx.adobe.com/creative-cloud/help/mixamo-rigging-animation.html)
* [Mixamo FAQ (Adobe Help)](https://helpx.adobe.com/en/creative-cloud/faq/mixamo-faq.html)
* [Importing a model with humanoid animations (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/configuringthe-avatar)
* [Humanoid Avatar (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/avatar-creationand-setup)
* [Retargeting Humanoid animations (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/avatar-creationand-setup/retargeting)
* [Animator window (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/animation-animator-controller/animator-window)

## Playable character, own props and materials (S1, S2, S3)

### Playable character (S1)

Put your character under the player from Jam 2 (or under a fresh CharacterController with a Cinemachine camera) and feed the movement speed into the Animator:

```csharp
[SerializeField] Animator animator;
[SerializeField] CharacterController controller;

void Update() {
    Vector3 v = controller.velocity;
    animator.SetFloat("Speed", new Vector3(v.x, 0f, v.z).magnitude);
}
```

Make the transition Idle → Walk happen when *Speed* is greater than about 0.1, and back when it's less. Untick *Has Exit Time* so the switch is instant.

### Own props (S2)

Model at least two props in Blender (a lamp, a chest, a signpost, a bench). Apply transforms, export them with the same FBX settings as above, and add colliders in Unity. Props that belong to the story (the chest with the note, the lamp that turns on) make the genre clearer.

### Materials on the model (S3)

In Blender open **Material Properties**, click **New** and set the *Base Color*. Add a second material slot, select faces in Edit Mode and click **Assign**. In Unity the materials come in with the FBX; in the **Materials** tab use **Extract Materials** to edit them as URP materials. If the colours got lost on the way through Mixamo, create URP Lit materials in Unity and assign them under *Remapped Materials*.

**Further reading:**

* [Material assignment (Blender Manual)](https://docs.blender.org/manual/en/5.2/render/materials/assignment.html)
* [Materials tab (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/fbximporter-materials)

## Manual rig, keyframes and a Timeline cutscene (B1, B2, B3)

### Manual rig and weight painting (B1)

Take one of your props or a second, simpler character. In Blender: **Add → Armature**, then in Edit Mode extrude bones (**E**) along the shape. Select the mesh, then **Shift**-select the armature and use **Parent (Ctrl+P) → With Automatic Weights**. Pose the armature to test it, and fix anything that bends wrong in **Weight Paint** mode.

### Hand-keyed animation (B2)

Animate something yourself with keyframes. In Blender hover over a property and press **I** to insert a keyframe, move the timeline, change the value and key it again. In Unity the same works in **Window → Animation → Animation** with the record button. A door swinging open when you read a note is enough.

### Timeline cutscene (B3)

Open **Window → Sequencing → Timeline**. If it isn't in the menu, add the **Timeline** package from the Package Manager. Select an empty GameObject, click **Create** in the Timeline window, and add tracks: an **Animation Track** for the camera (or a Cinemachine camera) moving through the scene, plus an Activation or Animation track for something that happens. Tick *Play On Awake* on the Playable Director for an intro, or call `director.Play()` from a trigger.

**Further reading:**

* [Armatures (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/armatures/introduction.html)
* [Armature Deform Parent: With Automatic Weights (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/armatures/skinning/parenting.html)
* [Weight Paint mode (Blender Manual)](https://docs.blender.org/manual/en/5.2/sculpt_paint/weight_paint/introduction.html)
* [Keyframes (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/keyframes/introduction.html)
* [Timeline workflows (Unity)](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/wf-overview.html)
* [Timeline (Unity)](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/index.html)

## Demo

* About **2 minutes**: around 90 seconds of play plus one instructor question.
* Present items **in rubric order** (M1 to B3) so each can be checked inside the time.
* Open by walking as your character and triggering the first story moment. That shows M1, M3, S1 and the genre in the first 20 seconds. Have the capsule ready next to the character for M2, and Blender open in the background.
* Record a **60 to 90 second** screen capture in the last minutes and keep it with your project.

## Submission

e-classroom is down, so this time **ask me in person** how to submit.
[Submission link](https://univerzaupr-my.sharepoint.com/:f:/g/personal/89243015_student_upr_si/IgCGd5_s-ciqRZKSF7-YdW1eAbsKw17jj3KbUlpyKSw191E?e=HwG5T5)

Meanwhile you can already fill in the [submission slip](Jam_5_Submission_Slip.html): open it, click **Download raw file**, open the downloaded file in your browser, fill it in and click *Copy text*.

Keep the project small: delete `Library`, `Temp`, `Obj`, `Logs`, `Build` and `.vs` before zipping, and download Mixamo animations **without skin**.

---

*Game Jam 5 · Narrative Exploration (Blender → Mixamo → Unity) · 25 points · character and scored props must be your own Blender models · Mixamo rigging and animations allowed. Links point to the Blender 5.2 LTS Manual, Adobe's Mixamo help and the Unity 6.3 Manual.*
