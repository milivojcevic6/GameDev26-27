# Tutorial 3: Optimization

Slovenska različica: [README.sl.md](README.sl.md)

**Measure first, then fix.** Today you learn how to find out *why* a game is slow and how to fix the biggest problems, with numbers before and after.

## The demo project

`OptimizationDemo/` is a Unity project (**Unity 6000.3.25f1**, URP) with a level of 36 rooms full of crates, statues, pebbles and lights. It runs, but it is slow on purpose: several common performance problems are hidden in it.

1. In Unity Hub: **Add → Add project from disk** and pick the `OptimizationDemo` folder.
2. On the first open the project **builds its demo scene by itself** (progress bar, takes a minute). The scene is `Assets/Scenes/OptimizationDemo.unity`. If something goes wrong, use **Tools → Optimization Demo → Rebuild Demo Scene**.
3. Press **Play**. The camera follows a fixed tour through all rooms, so your numbers are comparable before and after a fix. Press **T** for a free camera (WASD, Q/E, hold right mouse to look, Shift for speed).

## Your task

Find and fix as many problems as you can. For each one, write down what you measured **before** and **after** (ms per frame or FPS, Batches, SetPass calls, GC Alloc, memory).

Tools to use:

* **Game view → Stats**: FPS, Batches, SetPass calls, triangles.
* **Window → Analysis → Profiler**: CPU Usage (sort by Time ms and **GC Alloc**), Rendering, Memory.
* **Window → Analysis → Frame Debugger**: step through every draw call.
* **Window → Rendering → Occlusion Culling** and **Window → Rendering → Lighting**.

Where to look (each of these hides at least one problem):

* the scripts on the crates and on the `Stats` object
* the URP asset in `Assets/Settings` (`PC_RPAsset`)
* the walls, floors and props: how are they marked in the Inspector?
* the statues: how many triangles does one have, and does it need them from far away? (`Statue_LOD1` and `Statue_LOD2` are waiting in `Generated/Meshes`)
* the pebble texture: its size and import settings compared to how big a pebble is on screen
* the lights and their shadows

At the end, post your best before/after numbers in the Tutorial 3 thread in [Discussions](https://github.com/milivojcevic6/GameDev26-27/discussions), then do the same on your own final project or best jam game.

The scene and everything in `Assets/OptimizationDemo/Generated` are created on your computer and are not committed to the repo.

## Worked solution

Once you have had a go yourself, [solution/walkthrough.md](solution/walkthrough.md) goes through all eight problems: what each one is, how to find it, what to change, and the measured numbers before and after. Slovenska različica: [solution/walkthrough.sl.md](solution/walkthrough.sl.md).
