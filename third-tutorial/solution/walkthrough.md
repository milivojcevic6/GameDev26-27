# Tutorial 3: finding and fixing performance problems

Slovenska različica: [walkthrough.sl.md](walkthrough.sl.md)

This is a walk through the `OptimizationDemo` project. It runs, but it is slow on
purpose: eight common performance problems are hidden in it. For each one you will
see **what the problem is, how to find it yourself, what to change, and how much it
actually gained**, with real numbers.

The point is not to memorise these eight fixes. It is to learn the loop:

> **Measure. Find the biggest cost. Fix that one thing. Measure again.**

Never optimize without measuring first. You will guess wrong, and you will spend an
hour making something faster that was never the problem.

**Your frame budget** is 16.7 ms per frame for 60 FPS, or 33.3 ms for 30 FPS. That
is the whole budget: gameplay, physics, rendering, everything.

**Measured on:** Unity 6000.3.25f1, URP, Windows, Game view 1185x577, editor Play
mode. Your numbers will differ. The *shape* of the improvement is what matters.

---

## Where all the tools are

You will need these. Find them once now, so you are not hunting for them later.

| Tool | Where | What it tells you |
|---|---|---|
| **Stats** | Game view toolbar, **Stats** button (top right of the Game view) | FPS, Batches, SetPass calls, Tris, Shadow casters. Your quick scoreboard. |
| **Profiler** | **Window → Analysis → Profiler** (`Ctrl+7`) | Where the milliseconds and the memory allocations actually go. |
| **Frame Debugger** | **Window → Analysis → Frame Debugger** | Steps through every single draw call and says *why* each one could not be batched. |
| **Occlusion Culling** | **Window → Rendering → Occlusion Culling** | Bake and visualise what the camera can and cannot see. |
| **Lighting** | **Window → Rendering → Lighting** | Lightmap baking settings. |
| **Static flags** | Inspector, checkbox at the **top right**, next to the object name | Whether Unity may treat an object as never moving. |
| **URP asset** | `Assets/Settings/PC_RPAsset`, or **Edit → Project Settings → Graphics** | Project-wide rendering settings. |
| **Texture settings** | Click the texture in the Project window, then look at the Inspector | Size, compression, mipmaps. The footer shows the memory it costs. |

### Using the Profiler without getting lost

The Profiler is the tool students usually bounce off, so here is the short version.

1. Press **Play**, then open the Profiler. It records automatically.
2. **Pause the recording** (the red record button, top left of the Profiler). You
   cannot inspect a frame while it is still recording.
3. Click anywhere on the graph to select one frame.
4. Below the graph, change the dropdown on the left from **Timeline** to
   **Hierarchy**. Timeline is pretty; Hierarchy is the one with numbers you can sort.
5. Click the **Time ms** column header to sort by cost. Then click **GC Alloc** and
   sort by that instead. These two sorts find most problems in most projects.
6. There is a **search box** on that same row. Type a script name to see just that
   script.

**Two columns matter most.** *Time ms* is how long something took. *GC Alloc* is how
much memory it allocated **that frame**. Allocating every frame is bad even when it
looks cheap, because the garbage collector eventually has to clean it up, and that
shows as a sudden stutter.

### Is it the CPU or the GPU?

Look at Stats: `CPU: main 38.0ms render thread 31.7ms`. If the main thread number is
the big one, your scripts or your draw call setup are the problem. If the render
thread or GPU is the big one, you are drawing too much. In this project, at the
start, both are bad.

> **One warning.** These are **editor** numbers, and the editor is slower than a real
> build. For numbers you can trust, make a **Development Build** with *Autoconnect
> Profiler* ticked and profile that. The editor is fine for comparing before and
> after, which is what we are doing here.

---

## How to read the numbers in this document

The camera tour passes through wide-open halls and tight corners, so a single reading
means nothing. In the baseline the frame time swings between 15.9 ms and 37.9 ms
depending on where the camera is.

So every measurement below is the **best and the worst point of one full tour**. The
**worst** number is the one that matters: that is the frame that misses the budget
and that the player feels as a stutter.

---

## Where we start, and where we end up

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

## Baseline: measure before you touch anything

![Baseline Game view and Stats](01-baseline-game-stats.jpg)

| | best point | worst point |
|---|---|---|
| FPS | 62.7 (15.9 ms) | 26.4 (37.9 ms) |
| Batches | 223 | 7854 |
| SetPass calls | 80 | 1874 |
| Tris | 1.2M | 48.6M |
| Shadow casters | 146 | 5547 |

One line in Stats gives away the first problem before you open anything else:
**Saved by batching: 0**, at every single sample. Unity is not combining anything.

Now the Profiler, in Hierarchy view, on one representative frame (CPU 19.04 ms):

![Baseline Profiler](02-baseline-profiler.jpg)

| | Time ms | GC Alloc | Calls |
|---|---|---|---|
| PlayerLoop | 14.52 | **240.3 KB** | |
| `Spinner.Update()` | 6.33 | 206.7 KB | 1440 |
| `StatsHud.Update()` | 1.13 | 24.2 KB | 1 |
| `StatsHud.OnGUI()` | 0.40 | 9.0 KB | 2 |
| GC.Alloc | 0.32 | 240.3 KB | 4348 |

Read that last column. **240 KB of the 240.3 KB** of garbage produced every frame
comes from two scripts. Not from the 1440 objects, not from the rendering: from two
files. That is extremely common in real projects, and it is why you measure first.

---

## Fix 1: a script doing expensive work every frame

> **The problem.** `Spinner.cs` runs on all 1440 crates and does three expensive
> things in `Update`, 1440 times per frame.
> **The fix.** Cache the component lookup, stop creating a material per crate, and
> delete a string nobody reads.
> **The gain.** 6.33 ms → **2.63 ms**, and 206.7 KB → **0 B** of garbage per frame.

**Where:** `Assets/OptimizationDemo/Scripts/Spinner.cs`

**How you find it:** Profiler → Hierarchy → sort by **Time ms**. `Spinner.Update` is
at the top. Sort by **GC Alloc** instead, and it is at the top again. When one thing
wins both sorts, start there.

**Why it is slow,** line by line:

1. `GetComponent<Renderer>()` is called every frame. `GetComponent` is a *search*
   through the object's components, not a free field access. Here it happens 1440
   times per frame for no reason, because the answer never changes.
2. `rend.material.color` is the expensive one, and the reason is not obvious.
   Reading `.material` (instead of `.sharedMaterial`) makes Unity **create a private
   copy of the material** for that object. 1440 crates end up with 1440 different
   materials, so Unity can no longer treat them as the same thing and batch them
   together. One innocent-looking property quietly destroys batching for the whole
   scene.
3. `debugLabel = "Crate " + name + ...` builds a brand new string every frame on
   every crate. String concatenation allocates, and `name` on a GameObject allocates
   another string on top. That is where the 206.7 KB comes from, and nothing in the
   project ever reads the field.

**What to change:**

* Look the Renderer up **once** in `Awake` and store it in a field.
* Use a **`MaterialPropertyBlock`** to change the colour. It changes how an object
  is drawn without giving it its own material, so batching still works.
* Delete the debug string.

The fixed file is [`Spinner.cs`](Spinner.cs).

**The lesson:** anything in `Update` happens 60+ times a second. Multiply it by your
object count before you write it. `GetComponent`, `Find`, `Camera.main`, string
building and LINQ all belong in `Awake` or `Start`, not `Update`.

---

## Fix 2: a script searching the whole scene every frame

> **The problem.** `StatsHud.cs` rebuilds its display from scratch every frame,
> including a full scene search and a LINQ query.
> **The fix.** Collect what it needs once, and update the text 4 times a second
> instead of 60.
> **The gain.** 1.13 ms → **0.00 ms** and 24.2 KB → **0 B** on `Update`; `OnGUI`
> 0.40 ms → 0.15 ms.

**Where:** `Assets/OptimizationDemo/Scripts/StatsHud.cs`, on the `Stats` object.

**How you find it:** same Profiler view sorted by **GC Alloc**. A single object
allocating this much per frame stands out next to 1440 crates.

**Why it is slow:**

1. `FindObjectsByType<Spinner>` walks **every object in the scene** and builds a new
   array, every frame. Scene searches are for startup, not for `Update`.
2. `.Where(...).ToList()` allocates a LINQ iterator and then a whole new `List`,
   every frame.
3. `GetComponent<Renderer>()` again, inside that query, once per crate per frame.
4. The text string is rebuilt every frame, even though a human cannot read 60
   updates per second.

**What to change:**

* In `Start`, find the crates once and store their `Renderer`s in an array.
* Replace the LINQ with a plain `for` loop.
* Only rebuild the text about 4 times a second, with a simple timer.

The fixed file is [`StatsHud.cs`](StatsHud.cs).

### What those two files were costing

![Profiler after the script fixes](03-after-script-fixes-profiler.jpg)

| | before | after |
|---|---|---|
| PlayerLoop | 14.52 ms, 240.3 KB | **12.66 ms, 0.9 KB** |
| `Spinner.Update()` | 6.33 ms, 206.7 KB | **2.63 ms, 0 B** |
| `StatsHud.Update()` | 1.13 ms, 24.2 KB | 0.00 ms, 0 B |
| `StatsHud.OnGUI()` | 0.40 ms, 9.0 KB | 0.15 ms, 0.5 KB |

Two files edited, and per-frame garbage drops from **240.3 KB to 0.9 KB**. `GC.Alloc`
disappears from the hot list completely. No art was changed, no object was deleted.

---

## Fix 3: the renderer is not allowed to batch, and shadows reach too far

> **The problem.** In the URP asset the **SRP Batcher is switched off**, and
> **Shadow Distance is 300 m** in a level where you can never see that far.
> **The fix.** Tick one checkbox, change one number to 40.
> **The gain.** Worst frame 37.9 ms → **24.5 ms**. Batches 7854 → 3772.
> Triangles 48.6M → 21.4M.

**Where:** `Assets/Settings/PC_RPAsset` (click it, read the Inspector).

**How you find it:**

* Stats says **Saved by batching: 0** while Batches sits in the thousands. If Unity
  were batching at all, that number would not be zero.
* **Window → Analysis → Frame Debugger** is the real proof: enable it, and step
  through the draw calls. For each one it prints the reason it could not be merged
  with the previous one.

**Why it is slow:**

* **SRP Batcher off.** The SRP Batcher is the thing that makes URP fast. With it off,
  every object sets up its shader state from scratch. This is the single biggest
  rendering win in the project and it is one checkbox.
* **Shadow Distance 300.** Every object within 300 m of the camera has to be drawn
  *again* into the shadow map, every frame. The rooms are small and walled; nothing
  30 m away contributes a visible shadow. You were paying for 5547 shadow casters to
  see maybe a few hundred.

**What to change:** tick **SRP Batcher**. Set **Shadow Distance** to about **40**.

> **Do fix 1 before this one, and you will see why.** While `Spinner` still calls
> `rend.material`, every crate owns a unique material, and the SRP Batcher cannot
> help them. Turning the batcher on first gives a disappointing result and teaches
> the wrong lesson. Fixes interact: a renderer setting cannot rescue you from a bad
> script.

---

## Fix 4: Unity does not know what is allowed to move

> **The problem.** Nothing in the level is marked **Static**, so Unity must assume
> the walls might walk away.
> **The fix.** Tick **Static** on the floors, walls and statues. 327 objects.
> **The gain.** Almost nothing on its own. It is what makes fixes 6 and 8 possible.

**Where:** `Level/Floors`, `Level/Walls`, `Props/Statues` in the Hierarchy.

**How you find it:** click any wall and look at the **top right of the Inspector**,
next to the object's name. The **Static** checkbox is unticked.

**Why it matters:** three major optimizations are only available for objects Unity
knows will never move:

* **static batching** (combining meshes ahead of time)
* **lightmapping** (baking light into textures instead of computing it live)
* **occlusion culling** (precomputing what is hidden behind what)

All three are off the table while that checkbox is clear.

**What to change:** select `Floors`, `Walls` and `Statues`, tick **Static**, and
accept when Unity offers to apply it to the children. **Leave the crates alone**:
they rotate, and marking a moving object Static causes visual bugs.

**The lesson:** this is the fix that does nothing by itself and unlocks everything
else. Expect a few of those. Measuring after each change is how you tell the
difference between "useless" and "not useful yet".

---

## Fix 5: the same heavy mesh at every distance

> **The problem.** 144 statues, about 65,000 triangles each, drawn at full detail
> whether they fill the screen or are a speck in the distance.
> **The fix.** Give each one a **LOD Group** with the cheaper meshes that already
> exist in the project.
> **The gain.** Triangles **17.7M → 1.5M**, measured from the same camera position.

**Where:** `Props/Statues`. The cheaper meshes are already sitting in
`Assets/OptimizationDemo/Generated/Meshes`: `Statue_LOD1` and `Statue_LOD2`.

**How you find it:** watch the **Tris** counter in Stats as the camera moves. It
stays enormous even when the statues are tiny on screen. A quick sanity check: 144
statues at 65k triangles is 9.4M triangles for scenery nobody is looking at closely.

**Why it is slow:** triangles the player cannot distinguish still cost the GPU the
same to transform. A statue 30 m away covering 20 pixels does not need 65,000
triangles; 12 segments look identical at that size.

**What to change:** add a **LOD Group** component. Set LOD0 to the original mesh,
LOD1 to `Statue_LOD1`, LOD2 to `Statue_LOD2`, and let it **cull** below about 3% of
screen height. Unity then swaps them automatically based on how big the object is on
screen.

**The lesson:** LODs are not about the model being too detailed. They are about it
being too detailed *for the number of pixels it occupies right now*.

---

## Fix 6: drawing rooms that walls are hiding

> **The problem.** A building of closed rooms, and the renderer still processes
> everything, because nothing told it the walls block the view.
> **The fix.** Bake occlusion culling.
> **The gain.** Batches **3482 → 691**, triangles **1.5M → 586k**, SetPass calls
> **58 → 13**, from the same camera position.

**Where:** **Window → Rendering → Occlusion Culling**.

**How you find it:** walk the camera from one room to the next and watch **Tris** and
**Batches** in Stats. If they barely change when your entire view changes, nothing is
being culled by the geometry.

**Why it is slow:** frustum culling (which is automatic) only removes what is behind
you or off to the side. It has no idea that a solid wall is between the camera and
the next 20 rooms. Those rooms get submitted for drawing and then thrown away by the
depth test, after you have paid for them.

**What to change:** with the Static flags from fix 4 already set, open the window and
press **Bake**. This needs fix 4 first: occlusion culling only considers objects
flagged as Occluder/Occludee Static.

**Then look at it.** Open the **Visualization** tab, select the Main Camera, and play
the tour. You can watch whole rooms vanish from the Scene view the moment a wall
comes between them and the camera. This is the single most convincing demo of the
whole tutorial, and it takes ten seconds.

---

## Fix 7: a huge texture on a tiny object

> **The problem.** A 4096x4096 uncompressed texture, with Read/Write enabled, on
> pebbles that are a few pixels across.
> **The fix.** Four settings in the Inspector.
> **The gain.** **48.0 MB → 42.7 KB**. About 1150 times smaller.

**Where:** `Assets/OptimizationDemo/Generated/Textures/PebbleNoise_4096`. Click it
and read the Inspector; the footer under the preview shows the memory cost.

**How you find it:** **Window → Analysis → Profiler**, then the **Memory** module,
and look at Textures. One entry dominates the whole list. You can also just click
through your textures and read that footer line.

| before | after |
|---|---|
| ![Texture before](04-texture-before.jpg) | ![Texture after](05-texture-after.jpg) |
| 4096x4096 RGB8, Compression None | 256x256 DXT1/BC1, Normal Quality, mipmaps on |
| **48.0 MB** | **42.7 KB** |

**Why each setting matters:**

* **Max Size 4096.** A texture only needs enough pixels for the size it appears on
  screen. These pebbles are tiny. 256 is generous.
* **Compression: None.** Uncompressed textures take roughly 4 to 8 times the memory
  of compressed ones, for a difference nobody will see on a pebble.
* **Generate Mipmaps off.** Mipmaps are smaller pre-made copies used when an object
  is far away. Without them the GPU reads the full 4096 texture for a 3-pixel pebble,
  which is both slow and visibly noisy.
* **Read/Write enabled.** This keeps a **second full copy in CPU memory** so scripts
  can read the pixels. Almost nothing needs it. It silently doubles the cost.

**What to change:** Max Size **256**, Compression **Normal Quality**, **Generate
Mipmaps** on, **Read/Write** off, then **Apply**.

**The lesson:** texture memory is usually the largest single thing in a game, and it
is also the easiest to fix. Go through your project's textures once and you will
probably find several of these.

---

## Fix 8: 36 realtime shadow-casting lights in a level that never changes

> **The problem.** Every room has a realtime point light with soft shadows, in a
> building where neither the lights nor the walls ever move.
> **The fix.** Turn the shadows off, or better, bake the lighting.
> **The gain.** Part of the final result below. The Console warnings stop.

**Where:** `Lights/RoomLight_*` in the Hierarchy, plus the Directional Light.

**How you find it:** **the Console is already telling you.** While the tour runs it
fills with:

> *Reduced additional punctual light shadows resolution by 8 to make 156 shadow maps
> fit in the 2048x2048 shadow atlas*

That is Unity saying it cannot fit the shadow maps you asked for and is degrading
them. Warnings during play are not noise; read them. The **Frame Debugger** shows the
same thing as a separate shadow pass per light.

**Why it is slow:** a realtime shadow-casting light means rendering the scene again
from that light's point of view, every frame, to build its shadow map. 36 of them is
36 extra render passes for lighting that is identical in every frame of the game.

**What to change, two options:**

* **The quick one:** set **Shadows: No Shadows** on most of the room lights. The
  rooms still look lit, and you stop paying for 36 shadow passes. This is what the
  numbers in this document use.
* **The proper one:** set the lights' **Mode** to **Baked**, then
  **Window → Rendering → Lighting → Generate Lighting**. Unity computes the lighting
  once and stores it in textures, so it costs nothing at runtime. Lower *Lightmap
  Resolution* to about 10 first, or the bake will take a very long time.

> The full bake was not run for these measurements, because it takes much longer than
> a class slot. Run it yourself to see the difference it makes.

> **On Linux:** the GPU lightmapper needs OpenCL and often fails. Set **Lightmapper**
> to **Progressive CPU** in the Lighting window.

**The lesson:** ask of any realtime effect, "does this actually change while the game
is running?" If the answer is no, it can usually be precomputed.

---

## The result

![Final Game view and Stats](06-final-game-stats.jpg)

| | best point | worst point |
|---|---|---|
| FPS | 101.5 (9.9 ms) | 78.5 (12.7 ms) |
| Batches | 107 | 686 |
| SetPass calls | 87 | 526 |
| Tris | 40.1k | 233.0k |
| Shadow casters | 62 | 325 |
| Saved by batching | 22 to 136 | |

The worst frame went from **37.9 ms to 12.7 ms**. Before, the level was over 33 ms in
every open room, missing even the 30 FPS budget. Now it stays inside the 16.7 ms
budget for 60 FPS everywhere, with room to spare.

Nothing was removed from the scene. Same 1440 crates, same 144 statues, same 36
rooms, same lights. It just stopped doing unnecessary work.

---

## The checklist to take to your own project

In this order, because each step makes the next one meaningful:

1. **Measure first**, and write the numbers down. Stats for the overview, Profiler
   for the detail. Know whether you are CPU-bound or GPU-bound before you start.
2. **Scripts:** nothing in `Update` that could be done in `Start`. No `GetComponent`,
   no `Find`, no LINQ, no string building per frame. Sort the Profiler by **GC
   Alloc** and fix whatever is at the top.
3. **Materials:** use `sharedMaterial` or a `MaterialPropertyBlock`, never
   `.material`, unless you genuinely want a unique copy.
4. **Mark everything Static** that never moves, then confirm with the Frame Debugger
   that batching is happening.
5. **LODs** for heavy meshes, **occlusion culling** for indoor levels.
6. **Texture sizes and compression** that match how big the object actually appears
   on screen. Check the Memory profiler.
7. **Bake lighting** wherever the lights and geometry do not move. Keep shadow
   distance short.
8. **Measure again** after each change, and keep the number. If a change did not
   help, undo it; you now know something about your project that you did not know
   before.

---

## Files here

* [`Spinner.cs`](Spinner.cs) and [`StatsHud.cs`](StatsHud.cs), the fixed versions of
  the two scripts, with comments explaining each change.
* [`ApplyFixes.cs`](ApplyFixes.cs), an editor script. Put it in
  `Assets/OptimizationDemo/Editor/` and it adds a
  **Tools → Optimization Demo → Solution** menu with one item per fix, so you can
  apply them one at a time and measure in between.

To get back to the broken version, check out the `third-tutorial` branch.
