# Game Jam 1 – Physics & Puzzle: a worked example

A small physics puzzle room built in **Unity 6.3 LTS (URP)**, showing one way to meet every
Game Jam 1 rubric item. Open `Assets/Scenes/PuzzleRoom.unity` and press Play.

**The puzzle:** both red plates need a block on them before the hinged gate opens. One block is
easy to reach. The heavy one is locked in an alcove behind a wooden plank. The blue **Rigidbody**
player can smash the plank but is too weak to push the heavy crate. The orange
**CharacterController** player can push the crate but can't break the plank. So you need **both
players (Tab)**. Walk through the open gate and collect the golden orb.

There is **no on-screen text**. UI (Canvas, TextMeshPro) comes later in the course, so this game
"talks" only through the world (capsule colour, the gate, the orb disappearing) and through
`Debug.Log`. Keep the **Console** window open while you play.

| Key | Action |
|---|---|
| WASD / arrows | move (legacy `Input.GetAxis`) |
| Space | jump |
| Tab | switch Rigidbody ⇄ CharacterController player |
| R | destroy + re-spawn the light block |


## Demo video

[▶ demo_video.mp4](demo_video.mp4) - 80 seconds of the puzzle being solved: switching players, respawning the block, the bush and the spring platform, pushing the light block onto plate A, the Rigidbody player smashing the plank, the CharacterController player pushing the heavy crate onto plate B, the gate opening and the orb.

**How it was made.** `Assets/Demo/` is a small recording tool, **not part of the jam solution**: you don't need anything like it for your own jam.
In the editor, **Demo → Record 80 s gameplay video** opens the scene, presses Play and lets an *autopilot* play the game while `DemoRecorder` writes the Game view to `Tutorial/demo_video.mp4` (Unity's built-in `MediaEncoder`, editor-only).
**Demo → Play the autopilot (no recording)** runs the same thing without saving a video.
`Time.captureFramerate = 30` makes every frame exactly 1/30 s long, so the run is the same every time and the video never stutters.
The autopilot (`PuzzleAutopilot.cs`) can't press real keys, and this project uses the legacy `Input` class, so it writes the players' input fields directly (through reflection) every frame - the same values `Input.GetAxis` would have put there.

---

## Step 1 – Fix *Active Input Handling* first (M2)
New Unity 6 projects use the **new** Input System only, and every `Input.GetAxis` call then throws an error.
*Edit → Project Settings → Player → Other Settings → Active Input Handling → **Both***. Unity restarts the editor.

![before](screenshots/01_input_handling_before.jpg)
![restart](screenshots/02_restart_dialog.jpg)
![after](screenshots/03_input_handling_both.jpg)

## Step 2 – Scripts (M1, M2, M3, M5)
All scripts are in `Assets/Scripts`. Each one starts with a comment block that explains it.

| Script | What it shows |
|---|---|
| `Player/PlayerRigidbodyMover.cs` | input in `Update`, `AddForce` in `FixedUpdate` |
| `Player/PlayerCharacterControllerMover.cs` | the same movement with `CharacterController.Move` in `Update` |
| `Player/PlayerSwitcher.cs` | **Tab** toggles the two players and logs which one is active to the Console |
| `Camera/FollowCamera.cs` | hand-made follow camera in `LateUpdate` (no Cinemachine) |
| `Puzzle/PressurePlate.cs` | trigger plate that only counts objects tagged `Pushable` |
| `Puzzle/PuzzleManager.cs` | opens the gate only when **all** plates are pressed |
| `Puzzle/BreakablePlank.cs` | `OnJointBreak` reacts when the FixedJoint snaps |
| `Puzzle/BlockSpawner.cs` | `Instantiate` / `Destroy` on R |
| `Puzzle/GoalPickup.cs` | spinning orb that is `Destroy`ed when collected |

## Step 3 – Tags, layers, collision matrix (M4)
Add the tag **Pushable** and the layers **Player / Pushable / Decoration**. Then, in *Physics →
Settings*, untick the whole Decoration column so the bushes are purely visual and the player walks
through them.

![layers](screenshots/04_tags_and_layers.jpg)
![matrix](screenshots/05_collision_matrix.jpg)

## Step 4 – Grey-box the room
*File → New Scene*, save it as `Scenes/PuzzleRoom.unity`. Everything is built from Unity's own
primitives (*GameObject → 3D Object → Cube / Sphere / Capsule*). Scale them in the Transform and
drag a material onto each one.

![room](screenshots/06_room_built.jpg)

**Floor and walls.** Make an empty object `Level` and put the static geometry under it. You only
need the Transform: position and scale. The default Box Collider already fits the cube.

| Object | Position | Scale |
|---|---|---|
| Floor | (0, -0.5, 0) | (20, 1, 20) |
| Wall_South / Wall_East / Wall_West | (0, 1.5, -10.5) / (10.5, 1.5, 0) / (-10.5, 1.5, 0) | (22, 3, 1) / (1, 3, 22) / (1, 3, 22) |
| Wall_North_L / Wall_North_R | (-6.25, 1.5, 10.5) / (6.25, 1.5, 10.5) | (9.5, 3, 1), with a 3 m gap between them for the gate |
| Goal_Floor + three Goal_Walls | small 6 × 7 room behind the gap | |
| Alcove_Wall | (7.5, 1.5, -5.5) | (5, 3, 1), boxes in the heavy crate's corner |

![hierarchy and a wall](screenshots/06b_hierarchy_wall.jpg)

**Bushes** are spheres on the **Decoration** layer. Thanks to the collision matrix (Step 3) the
players walk straight through them.

![bush](screenshots/06c_bush_decoration.jpg)

**Pressure plates** (`Plate_A` at (-5, 0.05, 4), `Plate_B` at (5, 0.05, 4), scale (1.6, 0.1, 1.6)):
tick **Is Trigger** on the Box Collider and add `PressurePlate`. The plate is only 0.1 m thin, so we
stretch the trigger upwards: **Size Y = 10, Center Y = 5** (local units, so that is 1 m in the world).
Otherwise a block resting on the plate might not overlap the trigger.

![plate](screenshots/06d_plate_trigger.jpg)

**Player_Rigidbody**: a Capsule at (0, 1, -7), tag **Player**, layer **Player**. Add a
**Rigidbody** (Interpolate, Continuous collision, so it can't tunnel through the plank) and
`PlayerRigidbodyMover`.

![rigidbody player](screenshots/06e_player_rigidbody.jpg)

**Player_CharacterController**: a second Capsule at the same spot, same tag and layer. **Remove the
Capsule Collider** (the CharacterController is its own collider), add a **CharacterController** and
`PlayerCharacterControllerMover`. **Untick the object** at the top of the Inspector, because only one
player is active at a time.

![character controller player](screenshots/06f_player_charactercontroller.jpg)

**Camera**: put the Main Camera at (0, 13, -13), add `FollowCamera` and drag `Player_Rigidbody` into
*Target*.

![follow camera](screenshots/06g_follow_camera.jpg)

**Goal orb**: a Sphere at (0, 1, 15.5), scale 0.8, **Is Trigger** ticked, plus `GoalPickup`.

![goal orb](screenshots/06h_goal_orb.jpg)

**The rest of the cubes** (`Gate`, `BreakablePlank`, `SpringPlatform`, `PushableBlock`) get their
Rigidbody and joint in Steps 5 and 6.

**GameManager**: an empty object with `PlayerSwitcher`, `PuzzleManager` and `BlockSpawner`. Add an
empty child `BlockSpawnPoint` at (-5, 1, -2). Drag the players and the camera into `PlayerSwitcher`, both plates
into `PuzzleManager → Plates`, and the spawn point and block into `BlockSpawner`. *Gate Hinge* and
*Block Prefab* can only be filled after Steps 5 and 6, so we finish this in Step 7.

## Step 5 – PBR material (S1) and prefab variant (B1)
1. Select `Textures/Crate_Normal` and set **Texture Type → Normal map**, then press **Apply**.
2. *Create → Material* `Crate_PBR` (URP/Lit). Set **Base Map** = Crate_Albedo, **Normal Map** = Crate_Normal and **Smoothness** = 0.2.
3. Drag the material onto the block, then drag the block into `Prefabs/` to make it a prefab.
4. Right-click the prefab and choose *Create → **Prefab Variant*** to make `HeavyBlock`. Override **scale 1.5** and **mass 4**. The blue bars in the Inspector mark the overrides.

![normal map](screenshots/07_normal_map_import.jpg)
![material](screenshots/08_pbr_material.jpg) ![preview](screenshots/09_pbr_preview.jpg)
![variant](screenshots/10_heavyblock_variant.jpg)

## Step 6 – Joints (S2, S3, B2)
A joint needs a **Rigidbody** on the same object, so add that first: Gate mass 5, BreakablePlank
mass 2 (scale (0.3, 2, 3.9), a little smaller than the opening, see bug 1 below), and
SpringPlatform with *Constraints → Freeze Position X, Z* and *Freeze Rotation X, Y, Z* so it only
bobs up and down. Then *Add Component* the joint:

| Object | Joint | Settings |
|---|---|---|
| Gate | **HingeJoint** | Anchor (-0.5,0,0), Axis (0,1,0), Use Spring, Spring 300, Damper 30. `PuzzleManager` moves the spring's target angle. |
| SpringPlatform | **SpringJoint** | Spring 60, Damper 1. A bouncy pad. |
| BreakablePlank | **FixedJoint** | **Break Force 150**. Smash it with the Rigidbody player. |

![hinge](screenshots/12_hinge_joint.jpg)
![spring](screenshots/13_spring_joint.jpg)
![fixed](screenshots/14_fixed_joint_break_force.jpg)

## Step 7 – Wire up the GameManager
Now that the gate has its HingeJoint and `PushableBlock` is a prefab, finish the GameManager:

![wiring](screenshots/11_gamemanager_wiring.jpg)

## Step 8 – Play-test
![play](screenshots/15_play_rigidbody.jpg)
![snap](screenshots/16_plank_snapped.jpg)
![cc](screenshots/17_charactercontroller_mode.jpg)
![gate](screenshots/18_gate_open.jpg)
![solved](screenshots/19_puzzle_solved.jpg)
![respawn](screenshots/20_respawn_clone.jpg)
![tweak](screenshots/21_live_tweak.jpg)

What the Console printed during these two runs:

![console 1](screenshots/23_console_switch_snap_respawn.jpg)
![console 2](screenshots/24_console_gate_solved.jpg)

---

## Bugs we hit while testing (and what they teach)
1. **The plank snapped before we touched it.** It overlapped the floor and walls, so on the first
   frame the physics engine pushed them apart and the force broke the joint. *Lesson:* breakable
   objects must not overlap anything at start.
2. **The broken plank jammed against the heavy crate.** It fell inwards and leaned on the crate.
   *Lesson:* leave room for things to fall. We made the alcove 1 m deeper and the plank shorter.
3. **The plate stayed pressed after pressing R.** Unity **does not call `OnTriggerExit` when an
   object is destroyed** inside a trigger. *Fix:* `PressurePlate` keeps a list of the blocks on it
   and removes destroyed ones every frame.

![fix](screenshots/22_plate_fix_console.jpg)

## Rubric checklist
| # | Where to show it in the demo |
|---|---|
| M1 | Press Tab: the active capsule changes (blue Rigidbody / orange CharacterController) and the Console prints "Now playing: ..." |
| M2 | WASD / gamepad, and *Active Input Handling = Both* |
| M3 | The follow camera (`FollowCamera`, LateUpdate) |
| M4 | Plates (triggers), and walking through bushes (Decoration layer, collision matrix) |
| M5 | In Play mode, change `Move Force` on Player_Rigidbody (25 → 80) |
| S1 | Crate_PBR on both crates (albedo + normal map) |
| S2 | The gate HingeJoint swings open |
| S3 | The SpringJoint bouncy platform |
| S4 | The gate opens only when both plates are pressed |
| B1 | PushableBlock → HeavyBlock variant (scale and mass overridden) |
| B2 | Ram the plank: "Plank snapped!" appears in the Console |
| B3 | R: Destroy + Instantiate the block. The orb is Destroyed when collected. |
