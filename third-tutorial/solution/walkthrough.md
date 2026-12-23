# Tutorial 3: Optimization, worked solution

Teacher's walkthrough of the `OptimizationDemo` project: every planted problem, how
it shows up in the Profiler, what to change, and the numbers before and after. The
student README on the `third-tutorial` branch deliberately does not contain these
answers.

**Measured on:** Unity 6000.3.25f1, URP, Windows 64-bit, Game view 1185x577, editor
Play mode, 23 December 2026.

> **How to read the numbers.** The camera tour passes through open halls and tight
> corners, so a single reading means nothing: over one pass the baseline swings
> between 26 and 63 FPS. Every figure below is therefore the **best and worst point
> of one full tour**, and "worst" is the number that matters, because that is the
> frame that drops below budget.
>
> These are **editor** numbers, which is what students will see in class. For real
> numbers, profile a Development Build with Autoconnect Profiler.

**The rule of the day: never optimize without measuring first.** Frame budget is
16.7 ms for 60 FPS and 33.3 ms for 30 FPS.

---

## The result, before anything else

| Over one camera tour | Before | After | |
|---|---|---|---|
| Worst frame | **37.9 ms** (26.4 FPS) | **12.7 ms** (78.5 FPS) | 3.0x faster |
| Best frame | 15.9 ms (62.7 FPS) | 9.9 ms (101.5 FPS) | |
| Batches, worst | 7854 | 686 | 11x fewer |
| SetPass calls, worst | 1874 | 526 | |
| Triangles, worst | 48.6M | 233k | 208x fewer |
| Shadow casters, worst | 5547 | 325 | |
| Saved by batching | 0, always | 22 to 136 | |
| GC alloc per frame | 240.3 KB | 0.9 KB | 99.6% gone |
| Pebble texture | 48.0 MB | 42.7 KB | |

---

## Baseline

![Baseline Game view and Stats](01-baseline-game-stats.jpg)

Game view Stats over one tour:

| | best point | worst point |
|---|---|---|
| FPS | 62.7 (15.9 ms) | 26.4 (37.9 ms) |
| Batches | 223 | 7854 |
| SetPass calls | 80 | 1874 |
| Tris | 1.2M | 48.6M |
| Shadow casters | 146 | 5547 |

**Saved by batching: 0 at every single sample.** That one line is the whole of fix 3.

Profiler, Inverted Hierarchy, representative frame (CPU 19.04 ms):

![Baseline Profiler](02-baseline-profiler.jpg)

| | Time ms | GC Alloc | Calls |
|---|---|---|---|
| PlayerLoop | 14.52 | **240.3 KB** | |
| `Spinner.Update()` | 6.33 | 206.7 KB | 1440 |
| `StatsHud.Update()` | 1.13 | 24.2 KB | 1 |
| `StatsHud.OnGUI()` | 0.40 | 9.0 KB | 2 |
| GC.Alloc | 0.32 | 240.3 KB | 4348 |

Worth pausing on in class: **240 KB of the 240.3 KB** of per-frame garbage comes
from those two scripts. The entire GC problem is two files.

---

## Fix 1: the Spinner script on every crate

**Where:** `Assets/OptimizationDemo/Scripts/Spinner.cs`, on all 1440 crates.

**How you find it:** Profiler, CPU Usage, Hierarchy, sort by *Time ms*.
`Spinner.Update` is at the top. Sort by *GC Alloc* and it is at the top again.

**What is wrong,** three problems in six lines:

1. `GetComponent<Renderer>()` runs every frame on every crate. It is a lookup, not
   a free field access, and it happens 1440 times per frame.
2. `rend.material.color` is the expensive one. Reading `.material` rather than
   `.sharedMaterial` **instantiates a private copy of the material** the first time
   it is touched. 1440 crates become 1440 unique materials, so nothing batches
   together any more and memory grows.
3. `debugLabel = "Crate " + name + ...` builds a new string every frame on every
   crate, and `name` on a GameObject allocates a string of its own. That is the GC
   spike, and nothing ever reads the field.

**The fix:** cache the Renderer in `Awake`, drive the colour through a
`MaterialPropertyBlock` so the SRP Batcher can still batch, delete the debug
string. Fixed file: [`Spinner.cs`](Spinner.cs).

---

## Fix 2: the StatsHud script

**Where:** `Assets/OptimizationDemo/Scripts/StatsHud.cs`, on the `Stats` object.

**How you find it:** same view, sorted by *GC Alloc*. One object allocating this
much per frame stands out next to the 1440 crates.

**What is wrong:**

1. `FindObjectsByType<Spinner>` walks the whole scene **every frame** and returns a
   fresh array.
2. `.Where(...).ToList()` allocates a LINQ iterator and a new `List` every frame.
3. `c.GetComponent<Renderer>()` inside that query, once per crate per frame.
4. The text is rebuilt every frame, though nobody can read 60 updates a second.

**The fix:** collect the crates and their Renderers once in `Start`, replace the
LINQ with a plain loop, refresh the text four times a second. Fixed file:
[`StatsHud.cs`](StatsHud.cs).

### Fixes 1 and 2 measured, with nothing else changed yet

![Profiler after the script fixes](03-after-script-fixes-profiler.jpg)

| | before | after |
|---|---|---|
| PlayerLoop | 14.52 ms, 240.3 KB | **12.66 ms, 0.9 KB** |
| `Spinner.Update()` | 6.33 ms, 206.7 KB | **2.63 ms, 0 B** |
| `StatsHud.Update()` | 1.13 ms, 24.2 KB | 0.00 ms, 0 B |
| `StatsHud.OnGUI()` | 0.40 ms, 9.0 KB | 0.15 ms, 0.5 KB |

Two files, and per-frame garbage goes from 240.3 KB to 0.9 KB. `GC.Alloc` drops out
of the hot list entirely.

---

## Fix 3: SRP Batcher and shadow distance in the URP asset

**Where:** `Assets/Settings/PC_RPAsset.asset`.

**How you find it:** Game view Stats shows "Saved by batching: 0" and a Batches
number far higher than it should be. The Frame Debugger shows every object as its
own draw call, with the reason next to it.

**What is wrong:** two settings.

* **SRP Batcher is off** (`m_UseSRPBatcher: 0`). The single biggest rendering win
  in the project, and it is one checkbox.
* **Shadow Distance is 300** (`m_ShadowDistance: 300`). The tour never sees
  anything like that far, so the renderer draws shadow casters for most of the
  level, every frame, for nothing.

**The fix:** tick **SRP Batcher**, set **Shadow Distance** to about 40.

**Measured,** fixes 1+2+3 together, worst point of the tour: **24.5 ms (40.8 FPS)**,
down from 37.9 ms. Batches 3772, down from 7854. Triangles 21.4M, down from 48.6M.

> **Order matters for teaching.** Do fix 1 first. With `rend.material` still in
> Spinner, every crate has its own material instance and turning on the SRP Batcher
> helps far less than it should. Showing that is a good moment in class.

---

## Fix 4: nothing in the level is marked Static

**Where:** `Level/Floors`, `Level/Walls`, `Props/Statues`.

**How you find it:** select any wall, look at the **Static** checkbox at the top
right of the Inspector. Off everywhere.

**What is wrong:** static geometry that never moves is treated as if it might.
That blocks static batching, lightmapping and occlusion culling at once, which is
why this has to come before fixes 6 and 8.

**The fix:** select `Floors`, `Walls` and `Statues`, tick **Static**, accept when
Unity asks about the children. Leave the crates alone, they rotate. Here: **327
objects** marked.

On its own this barely moves the Stats numbers. It is the enabler, and it pays off
in fix 6.

---

## Fix 5: LOD groups for the statues

**Where:** `Props/Statues`, 144 objects, about 65,000 triangles each.

**How you find it:** Game view Stats, the Tris count. The statues are most of it,
and they use the same dense mesh whether they fill the screen or sit 20 m away.

**What is wrong:** no LOD. The builder already generated the cheaper meshes,
`Statue_LOD1` and `Statue_LOD2` in `Generated/Meshes`, and nothing uses them.

**The fix:** a **LOD Group** per statue: LOD0 the original (180 segments), LOD1 at
50% screen height (48 segments), LOD2 at 15% (12 segments), culled below 3%.

**Measured,** same camera position in edit mode, immediately before and after:
triangles **17.7M to 1.5M**.

---

## Fix 6: occlusion culling

**Where:** `Window > Rendering > Occlusion Culling`.

**How you find it:** a level of closed rooms where the triangle count barely
changes as the camera moves between rooms. The renderer does not know the walls
block the view.

**What is wrong:** nothing is marked occluder or occludee, nothing is baked. Fix 4
sets the flags; this bakes them.

**The fix:** bake, then use the **Visualization** tab with the camera selected and
play the tour: objects behind walls disappear. This one demos well.

**Measured,** same camera position in edit mode, immediately before and after:
batches **3482 to 691**, triangles **1.5M to 586k**, SetPass calls **58 to 13**.

---

## Fix 7: the pebble texture

**Where:** `Generated/Textures/PebbleNoise_4096`.

**How you find it:** Profiler, **Memory** module, Textures. One texture dominates
the list. The Inspector footer shows it too.

**What is wrong:** 4096x4096, uncompressed, mipmaps off, Read/Write on, on pebbles
a few pixels across on screen. Read/Write on keeps a second copy in CPU memory for
no reason.

| before | after |
|---|---|
| ![Texture before](04-texture-before.jpg) | ![Texture after](05-texture-after.jpg) |
| 4096x4096 RGB8, Compression None | 256x256 DXT1/BC1, Normal Quality, mipmaps on |
| **48.0 MB** | **42.7 KB** |

**The fix:** Max Size **256**, Compression **Normal Quality**, **Generate Mipmaps**
on, **Read/Write** off, Apply. That is a factor of about 1150.

---

## Fix 8: 36 realtime point lights with soft shadows

**Where:** `Lights/RoomLight_*`, one per room, plus the directional light.

**How you find it:** the Console fills with *"Reduced additional punctual light
shadows resolution ... to make N shadow maps fit in the 2048x2048 shadow atlas"*
during the whole tour. That message is the engine telling you it cannot keep up.
The Frame Debugger shows a shadow pass per light.

**What is wrong:** every room light is realtime with soft shadows, in a level where
neither the lights nor the walls ever move.

**Two fixes, worth showing both:**

* **Quick:** turn shadows **off** on most of the room lights. This is what the
  numbers in this document use: 36 point lights, shadows off.
* **Proper:** set their Mode to **Baked**, then **Window > Rendering > Lighting >
  Generate Lighting**. Lower *Lightmap Resolution* to about 10 first or the bake
  takes a long time.

> The full lightmap bake was **not** run for these measurements, because it takes
> far longer than a class slot allows. `Fix 8b` in the helper script sets the lights
> to Baked and the resolution to 10 so you can start the bake yourself.

> On Linux the GPU lightmapper needs OpenCL and often fails. Set **Lightmapper** to
> **Progressive CPU** there.

---

## All fixes together

![Final Game view and Stats](06-final-game-stats.jpg)

| | best point | worst point |
|---|---|---|
| FPS | 101.5 (9.9 ms) | 78.5 (12.7 ms) |
| Batches | 107 | 686 |
| SetPass calls | 87 | 526 |
| Tris | 40.1k | 233.0k |
| Shadow casters | 62 | 325 |
| Saved by batching | 22 to 136 | |

The worst frame of the tour went from 37.9 ms to 12.7 ms. The level now stays
inside the 16.7 ms budget for 60 FPS everywhere, where before it was over 33 ms,
below even the 30 FPS budget, in every open room.

---

## The order to teach it in

1. Measure first and write the numbers down.
2. Cache references, no allocations in `Update` (fixes 1 and 2).
3. Static, instanced and SRP-batched where it applies, checked in the Frame
   Debugger (fixes 3 and 4).
4. LODs for heavy meshes, occlusion culling for indoor levels (fixes 5 and 6).
5. Texture sizes and compression that fit the object's size on screen (fix 7).
6. Baked lighting where possible, short shadow distance (fix 8).

---

## Reproducing this

`ApplyFixes.cs` goes in `Assets/OptimizationDemo/Editor/`. It adds
**Tools > Optimization Demo > Solution** with one menu item per fix, so you can
apply them one at a time and measure in between, exactly as this document does.
Fixes 1 and 2 are file changes: copy `Spinner.cs` and
`StatsHud.cs` over the originals in `Assets/OptimizationDemo/Scripts/`.

To get back to the broken version, check out the `third-tutorial` branch, or run
**Tools > Optimization Demo > Rebuild Demo Scene** (which regenerates the scene but
does not revert the two scripts or the URP asset).
