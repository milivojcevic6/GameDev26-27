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
| `Editor/PuzzleRoomBuilder.cs` | *GameJam1 → Build Puzzle Room*: lays out the grey-box geometry |

## Step 3 – Tags, layers, collision matrix (M4)
Add the tag **Pushable** and the layers **Player / Pushable / Decoration**. Then, in *Physics →
Settings*, untick the whole Decoration column so the bushes are purely visual and the player walks
through them.

![layers](screenshots/04_tags_and_layers.jpg)
![matrix](screenshots/05_collision_matrix.jpg)

## Step 4 – Grey-box the room
*GameJam1 → Build Puzzle Room* creates `PuzzleRoom.unity`. Placing 30 cubes by hand teaches
nothing, so a small editor script does it.

![room](screenshots/06_room_built.jpg)

## Step 5 – PBR material (S1) and prefab variant (B1)
1. Select `Textures/Crate_Normal` and set **Texture Type → Normal map**, then press **Apply**.
2. *Create → Material* `Crate_PBR` (URP/Lit). Set **Base Map** = Crate_Albedo, **Normal Map** = Crate_Normal and **Smoothness** = 0.2.
3. Drag the material onto the block, then drag the block into `Prefabs/` to make it a prefab.
4. Right-click the prefab and choose *Create → **Prefab Variant*** to make `HeavyBlock`. Override **scale 1.5** and **mass 4**. The blue bars in the Inspector mark the overrides.

![normal map](screenshots/07_normal_map_import.jpg)
![material](screenshots/08_pbr_material.jpg) ![preview](screenshots/09_pbr_preview.jpg)
![variant](screenshots/10_heavyblock_variant.jpg)
![wiring](screenshots/11_gamemanager_wiring.jpg)

## Step 6 – Joints (S2, S3, B2)
| Object | Joint | Settings |
|---|---|---|
| Gate | **HingeJoint** | Anchor (-0.5,0,0), Axis (0,1,0), Use Spring, Spring 300, Damper 30. `PuzzleManager` moves the spring's target angle. |
| SpringPlatform | **SpringJoint** | Spring 60, Damper 1. A bouncy pad. |
| BreakablePlank | **FixedJoint** | **Break Force 150**. Smash it with the Rigidbody player. |

![hinge](screenshots/12_hinge_joint.jpg)
![spring](screenshots/13_spring_joint.jpg)
![fixed](screenshots/14_fixed_joint_break_force.jpg)

## Step 7 – Play-test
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
