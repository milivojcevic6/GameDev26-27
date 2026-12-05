# Game Jam 2 – example solution: "Bot Hop" (3D platformer)

A small 3D platformer: run and jump across stone platforms, ride the orange moving platform, climb the stairs and touch the golden gem.
It is deliberately small. The goal is to show **every rubric item once, clearly**, using only what we've covered so far, not to build a big game.
There is **no on-screen text** (menus and HUDs are Jam 4). Feedback you need while developing goes to the Console with `Debug.Log`, so keep the Console open next to the Game view.

Unity 6.3 LTS · URP · New Input System · Cinemachine 3 · Mixamo X Bot (Humanoid)

| Control | Keyboard & Mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Run | Shift | Left stick press |
| Jump | Space | A / South |
| Pause / resume | Esc | Start |
| Restart (while paused) | Space | A / South |
| Toggle head IK | I | Y / North |


## Demo video

[▶ demo_video.mp4](demo_video.mp4) - 80 seconds of play: head IK on and off, pause, walk / run / idle in the blend tree, the jumps, riding the moving platform (vista camera), the stairs and the gem, falling off the edge (Fall state and respawn), and pause → restart.

**How it was made.** `Assets/Demo/` is a small recording tool, **not part of the jam solution**: you don't need anything like it for your own jam.
In the editor, **Demo → Record 80 s gameplay video** opens the scene, presses Play and lets an *autopilot* play the game while `DemoRecorder` writes the Game view to `Tutorial/demo_video.mp4` (Unity's built-in `MediaEncoder`, editor-only).
**Demo → Play the autopilot (no recording)** runs the same thing without saving a video.
`Time.captureFramerate = 30` makes every frame exactly 1/30 s long, so the run is the same every time and the video never stutters.
The autopilot (`PlatformerAutopilot.cs`) adds a **virtual gamepad** to the Input System and moves its stick and buttons. The player script can't tell it from a real pad: it still reads everything through `PlayerControls`.

---

## Project layout

```
Assets/
  Characters/   Mixamo FBX: X Bot@Idle (model + avatar), Standard Walk, Running, Jumping
  Input/        PlayerControls.inputactions  (+ generated PlayerControls.cs)
  Animations/   Player.controller
  Scripts/
    Player/     PlayerController.cs, HeadLookIK.cs
    Level/      MovingPlatform.cs, CameraZone.cs, Goal.cs
  Scenes/       Platformer.unity   <- open this one
  Textures/ Materials/
```

Everything is set up by hand in the editor. Each rubric section below shows the Inspector of the objects it uses, and **"Building the level"** at the end covers the platforms.

![Hierarchy](screenshots/26_player_hierarchy.jpg)

---

## M1 – New Input System through the generated class (5 pts)

1. *Project Settings → Player → Active Input Handling* = **Input System Package (New)**.
2. *Create → Input Actions* → `PlayerControls`. Add the action map **Gameplay** with *Move* (Value / Vector2), *Jump*, *Sprint*, *Pause* and *ToggleIK* (Buttons).
3. Select the asset, tick **Generate C# Class**, then press **Apply**. Unity writes `PlayerControls.cs` next to it.

![Generate C# class](screenshots/01_generate_csharp_class.jpg)
![Action maps and bindings](screenshots/02_action_maps_and_bindings.jpg)

In `PlayerController.cs` the generated class is used like a normal C# object:

```csharp
controls = new PlayerControls();
controls.Gameplay.Jump.performed += _ => jumpQueued = true;   // buttons: events
...
moveInput = controls.Gameplay.Move.ReadValue<Vector2>();      // sticks/WASD: read every frame
```

Don't forget `OnEnable` / `OnDisable`: actions do nothing until you `Enable()` them.

## M2 – Cinemachine follow camera (4 pts)

* **Main Camera** gets a `CinemachineBrain`. It has no script of ours.
* **CM Follow Camera** is a `CinemachineCamera` with:
  * Tracking Target = `Player/CameraTarget`, an empty object at head height;
  * Position Control = **Follow**, Binding Mode *World Space*, offset (0, 3.5, -7);
  * Rotation Control = **Rotation Composer**.
* **Damping is tuned, not left at the default:**
  * position damping is (0.8, 0.5, 0.8). Y is a bit tighter, so jumps don't make the camera bob up and down too much;
  * the composer damping is 0.4.

![Cinemachine follow camera](screenshots/09_cinemachine_follow_camera.jpg)

`CameraTarget` is just an empty child of the Player at (0, 1.4, 0). Aiming at the feet looks wrong.
The **Default Blend** on the Brain (Ease In Out, 1.5 s) is what B2 uses later.

| CameraTarget | Main Camera → Cinemachine Brain |
|---|---|
| ![camera target](screenshots/29_camera_target.jpg) | ![brain](screenshots/30_cinemachine_brain.jpg) |

## M3 – Idle / Walk / Run blend tree (6 pts)

* **Import (Mixamo tip).**
  * `X Bot@Idle` → Rig: **Humanoid, Create From This Model**.
  * Every other FBX → **Humanoid, Copy From Other Avatar** → X Bot's avatar.
  * Clips: **Loop Time** on, and Root Transform rotation and position **Bake Into Pose**. The script moves the character, not the animation.
* **Blend tree.** *Locomotion* is a 1D blend tree on **Speed** with thresholds **Idle 0, Walk 2, Run 6**. These are the same numbers as `walkSpeed` and `runSpeed` in the script, so the feet match the ground speed.
* **Feeding it.** The script does `animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime)`. The last two arguments damp the value, so the blend slides smoothly.

* **The player object.** Two levels, so the collider and the animated model are separate:
  * `Player` (tag *Player*, at (0, 0.05, -2)) has the **CharacterController** (center Y 0.9, height 1.8, radius 0.3) and `PlayerController`.
  * Its child `XBot (model + Animator)` is the `X Bot@Idle` FBX dragged in from the Project window. Its **Animator** uses `Player.controller` and the X Bot avatar, with **Apply Root Motion off**. `HeadLookIK` (B1) is also here.
  * Drag the child into `PlayerController`'s *Animator* and *Head Look* slots.
  * Give the body a material: the Mixamo FBX comes in untextured.

| Player (root) | XBot child |
|---|---|
| ![player root](screenshots/27_player_root.jpg) | ![xbot](screenshots/28_xbot_animator_ik.jpg) |

![Copy avatar](screenshots/04_mixamo_rig_copy_avatar.jpg)
![Loop and bake](screenshots/05_clip_loop_and_bake_into_pose.jpg)
![Blend tree](screenshots/08_blend_tree_thresholds.jpg)
![Running](screenshots/10_run.jpg)

> **Bug we hit while testing.** We first fed Speed from `cc.velocity`. On the moving platform the bot was "walking" while standing still, because the platform's motion is part of that velocity.
> We now feed it the speed *we* asked for. A good thing to check in your own project.

## S1 – Two control schemes (2 pts)

In the actions asset there are two control schemes, **Keyboard&Mouse** and **Gamepad**, and every action has a binding in each. Whenever you switch device, the Console logs "Control scheme in use: ...". The Move callback checks `ctx.control.device is Gamepad`.

![Control schemes](screenshots/03_control_schemes.jpg)

## S2 – A second action map, switched at runtime (2 pts)

The **Pause** map has *Resume* (Esc / Start) and *Restart* (Space / South).

```csharp
controls.Gameplay.Disable();  controls.Pause.Enable();   Time.timeScale = 0f;   // pause
controls.Pause.Disable();     controls.Gameplay.Enable(); Time.timeScale = 1f;  // resume
```

Same key, different meaning: **Space jumps** in Gameplay, but **restarts the level** in Pause. While paused, WASD does nothing, because the Gameplay map is off.
There is no pause menu yet (Jam 4). The frozen game is the feedback, and the Console logs which map is active.

![Paused: the game is frozen, the status bar shows the Console message](screenshots/14_paused.jpg)
![Console: scheme, IK toggle, pause, resume](screenshots/19_console_scheme_ik_pause.jpg)

## S3 – Jump and Land states (2 pts)

The Jumping FBX is cut into three clips: **JumpUp**, **InAir** (loops) and **Land**.

| From → To | Condition | Exit time |
|---|---|---|
| Locomotion → Jump | `Jump` trigger | off |
| Jump → Fall | `VerticalSpeed < 0` | off |
| Locomotion → Fall | `Grounded == false` (walked off a ledge) | off |
| Fall → Land | `Grounded == true` | off |
| Land → Locomotion | after 70 % of the clip, or at once if `Speed > 1` | on / off |

`Grounded` uses a little **coyote time** (0.15 s). Without it the Animator flickers into *Fall* on every small step.

![Animator states](screenshots/07_animator_states.jpg)
![Jump](screenshots/11_jump.jpg)

## S4 – PBR material and lighting (1 pt)

* **Material.** `Stone_PBR` is URP Lit with an albedo map and a **normal map**. Its texture import type is set to *Normal map*, which is the step everyone forgets.
* **Lighting.** A warm directional light at a low angle gives long shadows: rotation (40, -35, 0), intensity 1.4, a light cream colour.
  In *Window → Rendering → Lighting → Environment*, Environment Lighting Source is **Gradient** (sky, equator, ground colours) and **Fog** is on (Exponential, 0.012).
  A **Global Volume** (*GameObject → Volume → Global Volume*) uses the template's `SampleSceneProfile`, which has **Bloom**. The gem and orb materials have **Emission** ticked, so they glow.

| Directional Light | Lighting → Environment |
|---|---|
| ![sun](screenshots/33_sun_light.jpg) | ![environment](screenshots/34_lighting_environment.jpg) |

![Global volume](screenshots/35_global_volume.jpg)

## B1 – Head look-at IK (2 pts)

`HeadLookIK.cs` sits **on the same object as the Animator**, and the layer has **IK Pass** ticked (Animator window → Layers → the gear icon).
The thing it looks at, `LookTarget (glowing orb)`, is a plain Sphere at (-3.2, 2.2, 2.5) with its collider removed; drag it into *Look Target*.

| Layer settings | LookTarget |
|---|---|
| ![ik pass](screenshots/36_layer_ik_pass.jpg) | ![look target](screenshots/25_look_target.jpg) |

 Within 7 m of the glowing orb, the head and upper body turn towards it; the weight fades in and out. Press **I** to compare.

| IK on | IK off |
|---|---|
| ![on](screenshots/12_head_ik_on.jpg) | ![off](screenshots/13_head_ik_off.jpg) |

## B2 – Second Cinemachine camera with a blend (1 pt)

`CM Vista Camera` has priority 0. A trigger box around the moving-platform section (`CameraZone.cs`) raises it to 20 while the player is inside. The Brain then **blends** to it (Default Blend: Ease In Out, 1.5 s), and blends back when the player leaves.
There is no camera math in our code, just priorities.

* `CM Vista Camera` at (13, 9, 27): a CinemachineCamera with only *Look At Target* = CameraTarget and a Rotation Composer, so it stays put and turns to watch you. Priority 0.
* `CameraZone` at (0, 4, 27.5): an empty object with a **Box Collider, Is Trigger**, size (8, 8, 14), and `CameraZone` with the vista camera in its slot.

| Vista camera | Trigger zone |
|---|---|
| ![vista inspector](screenshots/31_vista_camera.jpg) | ![zone](screenshots/32_camera_zone.jpg) |

| Follow camera | Vista camera (after the blend) |
|---|---|
| ![before](screenshots/15_follow_cam_before_zone.jpg) | ![vista](screenshots/16_vista_camera_blend.jpg) |

![Riding the platform](screenshots/17_riding_moving_platform.jpg)

Touching the gem finishes the level: the gem disappears and the Console says "LEVEL COMPLETE!". A real results screen comes in Jam 4.

![Level complete: the gem is gone](screenshots/18_level_complete.jpg)
![Console: level complete](screenshots/20_console_level_complete.jpg)

---

## Building the level

The level is just scaled cubes (*GameObject → 3D Object → Cube*) under an empty `Level` object. The default Box Collider already fits each one.

![Level layout](screenshots/21_level_layout.jpg)

| Platform | Position (centre) | Scale | Material |
|---|---|---|---|
| Start | (0, -0.5, 0) | (8, 1, 8) | Grass |
| P1 | (0, -0.5, 9) | (4, 1, 4) | Stone_PBR (3 m gap: run and jump) |
| P2_Up / P3_Up | (4, 0.5, 14) / (0, 1.5, 19) | (3, 1, 3) | Stone_PBR, each one step higher |
| MovingPlatform | (0, 1.75, 24) | (3, 0.5, 3) | orange; `MovingPlatform` script, Travel (0, 0, 7), Cycle 4 s |
| P4 | (0, 1.5, 37) | (5, 1, 5) | Stone_PBR |
| Stair1 / Stair2 | (3, 2.5, 41.5) / (6, 3.5, 43.5) | (2.5, 1, 2.5) | Stone_PBR |
| GoalPlatform | (6, 4.5, 48) | (6, 1, 6) | Grass |

The moving platform is **not** under `Level`, because it is the one thing that moves. A CharacterController isn't carried along automatically, so `MovingPlatform` remembers how far it moved this frame (`Delta`), and `PlayerController` adds that to its own motion while standing on it.
The **GoalGem** is a Cube at (6, 6.2, 48), rotated (45, 0, 45), scale 0.7, with **Is Trigger** ticked and the `Goal` script.

| A platform | Moving platform | Goal gem |
|---|---|---|
| ![platform](screenshots/22_platform_inspector.jpg) | ![moving](screenshots/23_moving_platform.jpg) | ![gem](screenshots/24_goal_gem.jpg) |

## Demo order (rubric order)

1. Start with a jump across the first gap: it reads as a platformer.
2. **M1** – move and jump, then open `PlayerControls`.
3. **M2** – jump around and watch the camera.
4. **M3** – idle → walk → Shift run, with the Animator window open.
5. **S1** – keyboard, then gamepad (watch the Console).
6. **S2** – Esc (the game freezes, WASD does nothing), then Space restarts.
7. **S3** – jump with the Animator visible.
8. **S4** – stone material and lighting.
9. **B1** – the orb, pressing I.
10. **B2** – the moving platform section.
