# Vaje 3: kako najti in odpraviti težave z zmogljivostjo

English version: [walkthrough.md](walkthrough.md)

To je vodič skozi projekt `OptimizationDemo`. Projekt deluje, a je namerno počasen:
v njem je skritih osem pogostih težav z zmogljivostjo. Za vsako boste videli **kaj je
težava, kako jo najdete sami, kaj spremenite in koliko je sprememba dejansko
prinesla**, s pravimi številkami.

Bistvo ni, da si zapomnite teh osem popravkov. Bistvo je, da se naučite zanke:

> **Izmeri. Poišči največji strošek. Popravi to eno stvar. Izmeri znova.**

Nikoli ne optimizirajte brez predhodne meritve. Ugibali boste narobe in porabili uro
za pohitritev nečesa, kar sploh ni bilo težava.

**Vaš proračun za sličico** je 16,7 ms za 60 FPS oziroma 33,3 ms za 30 FPS. To je ves
proračun: igranje, fizika, izris, vse skupaj.

**Merjeno na:** Unity 6000.3.25f1, URP, Windows, Game view 1185x577, Play mode v
urejevalniku. Vaše številke bodo drugačne. Pomembna je *oblika* izboljšave, ne
natančna vrednost.

---

## Kje so vsa orodja

Ta orodja boste potrebovali. Poiščite jih zdaj, da jih pozneje ne boste iskali sredi
dela.

| Orodje | Kje | Kaj pove |
|---|---|---|
| **Stats** | Orodna vrstica Game view, gumb **Stats** (zgoraj desno v Game view) | FPS, Batches, SetPass calls, Tris, Shadow casters. Vaš hitri semafor. |
| **Profiler** | **Window → Analysis → Profiler** (`Ctrl+7`) | Kam dejansko gredo milisekunde in alokacije pomnilnika. |
| **Frame Debugger** | **Window → Analysis → Frame Debugger** | Koraka skozi vsak posamezen draw call in pove, *zakaj* ga ni bilo mogoče združiti. |
| **Occlusion Culling** | **Window → Rendering → Occlusion Culling** | Izračun in prikaz tega, kaj kamera vidi in česa ne. |
| **Lighting** | **Window → Rendering → Lighting** | Nastavitve za peko (bake) osvetlitve. |
| **Static** | Inspector, potrditveno polje **zgoraj desno**, ob imenu objekta | Ali sme Unity objekt obravnavati kot nepremičen. |
| **URP asset** | `Assets/Settings/PC_RPAsset` ali **Edit → Project Settings → Graphics** | Nastavitve izrisa za cel projekt. |
| **Nastavitve teksture** | Kliknite teksturo v oknu Project, nato poglejte Inspector | Velikost, kompresija, mipmape. V nogi piše, koliko pomnilnika porabi. |

### Kako uporabljati Profiler, ne da bi se izgubili

Profiler je orodje, ki ga študenti najpogosteje opustijo, zato na kratko.

1. Pritisnite **Play**, nato odprite Profiler. Snemati začne samodejno.
2. **Ustavite snemanje** (rdeči gumb za snemanje, zgoraj levo v Profilerju). Dokler
   snema, posamezne sličice ne morete pregledovati.
3. Kliknite kamor koli na graf in izberite eno sličico.
4. Pod grafom levo preklopite spustni meni iz **Timeline** v **Hierarchy**. Timeline
   je lep, Hierarchy pa je tisti s številkami, ki jih lahko razvrstite.
5. Kliknite glavo stolpca **Time ms** za razvrstitev po ceni. Nato kliknite še
   **GC Alloc** in razvrstite po njem. Ti dve razvrstitvi najdeta večino težav v
   večini projektov.
6. V isti vrstici je **iskalno polje**. Vpišite ime skripte in videli boste samo njo.

**Najpomembnejša sta dva stolpca.** *Time ms* pove, koliko časa je nekaj trajalo.
*GC Alloc* pove, koliko pomnilnika je bilo dodeljenega **v tisti sličici**. Dodeljevanje
v vsaki sličici je slabo tudi takrat, ko je videti poceni, ker mora garbage collector
to prej ali slej pospraviti, kar se pozna kot nenaden zastoj.

### Je ozko grlo CPU ali GPU?

Poglejte Stats: `CPU: main 38.0ms render thread 31.7ms`. Če je velika številka pri
glavni niti, so težava vaše skripte ali priprava draw callov. Če je velika pri render
thread oziroma GPU, izrisujete preveč. V tem projektu sta na začetku slaba oba.

> **Eno opozorilo.** To so številke iz **urejevalnika**, ta pa je počasnejši od prave
> zgradbe (build). Za številke, ki jim lahko zaupate, naredite **Development Build** z
> vklopljenim *Autoconnect Profiler* in merite na njem. Za primerjavo pred in po, kar
> delamo tukaj, je urejevalnik povsem v redu.

---

## Kako brati številke v tem dokumentu

Pot kamere gre skozi široke dvorane in ozke kote, zato posamezna meritev ne pove nič.
V izhodišču čas sličice niha med 15,9 ms in 37,9 ms, odvisno od tega, kje je kamera.

Zato je vsaka meritev spodaj **najboljša in najslabša točka enega celega obhoda**.
Pomembna je **najslabša**: to je sličica, ki zgreši proračun in jo igralec občuti kot
zatikanje.

---

## Kje začnemo in kam pridemo

| Čez en obhod kamere | Prej | Potem | |
|---|---|---|---|
| Najslabša sličica | **37,9 ms** (26,4 FPS) | **12,7 ms** (78,5 FPS) | 3,0x hitreje |
| Najboljša sličica | 15,9 ms (62,7 FPS) | 9,9 ms (101,5 FPS) | |
| Batches, najslabše | 7854 | 686 | 11x manj |
| SetPass calls, najslabše | 1874 | 526 | |
| Trikotniki, najslabše | 48,6M | 233k | 208x manj |
| Shadow casters, najslabše | 5547 | 325 | |
| Saved by batching | 0, vedno | 22 do 136 | |
| GC alloc na sličico | 240,3 KB | 0,9 KB | 99,6 % manj |
| Tekstura kamenčkov | 48,0 MB | 42,7 KB | |

---

## Izhodišče: izmerite, preden se česa dotaknete

![Game view in Stats v izhodišču](01-baseline-game-stats.jpg)

| | najboljša točka | najslabša točka |
|---|---|---|
| FPS | 62,7 (15,9 ms) | 26,4 (37,9 ms) |
| Batches | 223 | 7854 |
| SetPass calls | 80 | 1874 |
| Tris | 1,2M | 48,6M |
| Shadow casters | 146 | 5547 |

Ena vrstica v Stats izda prvo težavo, še preden karkoli odprete:
**Saved by batching: 0**, pri vsaki meritvi. Unity ne združuje ničesar.

Zdaj pa Profiler, pogled Hierarchy, ena reprezentativna sličica (CPU 19,04 ms):

![Profiler v izhodišču](02-baseline-profiler.jpg)

| | Time ms | GC Alloc | Klici |
|---|---|---|---|
| PlayerLoop | 14,52 | **240,3 KB** | |
| `Spinner.Update()` | 6,33 | 206,7 KB | 1440 |
| `StatsHud.Update()` | 1,13 | 24,2 KB | 1 |
| `StatsHud.OnGUI()` | 0,40 | 9,0 KB | 2 |
| GC.Alloc | 0,32 | 240,3 KB | 4348 |

Poglejte zadnji stolpec. **240 KB od 240,3 KB** smeti, ki nastanejo v vsaki sličici,
pride iz dveh skript. Ne iz 1440 objektov in ne iz izrisa: iz dveh datotek. To je v
pravih projektih zelo pogosto in prav zato se najprej meri.

---

## Popravek 1: skripta, ki v vsaki sličici opravlja drago delo

> **Težava.** `Spinner.cs` teče na vseh 1440 zabojih in v `Update` počne tri drage
> stvari, 1440-krat na sličico.
> **Popravek.** Shranimo rezultat iskanja komponente, nehamo ustvarjati material za
> vsak zaboj in izbrišemo niz, ki ga nihče ne bere.
> **Pridobitev.** 6,33 ms → **2,63 ms** in 206,7 KB → **0 B** smeti na sličico.

**Kje:** `Assets/OptimizationDemo/Scripts/Spinner.cs`

**Kako jo najdete:** Profiler → Hierarchy → razvrstite po **Time ms**.
`Spinner.Update` je na vrhu. Razvrstite po **GC Alloc** in je spet na vrhu. Kadar ena
stvar zmaga pri obeh razvrstitvah, začnite tam.

**Zakaj je počasna,** vrstico za vrstico:

1. `GetComponent<Renderer>()` se kliče v vsaki sličici. `GetComponent` je *iskanje* med
   komponentami objekta, ne brezplačen dostop do polja. Tu se zgodi 1440-krat na
   sličico brez razloga, saj se odgovor nikoli ne spremeni.
2. `rend.material.color` je najdražja stvar in razlog ni očiten. Branje `.material`
   (namesto `.sharedMaterial`) pripravi Unity do tega, da **ustvari zasebno kopijo
   materiala** za ta objekt. 1440 zabojev tako dobi 1440 različnih materialov in Unity
   jih ne more več obravnavati kot isto stvar in jih združiti. Ena nedolžna lastnost
   tiho uniči združevanje za celotno sceno.
3. `debugLabel = "Crate " + name + ...` v vsaki sličici na vsakem zaboju zgradi nov
   niz. Lepljenje nizov dodeljuje pomnilnik, `name` na GameObjectu pa dodeli še en niz
   povrhu. Od tod pride 206,7 KB, polja pa v projektu nihče nikoli ne prebere.

**Kaj spremenite:**

* Renderer poiščite **enkrat** v `Awake` in ga shranite v polje.
* Za barvo uporabite **`MaterialPropertyBlock`**. Ta spremeni način izrisa objekta,
  ne da bi mu dal lasten material, zato združevanje še naprej deluje.
* Izbrišite niz za razhroščevanje.

Popravljena datoteka je [`Spinner.cs`](Spinner.cs).

**Nauk:** vse v `Update` se zgodi 60-krat na sekundo ali več. Preden kaj napišete,
pomnožite to s številom objektov. `GetComponent`, `Find`, `Camera.main`, gradnja nizov
in LINQ sodijo v `Awake` ali `Start`, ne v `Update`.

---

## Popravek 2: skripta, ki v vsaki sličici preišče celo sceno

> **Težava.** `StatsHud.cs` v vsaki sličici znova zgradi svoj prikaz, vključno s
> preiskovanjem cele scene in poizvedbo LINQ.
> **Popravek.** Potrebne podatke zberemo enkrat, besedilo pa osvežujemo 4-krat na
> sekundo namesto 60-krat.
> **Pridobitev.** 1,13 ms → **0,00 ms** in 24,2 KB → **0 B** pri `Update`; `OnGUI`
> 0,40 ms → 0,15 ms.

**Kje:** `Assets/OptimizationDemo/Scripts/StatsHud.cs`, na objektu `Stats`.

**Kako jo najdete:** isti pogled v Profilerju, razvrščen po **GC Alloc**. En sam
objekt, ki dodeljuje toliko na sličico, izstopa tudi ob 1440 zabojih.

**Zakaj je počasna:**

1. `FindObjectsByType<Spinner>` prehodi **vse objekte v sceni** in zgradi novo polje,
   v vsaki sličici. Preiskovanje scene sodi v zagon, ne v `Update`.
2. `.Where(...).ToList()` v vsaki sličici dodeli iterator LINQ in nato še cel nov
   `List`.
3. `GetComponent<Renderer>()` spet, znotraj te poizvedbe, enkrat na zaboj na sličico.
4. Besedilo se zgradi v vsaki sličici, čeprav človek ne more brati 60 osvežitev na
   sekundo.

**Kaj spremenite:**

* V `Start` enkrat poiščite zaboje in njihove `Renderer`je shranite v polje.
* LINQ zamenjajte z navadno zanko `for`.
* Besedilo osvežujte približno 4-krat na sekundo, s preprostim števcem časa.

Popravljena datoteka je [`StatsHud.cs`](StatsHud.cs).

### Koliko sta ti dve datoteki stali

![Profiler po popravkih skript](03-after-script-fixes-profiler.jpg)

| | prej | potem |
|---|---|---|
| PlayerLoop | 14,52 ms, 240,3 KB | **12,66 ms, 0,9 KB** |
| `Spinner.Update()` | 6,33 ms, 206,7 KB | **2,63 ms, 0 B** |
| `StatsHud.Update()` | 1,13 ms, 24,2 KB | 0,00 ms, 0 B |
| `StatsHud.OnGUI()` | 0,40 ms, 9,0 KB | 0,15 ms, 0,5 KB |

Urejeni sta dve datoteki, smeti na sličico pa padejo z **240,3 KB na 0,9 KB**.
`GC.Alloc` popolnoma izgine s seznama najdražjih stvari. Nič ni bilo spremenjeno v
grafiki in noben objekt ni bil izbrisan.

---

## Popravek 3: izrisovalnik ne sme združevati, sence pa segajo predaleč

> **Težava.** V URP assetu je **SRP Batcher izklopljen**, **Shadow Distance** pa je
> **300 m** v nivoju, kjer tako daleč sploh ne vidite.
> **Popravek.** Eno potrditveno polje in ena številka, spremenjena na 40.
> **Pridobitev.** Najslabša sličica 37,9 ms → **24,5 ms**. Batches 7854 → 3772.
> Trikotniki 48,6M → 21,4M.

**Kje:** `Assets/Settings/PC_RPAsset` (kliknite ga in berite Inspector).

**Kako jo najdete:**

* Stats kaže **Saved by batching: 0**, medtem ko je Batches v tisočih. Če bi Unity
  sploh kaj združeval, ta številka ne bi bila nič.
* **Window → Analysis → Frame Debugger** je pravi dokaz: vklopite ga in stopajte skozi
  draw calle. Pri vsakem piše, zakaj ga ni bilo mogoče združiti s prejšnjim.

**Zakaj je počasno:**

* **SRP Batcher izklopljen.** SRP Batcher je tisto, kar naredi URP hiter. Ko je
  izklopljen, vsak objekt znova od začetka pripravi stanje senčilnika. To je največja
  posamezna pridobitev pri izrisu v tem projektu in je eno samo potrditveno polje.
* **Shadow Distance 300.** Vsak objekt znotraj 300 m od kamere je treba *še enkrat*
  izrisati v senčno mapo, v vsaki sličici. Sobe so majhne in obzidane; nič, kar je 30 m
  stran, ne prispeva vidne sence. Plačevali ste 5547 metalcev senc, da ste jih videli
  morda nekaj sto.

**Kaj spremenite:** obkljukajte **SRP Batcher**. **Shadow Distance** nastavite na
približno **40**.

> **Popravek 1 naredite pred tem in videli boste, zakaj.** Dokler `Spinner` še kliče
> `rend.material`, ima vsak zaboj svoj material in SRP Batcher jim ne more pomagati.
> Če najprej vklopite batcher, bo rezultat razočaral in se boste naučili napačnega
> nauka. Popravki se med seboj prepletajo: nastavitev izrisovalnika vas ne more rešiti
> pred slabo skripto.

---

## Popravek 4: Unity ne ve, kaj se sme premikati

> **Težava.** Nič v nivoju ni označeno kot **Static**, zato mora Unity predpostaviti,
> da bodo stene morda odšle.
> **Popravek.** Obkljukajte **Static** na tleh, stenah in kipih. 327 objektov.
> **Pridobitev.** Sam po sebi skoraj nič. Je pa tisto, kar omogoči popravka 6 in 8.

**Kje:** `Level/Floors`, `Level/Walls`, `Props/Statues` v Hierarchy.

**Kako jo najdete:** kliknite katero koli steno in poglejte **zgoraj desno v
Inspectorju**, ob imenu objekta. Polje **Static** ni obkljukano.

**Zakaj je pomembno:** tri velike optimizacije so na voljo samo za objekte, za katere
Unity ve, da se ne bodo nikoli premaknili:

* **static batching** (vnaprejšnje združevanje mrež)
* **lightmapping** (peka svetlobe v teksture namesto sprotnega računanja)
* **occlusion culling** (vnaprejšnji izračun, kaj je skrito za čim)

Dokler je to polje prazno, nobena od njih ni mogoča.

**Kaj spremenite:** izberite `Floors`, `Walls` in `Statues`, obkljukajte **Static** in
potrdite, ko Unity ponudi, da to velja tudi za otroke. **Zabojev ne označujte**: ti se
vrtijo, označevanje premikajočega se objekta kot Static pa povzroči napake v izrisu.

**Nauk:** to je popravek, ki sam po sebi ne naredi nič, odklene pa vse ostalo. Takih
bo še nekaj. Prav merjenje po vsaki spremembi je tisto, kar loči "neuporabno" od "še
ne uporabno".

---

## Popravek 5: ista težka mreža na vseh razdaljah

> **Težava.** 144 kipov, vsak s približno 65.000 trikotniki, izrisanih v polni
> podrobnosti, ne glede na to, ali zapolnjujejo zaslon ali so pika v daljavi.
> **Popravek.** Vsakemu dodamo **LOD Group** s cenejšimi mrežami, ki v projektu že
> obstajajo.
> **Pridobitev.** Trikotniki **17,7M → 1,5M**, merjeno z istega položaja kamere.

**Kje:** `Props/Statues`. Cenejši mreži že čakata v
`Assets/OptimizationDemo/Generated/Meshes`: `Statue_LOD1` in `Statue_LOD2`.

**Kako jo najdete:** opazujte števec **Tris** v Stats, medtem ko se kamera premika.
Ostaja ogromen tudi takrat, ko so kipi na zaslonu majhni. Hitra preverba: 144 kipov po
65k trikotnikov je 9,4M trikotnikov za okrasje, ki si ga nihče ne ogleduje od blizu.

**Zakaj je počasno:** trikotniki, ki jih igralec ne more razločiti, GPU stanejo
enako. Kip 30 m stran, ki pokriva 20 slikovnih pik, ne potrebuje 65.000 trikotnikov;
pri tej velikosti je 12 segmentov videti enako.

**Kaj spremenite:** dodajte komponento **LOD Group**. LOD0 naj bo izvirna mreža, LOD1
`Statue_LOD1`, LOD2 `Statue_LOD2`, pod približno 3 % višine zaslona pa naj se kip
**odreže (Culled)**. Unity jih nato samodejno menjava glede na to, kako velik je objekt
na zaslonu.

**Nauk:** LOD-i niso o tem, da je model preveč podroben. So o tem, da je preveč
podroben *za število slikovnih pik, ki jih trenutno zaseda*.

---

## Popravek 6: izrisovanje sob, ki jih skrivajo stene

> **Težava.** Stavba zaprtih sob, izrisovalnik pa vseeno obdeluje vse, ker mu nihče ni
> povedal, da stene zapirajo pogled.
> **Popravek.** Spečemo occlusion culling.
> **Pridobitev.** Batches **3482 → 691**, trikotniki **1,5M → 586k**, SetPass calls
> **58 → 13**, z istega položaja kamere.

**Kje:** **Window → Rendering → Occlusion Culling**.

**Kako jo najdete:** premaknite kamero iz ene sobe v drugo in opazujte **Tris** in
**Batches** v Stats. Če se komaj spremenita, ko se vam spremeni cel pogled, geometrija
ne odreže ničesar.

**Zakaj je počasno:** frustum culling (ki je samodejen) odstrani le tisto, kar je za
vami ali ob strani. Nima pojma, da je med kamero in naslednjimi 20 sobami trdna stena.
Te sobe gredo v izris in jih nato zavrže preizkus globine, potem ko ste jih že plačali.

**Kaj spremenite:** z zastavicami Static iz popravka 4 odprite okno in pritisnite
**Bake**. Popravek 4 je nujen prej: occlusion culling upošteva samo objekte, označene
kot Occluder/Occludee Static.

**Potem si to oglejte.** Odprite zavihek **Visualization**, izberite Main Camera in
zaženite pot. V Scene view lahko opazujete, kako cele sobe izginejo v trenutku, ko med
njimi in kamero pride stena. To je najbolj prepričljiv prikaz v celih vajah in traja
deset sekund.

---

## Popravek 7: ogromna tekstura na drobnem objektu

> **Težava.** Tekstura 4096x4096 brez kompresije in z vklopljenim Read/Write, na
> kamenčkih, velikih nekaj slikovnih pik.
> **Popravek.** Štiri nastavitve v Inspectorju.
> **Pridobitev.** **48,0 MB → 42,7 KB**. Približno 1150-krat manj.

**Kje:** `Assets/OptimizationDemo/Generated/Textures/PebbleNoise_4096`. Kliknite jo in
berite Inspector; v nogi pod predogledom piše poraba pomnilnika.

**Kako jo najdete:** **Window → Analysis → Profiler**, nato modul **Memory**, in
poglejte Textures. En vnos obvladuje cel seznam. Lahko pa tudi samo klikate po svojih
teksturah in berete tisto vrstico v nogi.

| prej | potem |
|---|---|
| ![Tekstura prej](04-texture-before.jpg) | ![Tekstura potem](05-texture-after.jpg) |
| 4096x4096 RGB8, Compression None | 256x256 DXT1/BC1, Normal Quality, mipmape vklopljene |
| **48,0 MB** | **42,7 KB** |

**Zakaj je pomembna vsaka nastavitev:**

* **Max Size 4096.** Tekstura potrebuje le toliko slikovnih pik, kolikor velika je
  videti na zaslonu. Ti kamenčki so drobni. 256 je več kot dovolj.
* **Compression: None.** Nestisnjene teksture porabijo približno 4- do 8-krat več
  pomnilnika kot stisnjene, za razliko, ki je na kamenčku nihče ne bo videl.
* **Generate Mipmaps izklopljeno.** Mipmape so manjše vnaprej pripravljene kopije, ki
  se uporabijo, ko je objekt daleč. Brez njih GPU za kamenček, velik 3 slikovne pike,
  bere celo teksturo 4096, kar je počasno in vidno šumeče.
* **Read/Write vklopljen.** To hrani **drugo celo kopijo v pomnilniku CPU**, da lahko
  skripte berejo slikovne pike. Skoraj nič tega ne potrebuje. Tiho podvoji strošek.

**Kaj spremenite:** Max Size **256**, Compression **Normal Quality**, **Generate
Mipmaps** vklopljeno, **Read/Write** izklopljen, nato **Apply**.

**Nauk:** pomnilnik za teksture je običajno največja posamezna postavka v igri in
hkrati najlažje popravljiva. Enkrat pojdite skozi teksture svojega projekta in
verjetno boste našli več takih primerov.

---

## Popravek 8: 36 sprotnih luči s sencami v nivoju, ki se nikoli ne spremeni

> **Težava.** Vsaka soba ima sprotno (realtime) točkovno luč z mehkimi sencami, v
> stavbi, kjer se ne premikajo ne luči ne stene.
> **Popravek.** Izklopite sence ali, še bolje, spečite osvetlitev.
> **Pridobitev.** Del končnega rezultata spodaj. Opozorila v konzoli prenehajo.

**Kje:** `Lights/RoomLight_*` v Hierarchy in Directional Light.

**Kako jo najdete:** **konzola vam to že govori.** Med potjo se polni s sporočili:

> *Reduced additional punctual light shadows resolution by 8 to make 156 shadow maps
> fit in the 2048x2048 shadow atlas*

To je Unity, ki pove, da senčnih map, ki ste jih zahtevali, ne more stlačiti skupaj in
jih zato slabša. Opozorila med igranjem niso šum; preberite jih. **Frame Debugger**
pokaže isto kot ločen senčni prehod za vsako luč.

**Zakaj je počasno:** sprotna luč s sencami pomeni, da je treba sceno v vsaki sličici
izrisati še enkrat z vidika te luči, da nastane njena senčna mapa. 36 luči je 36
dodatnih prehodov izrisa za osvetlitev, ki je v vsaki sličici igre enaka.

**Kaj spremenite, dve možnosti:**

* **Hitra:** na večini sobnih luči nastavite **Shadows: No Shadows**. Sobe so še
  vedno osvetljene, nehate pa plačevati 36 senčnih prehodov. Številke v tem dokumentu
  uporabljajo to možnost.
* **Prava:** lučem nastavite **Mode** na **Baked**, nato zaženite
  **Window → Rendering → Lighting → Generate Lighting**. Unity osvetlitev izračuna
  enkrat in jo shrani v teksture, zato med izvajanjem ne stane nič. Prej znižajte
  *Lightmap Resolution* na približno 10, sicer bo peka trajala zelo dolgo.

> Celotna peka za te meritve ni bila izvedena, ker traja precej dlje od ene šolske
> ure. Zaženite jo sami in poglejte, kakšno razliko naredi.

> **Na Linuxu:** lightmapper na GPU potrebuje OpenCL in pogosto odpove. V oknu Lighting
> nastavite **Lightmapper** na **Progressive CPU**.

**Nauk:** pri vsakem sprotnem učinku se vprašajte: "ali se to med igranjem sploh
spreminja?" Če je odgovor ne, se ga da običajno izračunati vnaprej.

---

## Rezultat

![Končni Game view in Stats](06-final-game-stats.jpg)

| | najboljša točka | najslabša točka |
|---|---|---|
| FPS | 101,5 (9,9 ms) | 78,5 (12,7 ms) |
| Batches | 107 | 686 |
| SetPass calls | 87 | 526 |
| Tris | 40,1k | 233,0k |
| Shadow casters | 62 | 325 |
| Saved by batching | 22 do 136 | |

Najslabša sličica je šla s **37,9 ms na 12,7 ms**. Prej je bil nivo v vsaki odprti sobi
nad 33 ms in je zgrešil celo proračun za 30 FPS. Zdaj povsod ostaja znotraj proračuna
16,7 ms za 60 FPS, in to z rezervo.

Iz scene ni bilo odstranjeno nič. Istih 1440 zabojev, istih 144 kipov, istih 36 sob,
iste luči. Le nepotrebnega dela ne opravlja več.

---

## Seznam za vaš lastni projekt

V tem vrstnem redu, ker vsak korak naredi naslednjega smiselnega:

1. **Najprej izmerite** in številke zapišite. Stats za pregled, Profiler za
   podrobnosti. Preden začnete, ugotovite, ali vas omejuje CPU ali GPU.
2. **Skripte:** v `Update` ne sme biti ničesar, kar bi lahko bilo v `Start`. Brez
   `GetComponent`, brez `Find`, brez LINQ, brez gradnje nizov na sličico. Razvrstite
   Profiler po **GC Alloc** in popravite tisto, kar je na vrhu.
3. **Materiali:** uporabljajte `sharedMaterial` ali `MaterialPropertyBlock`, nikoli
   `.material`, razen če res želite svojo kopijo.
4. **Označite kot Static** vse, kar se ne premika, nato s Frame Debuggerjem potrdite,
   da se združevanje res dogaja.
5. **LOD-i** za težke mreže, **occlusion culling** za notranje nivoje.
6. **Velikosti in kompresija tekstur**, ki ustrezajo temu, kako velik je objekt na
   zaslonu. Preverite v modulu Memory.
7. **Specite osvetlitev** povsod, kjer se luči in geometrija ne premikajo. Shadow
   distance naj bo kratka.
8. **Po vsaki spremembi znova izmerite** in številko shranite. Če sprememba ni
   pomagala, jo razveljavite; zdaj veste o svojem projektu nekaj, česar prej niste.

---

## Datoteke tukaj

* [`Spinner.cs`](Spinner.cs) in [`StatsHud.cs`](StatsHud.cs), popravljeni različici
  obeh skript, s komentarji, ki pojasnjujejo vsako spremembo.
* [`ApplyFixes.cs`](ApplyFixes.cs), skripta za urejevalnik. Dajte jo v
  `Assets/OptimizationDemo/Editor/` in dodala bo meni
  **Tools → Optimization Demo → Solution** z eno postavko na popravek, tako da jih
  lahko uporabite enega za drugim in vmes merite.

Za vrnitev na pokvarjeno različico preklopite na vejo `third-tutorial`.
