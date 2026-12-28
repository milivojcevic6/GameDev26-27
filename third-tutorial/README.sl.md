# Vaje 3: Optimizacija

English version: [README.md](README.md)

**Najprej izmeri, nato popravi.** Danes se naučite ugotoviti, *zakaj* je igra počasna, in popraviti največje težave, s številkami pred in po popravku.

## Demo projekt

`OptimizationDemo/` je Unity projekt (**Unity 6000.3.25f1**, URP) z nivojem iz 36 sob, polnih zabojev, kipov, kamenčkov in luči. Deluje, vendar je namerno počasen: v njem je skritih več pogostih težav z zmogljivostjo.

1. V Unity Hubu: **Add → Add project from disk** in izberite mapo `OptimizationDemo`.
2. Ob prvem odprtju projekt **sam zgradi demo sceno** (vrstica napredka, traja kakšno minuto). Scena je `Assets/Scenes/OptimizationDemo.unity`. Če gre kaj narobe, uporabite **Tools → Optimization Demo → Rebuild Demo Scene**.
3. Pritisnite **Play**. Kamera sledi stalni poti skozi vse sobe, zato so številke pred in po popravku primerljive. S tipko **T** preklopite na prosto kamero (WASD, Q/E, desni gumb miške za obračanje, Shift za hitrost).

## Vaša naloga

Poiščite in popravite čim več težav. Za vsako zapišite, kaj ste izmerili **pred** in **po** popravku (ms na sličico ali FPS, Batches, SetPass calls, GC Alloc, pomnilnik).

Orodja:

* **Game view → Stats**: FPS, Batches, SetPass calls, trikotniki.
* **Window → Analysis → Profiler**: CPU Usage (razvrstite po Time ms in **GC Alloc**), Rendering, Memory.
* **Window → Analysis → Frame Debugger**: korak za korakom skozi vse draw calle.
* **Window → Rendering → Occlusion Culling** in **Window → Rendering → Lighting**.

Kje iskati (v vsakem od teh je skrita vsaj ena težava):

* skripte na zabojih in na objektu `Stats`
* URP asset v `Assets/Settings` (`PC_RPAsset`)
* stene, tla in rekviziti: kako so označeni v Inspectorju?
* kipi: koliko trikotnikov ima en kip in ali jih potrebuje tudi od daleč? (`Statue_LOD1` in `Statue_LOD2` čakata v `Generated/Meshes`)
* tekstura kamenčkov: njena velikost in nastavitve uvoza v primerjavi s tem, kako velik je kamenček na zaslonu
* luči in njihove sence

Na koncu svoje najboljše številke pred/po objavite v temi za Vaje 3 v [Discussions](https://github.com/milivojcevic6/GameDev26-27/discussions), nato isto naredite na svojem končnem projektu ali najboljši igri z jama.

Scena in vse v `Assets/OptimizationDemo/Generated` se ustvari na vašem računalniku in se ne shranjuje v repozitorij.

## Rešitev z razlago

Ko ste enkrat poskusili sami, vas [solution/walkthrough.sl.md](solution/walkthrough.sl.md) popelje skozi vseh osem težav: kaj je vsaka, kako jo najdete, kaj spremenite in kakšne so izmerjene številke pred popravkom in po njem. English version: [solution/walkthrough.md](solution/walkthrough.md).
