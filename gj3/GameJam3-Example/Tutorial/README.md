# Game Jam 3 – example solution: "The Ward" (survival horror)

A dark hospital ward at night. Two creatures walk the halls: a slow **Stalker** that sees far and a fast **Runner** that guards the key room.
Grab the key, which sets off the alarm and unlocks the exit, and get out. Your flashlight battery runs down, so pick up the spare batteries on the way.

As in Jam 2, it is deliberately small. The goal is to show **every rubric item once, clearly**, using only what we've covered so far.
There is **no on-screen text**: menus and HUDs are Jam 4. The game talks to you through the world (lights, colours, doors), and to the developer through `Debug.Log` in the Console.

Unity 6.3 LTS · URP · AI Navigation 2.0 · player reused from Jam 2 (X Bot, Input System, Cinemachine)

| Control | Keyboard & Mouse | Gamepad |
|---|---|---|
| Move / Run | WASD / Shift | Left stick / stick press |
| Flashlight on/off | F | Y / North |
| Open / close the side door | E (when close to it) | X / West |
| Pause / back to checkpoint while paused | Esc / Space | Start / A |


## Demo video

[▶ demo_video.mp4](demo_video.mp4) - 80 seconds of play: the flashlight, checkpoint A and a battery, the Stalker spotting us (red eyes) and catching us (back to checkpoint A), sneaking to checkpoint B once it walks away, pause, closing the side door, the Runner catching us (back to B), the key with the alarm, and the escape.

**How it was made.** `Assets/Demo/` is a small recording tool, **not part of the jam solution**: you don't need anything like it for your own jam.
In the editor, **Demo → Record 80 s gameplay video** opens the scene, presses Play and lets an *autopilot* play the game while `DemoRecorder` writes the Game view to `Tutorial/demo_video.mp4` (Unity's built-in `MediaEncoder`, editor-only).
**Demo → Play the autopilot (no recording)** runs the same thing without saving a video.
`Time.captureFramerate = 30` makes every frame exactly 1/30 s long, so the run is the same every time and the video never stutters.
The autopilot (`WardAutopilot.cs`) adds a **virtual gamepad** to the Input System, like in Jam 2, and finds its way between rooms with `NavMesh.CalculatePath` on the same NavMesh the enemies use.

---

## Project layout

```
Assets/
  Characters/   the same Mixamo X Bot FBX files as Jam 2 (player and enemies)
  Input/        PlayerControls.inputactions, copied from Jam 2 (+ Flashlight and Interact actions)
  Animations/   Player.controller (Jam 2), Enemy.controller (Idle / Walk / Run blend tree)
  Enemies/      Stalker.asset, Runner.asset     <- the two EnemyData ScriptableObjects
  Prefabs/      Enemy.prefab                    <- ONE prefab, both enemies use it
  Scripts/
    Player/     PlayerController.cs (Jam 2 + checkpoint respawn), Flashlight.cs
    Enemy/      EnemyData.cs, EnemyAI.cs
    Level/      KeyPickup.cs, SlidingDoor.cs, Checkpoint.cs, BatteryPickup.cs, AlarmLight.cs, ExitZone.cs
  Scenes/       Ward.unity   <- open this one
```

The brief says "reuse your Jam 2 player", so the player is a copy of Jam 2. The only additions are a `Respawn()` for S2 and a flashlight.
All the new work is the enemy and the game state.

Everything is placed by hand in the editor. The rubric sections show the objects they use, and **"Building the ward"** at the end covers the rest (rooms, player, lights).

![Hierarchy](screenshots/20_hierarchy.jpg)

---

## M1 – NavMesh enemy that patrols and chases (6 pts)

1. `Level (NavMesh Surface)` is the root of the floor and walls. It has a **NavMesh Surface** (Collect Objects: *Children*, Use Geometry: *Physics Colliders*).
2. Select it and click **Bake**. The blue overlay is the walkable area.
3. The enemy has a **NavMesh Agent** (radius 0.35, stopping distance 0.2), and `EnemyAI.cs` walks between its patrol points.

![NavMesh bake](screenshots/05_navmesh_bake.jpg)

![The baked NavMesh (blue) over the whole ward. The pink patch is the mud.](screenshots/19_level_overview.jpg)

The enemy "notices" you in `CanSeePlayer()`, which goes beyond a plain distance check:

* within `sightRange` **and** inside the `fieldOfView` cone, **and** a raycast to the player hits nothing (no seeing through walls), **or**
* closer than `hearingRange` (2.5 m), from any direction. You can't sneak right up behind it.

**How you see the state without any UI:** the enemy's eye light changes colour. It is pale white on patrol, red when chasing and yellow when searching.
The `State` field in the Inspector also updates live, and the Console logs "Stalker spotted you!".

| Patrol (white eyes) | Spotted, chasing (red eyes) |
|---|---|
| ![patrol](screenshots/06_patrol_white_eyes.jpg) | ![chase](screenshots/07_chase_red_eyes.jpg) |

## M2 – Animation driven by agent velocity (3 pts)

`Enemy.controller` is the Jam 2 blend tree again (Idle 0, Walk 1.5, Run 5), and the speed comes from the agent:

```csharp
animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
```

`agent.speed` is set to `data.patrolSpeed` while patrolling and to `data.chaseSpeed` while chasing. The blend tree then does the rest: the enemy walks, runs, and idles when it waits at a patrol point.
**Apply Root Motion is off.** The agent moves the enemy, not the animation.

![Chase, running](screenshots/09_chase_again.jpg)

## M3 – Two variants from one prefab via ScriptableObjects (6 pts)

`EnemyData.cs` is `[CreateAssetMenu(menuName = "Horror/Enemy Data")]`. *Right-click → Create → Horror → Enemy Data* gives two assets:

| | Stalker | Runner |
|---|---|---|
| Patrol / chase speed | 1.0 / 3.0 | 1.8 / 5.0 |
| Sight range | 11 m | 6 m |
| Field of view | 120° | 90° |
| Search time | 7 s | 2.5 s |
| Body material | dark green | red |

| Stalker.asset | Runner.asset |
|---|---|
| ![stalker](screenshots/01_enemydata_stalker.jpg) | ![runner](screenshots/02_enemydata_runner.jpg) |

**Making the prefab.** Create an empty object `Enemy` and add a **NavMesh Agent** (radius 0.35, height 1.8, angular speed 360, acceleration 12, stopping distance 0.2) and `EnemyAI`.
Drag the `X Bot@Idle` FBX in as a child called `Model`: its Animator gets `Enemy.controller`, with **Apply Root Motion off**. Drag `Model` into EnemyAI's *Animator* slot.
Add a child **Point Light** `Eye Glow` at (0, 1.7, 0.3), range 3, intensity 1.5. EnemyAI finds it and recolours it per state.
Drag `Enemy` into `Prefabs/`. *Data*, *Player* and *Patrol Points* stay empty in the prefab, because they are different for every enemy in the scene.

![Enemy prefab in prefab mode](screenshots/24_enemy_prefab_mode.jpg)

| Model (Animator) | Eye Glow |
|---|---|
| ![model](screenshots/25_enemy_model_animator.jpg) | ![eyes](screenshots/26_enemy_eye_glow.jpg) |

**Placing the enemies.** Drag the prefab into the scene twice. For each one, fill in *Data* (Stalker or Runner), *Player* and *Patrol Points*. The patrol points are empty objects, kept together under `Enemy - Stalker patrol route` and `Enemy - Runner patrol route`.
The Stalker's two points are at (-11, 0, 0) and (11, 0, 0), straight across the mud (B2). The Runner walks a loop in the key room.

Both enemies in the scene are instances of the **same `Enemy.prefab`**. The bold fields are per-instance overrides, and the only real difference is which asset is in the *Data* slot:

![Enemy instance inspector](screenshots/03_enemy_prefab_inspector.jpg)

The Stalker is slow, but it spots you from across the hall and keeps searching for a long time. The Runner is half blind, but if it sees you, it is faster than you.

## S1 – An event with several listeners (2 pts)

`KeyPickup` has `public UnityEvent onPickedUp`. In the Inspector it has **three** listeners:

1. `Exit Door → SlidingDoor.Open()`: the locked exit slides up.
2. `Alarm Light → AlarmLight.TurnOn()`: the hall starts pulsing red.
3. `Enemy - Stalker → EnemyAI.HearAlarm()`: the Stalker heard it and comes to look. It switches to *Search* at your position.

The key is a small Cube at (-12.5, 1, 12.5) with **Is Trigger** ticked (collider size (3, 6, 6), so it's easy to grab) and `KeyPickup`. In the *On Picked Up* list, click **+** three times and drag in each object, then pick its function.

| Exit Door: carving obstacle + SlidingDoor, *Start Open* off | Alarm Light: red point light at intensity 0 + AlarmLight |
|---|---|
| ![exit door](screenshots/27_exit_door.jpg) | ![alarm](screenshots/29_alarm_light.jpg) |

The key doesn't know any of them exist. Adding a fourth reaction (a sound, say) is one more **+** in the Inspector, with no code change.

![UnityEvent listeners](screenshots/15_key_unityevent.jpg)

| Before | After the pickup: alarm, exit open |
|---|---|
| ![key room](screenshots/14_key_room.jpg) | ![event](screenshots/16_key_picked_alarm.jpg) |

![Console: key picked up, Stalker heard the alarm](screenshots/17_console_key_event.jpg)

> **Bug we hit.** While testing we switched the Stalker off, and picking up the key threw an error, because the event still called `HearAlarm()` on the inactive enemy. Fix: `if (!isActiveAndEnabled) return;` at the top of `HearAlarm()`.

## S2 – Checkpoints (2 pts)

`Checkpoint.cs` is a trigger. It calls `player.SetCheckpoint(transform.position)` and its lamp turns green. When an enemy catches you, `EnemyAI` calls `player.Respawn()`, which puts you back at the last checkpoint. The scene does not reload. The enemy is warped back to its start too, so you don't spawn into its arms.

```csharp
// PlayerController.Respawn() - the CharacterController must be OFF while we teleport
cc.enabled = false;
transform.position = checkpoint;
cc.enabled = true;
```

Each checkpoint is a flat Cylinder (scale (1.8, 0.03, 1.8)). We **removed the Capsule Collider** and added a **Box Collider, Is Trigger**, size (1, 60, 1), because the cylinder is only 0.03 tall, so the trigger has to be stretched upwards. It also has a child point light `Glow`, which goes in the *Glow* slot.

![Checkpoint](screenshots/30_checkpoint.jpg)

![Console: spotted, caught, back to the checkpoint](screenshots/10_console_spotted_caught.jpg)

## S3 – Carving obstacle (2 pts)

The side door into the key room has a **NavMesh Obstacle** with **Carve** ticked. Press **E** near it to close it. It then cuts a hole in the NavMesh, so the agents' paths go through the other doorway.

![Obstacle inspector](screenshots/11_side_door_obstacle.jpg)

| Door open | Door closed (path cut) |
|---|---|
| ![open](screenshots/12_side_door_open.jpg) | ![closed](screenshots/13_side_door_closed.jpg) |

The doors are **not** children of the NavMesh Surface object. If they were, the bake would treat them as walls forever. They are runtime obstacles, so they live under a separate `Doors` root.

## S4 – Materials and lighting (1 pt)

* **Material.** `Floor_Tiles_PBR` is URP Lit with an albedo map and a **normal map**. The normal texture's import type is *Normal map*.
* **Lighting for the mood.** The default sun is renamed *Moonlight*, turned blue and dimmed to 0.12. There's flat dark-blue ambient and exponential fog (0.035).
  Three warm room lamps cast shadows and the rest don't, because every shadowed point light costs 6 shadow maps.
  The Global Volume adds vignette, bloom (for the enemies' glowing eyes) and ACES tonemapping.
  In *Window → Rendering → Lighting → Environment*: Skybox Material **None**, Environment Lighting Source **Color** (almost black blue), Fog on (Exponential, 0.035, black). The Main Camera's Environment → Background Type is *Solid Color*, black.
  The Global Volume uses its own profile, `HorrorVolume` (*Create → Volume Profile*): Vignette 0.45, Bloom (threshold 0.9, intensity 1.2), Tonemapping ACES.

| Moonlight | A room lamp (shadows on) |
|---|---|
| ![moon](screenshots/32_moonlight.jpg) | ![lamp](screenshots/33_lamp_hall.jpg) |

![Lighting environment](screenshots/34_lighting_environment.jpg)

![Global volume](screenshots/35_global_volume.jpg)

* **The flashlight** (spot light on the player) is the main light source. It drains over 90 s, and it flickers when it is low, so you *see* the battery running out. **Batteries** are the scarce resource.

## B1 – Three AI states (2 pts)

`enum State { Patrol, Chase, Search }`. When the enemy loses sight of you, it goes to `lastSeen`, looks around for `data.searchTime` seconds, and only then returns to patrol.
Here the Stalker lost us behind the crate. Its eyes turn yellow and it walks to the spot where it last saw us. A moment later it found us again (red, the M2 screenshot above).

![Search, yellow eyes](screenshots/08_search_yellow_eyes.jpg)

## B2 – NavMesh area cost (1 pt)

*Window → AI → Navigation → Areas*: **User 3 = Mud, cost 5**. The brown patch in the middle of the hall is a flat Cube (scale (8, 0.02, 5)) under `Level` with a **NavMesh Modifier** (Override Area → Mud). Bake again after adding it.
The Stalker's patrol route goes from one side of the hall to the other, straight across the mud. It walks **around** the patch (along z ≈ 2.5) instead of through it. You can see it in the Scene view with the agent selected.

| Navigation → Areas | Mud: NavMesh Modifier |
|---|---|
| ![Navigation areas](screenshots/04_navigation_areas_mud.jpg) | ![mud](screenshots/21_mud_modifier.jpg) |

---

## Building the ward

**Rooms.** An empty object `Level (NavMesh Surface)` holds everything the NavMesh is baked from: a 30 × 30 floor, walls (Cubes, 3 m high, 0.4 m thick), four crates for cover and the mud patch.
The ward is three rooms from south to north: the start room, the hall (with the mud) and the key room. Walls at z = -6 and z = 6 separate them. The start room has one doorway into the hall, and the key room has two (west and east). The exit is a 2 m gap in the north wall, with a small floor piece behind it.
After changing anything under `Level`, **Bake** again.

**Doors** are not under `Level` (see S3), but under a separate empty `Doors`. The side door at (10, 1.5, 6) has a NavMesh Obstacle (Box, **Carve**) and `SlidingDoor` with *Open Offset* (2.2, 0, 0) and our *Player* in its slot, so E works.
**ExitZone** at (0, 1, 16.3) is a Box Collider trigger (2, 2, 1.5) with `ExitZone`.

![Exit zone](screenshots/28_exit_zone.jpg)

**Player.** It is the Jam 2 player: `Player` (tag *Player*, at (0, 0.05, -12)) with a CharacterController and `PlayerController`, the XBot child with the Animator, and an empty `CameraTarget` child at (0, 1.2, 0).
New here: a child **Spot Light** `Flashlight` at (0, 1.3, 0.35), rotated 20° down, range 18, spot angle 60, intensity 25, soft shadows, and the `Flashlight` script on the Player with both slots filled.

| Player | Flashlight |
|---|---|
| ![player](screenshots/22_player_root.jpg) | ![flashlight](screenshots/23_flashlight.jpg) |

**Batteries** are tiny Cylinders with the collider swapped for a **Sphere Collider, Is Trigger**, radius 4 (in local units, which is 0.8 m in the world), plus `BatteryPickup`.

![Battery](screenshots/31_battery.jpg)

**Camera.** It works like Jam 2: the Main Camera has a CinemachineBrain, and `CM Follow Camera` follows CameraTarget. The offset is (0, 15, -6.5), high and steep, so the walls hide less and you can see who is coming.

![Follow camera](screenshots/36_cm_follow_camera.jpg)

If the Bake button seems to do nothing, check the *NavMesh Data* field of the surface. If it is empty, click Bake again. Without a baked NavMesh, the enemies print "SetDestination can only be called on an active agent...".

## Demo order (rubric order)

Keep the **Console** visible next to the Game view. It is where the game "speaks".

1. Start in the dark start room with the flashlight on, and step into the hall. The Stalker spots you, and its eyes go from white to red: **M1 + M2 + genre** in one moment.
2. **M1**: Scene view with the Navigation overlay. Patrol, then chase.
3. **M2**: watch the walk turn into a run when the eyes turn red.
4. **M3**: the Runner in the key room, then open Stalker.asset and Runner.asset side by side.
5. **S2**: touch checkpoint B, get caught, and respawn there.
6. **B1**: break line of sight behind a crate. The eyes turn yellow (*Search*), then white (*Patrol*).
7. **S3**: close the side door with E and show the gap in the NavMesh overlay.
8. **S1**: grab the key: the alarm, the exit door and the Stalker coming to look.
9. **B2**: the Navigation Areas window, and the Stalker walking around the mud.
10. **S4**: the floor material, the lighting and the flickering flashlight. Then escape ("YOU ESCAPED!" in the Console).

![Console: escaped](screenshots/18_console_escaped.jpg)
