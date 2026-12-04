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
    Editor/     HorrorBuilder.cs   (one-click setup for us; you would place these objects by hand)
  Scenes/       Ward.unity   <- open this one
```

The brief says "reuse your Jam 2 player", so the player is a copy of Jam 2. The only additions are a `Respawn()` for S2 and a flashlight.
All the new work is the enemy and the game state.

---

## M1 – NavMesh enemy that patrols and chases (6 pts)

1. `Level (NavMesh Surface)` is the root of the floor and walls. It has a **NavMesh Surface** (Collect Objects: *Children*, Use Geometry: *Physics Colliders*).
2. Select it and click **Bake**. The blue overlay is the walkable area.
3. The enemy has a **NavMesh Agent** (radius 0.35, stopping distance 0.2), and `EnemyAI.cs` walks between its patrol points.

![NavMesh bake](screenshots/05_navmesh_bake.jpg)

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

Both enemies in the scene are instances of the **same `Enemy.prefab`**. The only real difference is which asset is in the *Data* slot:

![Enemy prefab inspector](screenshots/03_enemy_prefab_inspector.jpg)

The Stalker is slow, but it spots you from across the hall and keeps searching for a long time. The Runner is half blind, but if it sees you, it is faster than you.

## S1 – An event with several listeners (2 pts)

`KeyPickup` has `public UnityEvent onPickedUp`. In the Inspector it has **three** listeners:

1. `Exit Door → SlidingDoor.Open()`: the locked exit slides up.
2. `Alarm Light → AlarmLight.TurnOn()`: the hall starts pulsing red.
3. `Enemy - Stalker → EnemyAI.HearAlarm()`: the Stalker heard it and comes to look. It switches to *Search* at your position.

The key doesn't know any of them exist. Adding a fourth reaction (a sound, say) is one more **+** in the Inspector, with no code change.

![UnityEvent listeners](screenshots/15_key_unityevent.jpg)

| Before | After the pickup: alarm, exit open |
|---|---|
| ![key room](screenshots/14_key_room.jpg) | ![event](screenshots/16_key_picked_alarm.jpg) |

![Console: key picked up, Stalker heard the alarm](screenshots/17_console_key_event.jpg)

> **Bug we hit.** The builder adds `KeyPickup` from code and then wires the listeners with `UnityEventTools.AddPersistentListener`. That crashed with a NullReferenceException, because the event field was still `null`.
> Unity only creates it when the component is added in the Inspector. Fix: `public UnityEvent onPickedUp = new UnityEvent();`
>
> **Another one.** While testing we switched the Stalker off, and picking up the key threw an error, because the event still called `HearAlarm()` on the inactive enemy. Fix: `if (!isActiveAndEnabled) return;` at the top of `HearAlarm()`.

## S2 – Checkpoints (2 pts)

`Checkpoint.cs` is a trigger. It calls `player.SetCheckpoint(transform.position)` and its lamp turns green. When an enemy catches you, `EnemyAI` calls `player.Respawn()`, which puts you back at the last checkpoint. The scene does not reload. The enemy is warped back to its start too, so you don't spawn into its arms.

```csharp
// PlayerController.Respawn() - the CharacterController must be OFF while we teleport
cc.enabled = false;
transform.position = checkpoint;
cc.enabled = true;
```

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
* **The flashlight** (spot light on the player) is the main light source. It drains over 90 s, and it flickers when it is low, so you *see* the battery running out. **Batteries** are the scarce resource.

> **Bug we hit.** The builder looked for "the sun" with `FindFirstObjectByType<Light>()`, but that sometimes returned the *flashlight*. It dimmed the flashlight and left the sun at full brightness, so the scene looked like daytime.
> Fix: look up the light whose `type == LightType.Directional`.

## B1 – Three AI states (2 pts)

`enum State { Patrol, Chase, Search }`. When the enemy loses sight of you, it goes to `lastSeen`, looks around for `data.searchTime` seconds, and only then returns to patrol.
Here the Stalker lost us behind the crate. Its eyes turn yellow and it walks to the spot where it last saw us. A moment later it found us again (red, the M2 screenshot above).

![Search, yellow eyes](screenshots/08_search_yellow_eyes.jpg)

## B2 – NavMesh area cost (1 pt)

*Window → AI → Navigation → Areas*: **User 3 = Mud, cost 5**. The brown patch in the middle of the hall has a **NavMesh Modifier** (Override Area → Mud).
The Stalker's patrol route goes from one side of the hall to the other, straight across the mud. It walks **around** the patch (along z ≈ 2.5) instead of through it. You can see it in the Scene view with the agent selected.

![Navigation areas](screenshots/04_navigation_areas_mud.jpg)

---

## Rebuilding from scratch

1. **GameJam3 → 1. Build Enemy Assets**: Enemy.controller, Stalker and Runner assets, Enemy.prefab.
2. **GameJam3 → 2. Build Level**: a fresh `Ward.unity`.
3. Select **Level (NavMesh Surface)** → **Bake**. The enemies print the "SetDestination can only be called on an active agent..." error until you do.

If the Bake button seems to do nothing, check the *NavMesh Data* field of the surface. If it is empty, click Bake again.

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
