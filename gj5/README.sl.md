# Game Jam 5: Blender → Mixamo → Unity

Kriteriji ocenjevanja in gradivo za pripravo. English version: [README.md](README.md)

> **Žanr:** pripovedna raziskovalna igra (narrative exploration, obvezno) · **Glavne teme:** modeliranje v Blenderju, izvoz FBX, rigging in animacije v Mixamu, uvoz Humanoid v Unity · **Trajanje:** 180 min (približno 40 min uvoda, ker je Blender nov) · **Točke:** 25

| Skupina | Kdaj | Kje | Rok oddaje (zaprtje) |
|---|---|---|---|
| Slovenska | ponedeljek, 14. december 2026, 9.00 do 12.00 | RLab4 | 11.20 (11.50) |
| Angleška | sreda, 16. december 2026, 8.30 do 11.30 | RLab1 | 10.50 (11.20) |

> **e-učilnica trenutno ne deluje**, zato je gradivo tukaj. Glede oddaje me vprašajte osebno (glej [Oddaja](#oddaja)).

## Pred jamom (doma)

> **Namestite Blender 5.2 LTS.** Na računalnikih v laboratoriju je **Blender 5.2.2 LTS**, zato doma namestite katerokoli različico **5.2.x** (najnovejša 5.2 je v redu). Prenesete ga na [blender.org → Download → Long-term Support](https://www.blender.org/download/lts/), 5.2 ([namestitev na Windows](https://docs.blender.org/manual/en/5.2/getting_started/installing/windows.html)).
>
> **Ne uporabljajte Blenderja 5.3.** Datoteka, shranjena v 5.3, se v 5.2 na laboratorijskih računalnikih morda ne odpre pravilno.

> **Ustvarite Adobe račun za Mixamo.** Mixamo je brezplačen, potrebujete pa Adobe račun. Pred jamom se enkrat prijavite na [mixamo.com](https://www.mixamo.com/), da med jamom ne izgubljate časa s tem.

Če imate 15 minut, odprite Blender in se poskusite premikati po pogledu (glej [Modeliranje lika](#modeliranje-lika-m1)). Prvi del jama bo veliko lažji.

## Vsebina

1. [Obseg in pravila](#obseg-in-pravila)
2. [Kriteriji ocenjevanja](#kriteriji-ocenjevanja)
3. [Modeliranje lika (M1)](#modeliranje-lika-m1)
4. [Izvoz FBX s pravo velikostjo in usmerjenostjo (M2)](#izvoz-fbx-s-pravo-velikostjo-in-usmerjenostjo-m2)
5. [Mixamo rig in animacije v Unityju (M3)](#mixamo-rig-in-animacije-v-unityju-m3)
6. [Igralni lik, lastni rekviziti in materiali (S1, S2, S3)](#igralni-lik-lastni-rekviziti-in-materiali-s1-s2-s3)
7. [Ročni rig, ključne sličice in Timeline prizor (B1, B2, B3)](#ročni-rig-ključne-sličice-in-timeline-prizor-b1-b2-b3)
8. [Demo](#demo)
9. [Oddaja](#oddaja)

Doslej ste igre sestavljali iz kock, kapsul in brezplačnih assetov. Tokrat je glavni lik vaš: zmodelirate ga v Blenderju, Mixamo ga riggira in animira, nato pa ga prenesete v Unity kot Humanoid, ki hodi po vašem nivoju. To je postopek, po katerem nastane večina 3D likov v igrah, le v manjši različici.

Žanr je obvezen: igra mora na demu delovati kot **pripovedna raziskovalna igra**. Kot vaš lik se sprehajate po majhnem prostoru in odkrivate zgodbo: zapisek na mizi, glas, ko vstopite v sobo, vrata, ki se odprejo, ko nekaj najdete. Počasen tempo, boj ni potreben. Če ocenjevalec v prvih 30 sekundah ne vidi, da raziskujete in da nekaj pripoveduje zgodbo, pogoj glede žanra ni izpolnjen.

## Obseg in pravila

* **Vaš lik in točkovani rekviziti morajo biti vaši modeli iz Blenderja.** Preprosto je v redu: kockast low-poly humanoid iz nekaj kock je dovolj. Ocenjuje se postopek, ne umetniška kakovost.
* **Rigging in animacije iz Mixama so dovoljeni.** Prav za to gre pri M3.
* **Ostalo lahko ponovno uporabite.** Uporabite kontroler in kamero iz Jama 2 (Input System, Cinemachine, blend tree) ali [primere rešitev](https://github.com/milivojcevic6/GameDev26-27/tree/gj-examples). Okolje je lahko iz brezplačnih assetov iz Asset Storea.
* **Ostanite znotraj tega, kar smo obdelali.** Kiparjenje, podrobne teksture, simulacija las ali oblačil ne prinesejo točk in vam pojejo jam.
* **Pogoj za opravljen jam:** igro predstavite in dosežete vsaj 15 točk, pri čemer so vsi Must kriteriji v celoti izpolnjeni. Must kriteriji so vse ali nič, pri Should in Bonus so možne delne točke.

## Kriteriji ocenjevanja

25 točk: 15 Must, 7 Should, 3 Bonus.

| # | Kriterij | Točke | Pokažite na demu |
|---|---|---|---|
| | **MUST: 15 TOČK (VSE ALI NIČ PRI VSAKEM KRITERIJU)** | | |
| M1 | **Lasten humanoidni model iz Blenderja.** Lik, ki ste ga zmodelirali sami: glava, telo, dve roki, dve nogi, v T-pozi (ali A-pozi). | 5 | Za trenutek pokažite model v Blenderju. |
| M2 | **Pravilna velikost in usmerjenost FBX.** V Unityju je lik približno človeške velikosti in gleda naprej, brez popravljanja rotacije ali velikosti na GameObjectu. | 3 | Ob lik postavite privzeto kapsulo, izberite lik in pokažite Rotation 0, 0, 0 in Scale 1, 1, 1. |
| M3 | **Mixamo rig z vsaj 2 animacijama v Unityju.** Samodejno riggiran v Mixamu, uvožen kot Humanoid, z vsaj dvema animacijama iz Mixama (npr. idle in walk) v Animator Controllerju. | 7 | Pokažite, kako lik preklaplja med animacijama. |
| | **SHOULD: 7 TOČK (DELNE TOČKE MOŽNE)** | | |
| S1 | **Igralni lik.** Upravljate svoj lik, animacije pa se ujemajo z gibanjem. | 3 | Sprehodite se, ustavite in spet pojdite. |
| S2 | **Vsaj 2 lastna rekvizita.** Vsaj dva rekvizita, ki ste ju zmodelirali v Blenderju in sta uporabljena v nivoju (npr. svetilka, skrinja, kažipot). | 2 | Med hojo ju pokažite. |
| S3 | **Materiali na modelu.** Vsaj dva različna materiala na liku (npr. koža in oblačila), ki se vidita v Unityju. | 2 | Pokažite lik od blizu. |
| | **BONUS: 3 TOČKE (DELNE TOČKE MOŽNE)** | | |
| B1 | **Ročni rig in weight painting.** Model, ki ste ga v Blenderju riggirali ročno: armatura, Automatic Weights in popravki v načinu Weight Paint. | 1 | Postavite ga v pozo v Blenderju. |
| B2 | **Ročno animirana animacija.** Animacija, ki ste jo sami naredili s ključnimi sličicami, v Blenderju ali v Unityjevem oknu Animation. | 1 | Sprožite jo v igri. |
| B3 | **Timeline prizor.** Kratek prizor, narejen s Timelinom (premik kamere in nekaj, kar se zgodi). | 1 | Predvajajte ga (uvod ali ob trenutku zgodbe). |

## Modeliranje lika (M1)

**Premikanje po Blenderju:** srednji gumb miške za vrtenje, **Shift** + srednji gumb za premik, kolešček za približevanje. Numerična tipkovnica **1** / **3** / **7** da pogled od spredaj, s strani in od zgoraj. **Tab** preklaplja med Object Mode in Edit Mode. **G**, **R** in **S** premaknejo, zavrtijo in povečajo; za omejitev na os nato vtipkajte **X**, **Y** ali **Z**.

1. Začnite s privzeto kocko. V Edit Mode jo prerežite na pol po osi X in dodajte modifikator **Mirror**, da modelirate samo eno stran.
2. Telo sestavite z **ekstrudiranjem** ploskev (**E**): trup, nato roki vstran (T-poza), nato nogi navzdol. **Ctrl+R** (loop cut) doda robove tam, kjer potrebujete sklepe (komolci, kolena), da se rig kasneje lepše upogiba.
3. Glava je lahko del iste mreže ali ločena kocka, ki jo na koncu združite s **Ctrl+J**.
4. Lik naj bo visok približno **1,8 m** (preverite *Dimensions* na plošči **N**), s **stopali na Z = 0** in obrnjen proti **−Y**, da mu v pogledu od spredaj (numerična 1) vidite obraz.
5. Uveljavite modifikator Mirror, nato **Object → Apply → All Transforms** (**Ctrl+A**), da so položaj, rotacija in velikost pred izvozom čisti.

> **Kaj ima Mixamov auto-rigger rad:** eno mrežo, T-pozo (ali A-pozo), obrnjeno naprej, roke in noge jasno ločene od telesa in med sabo. Še brez armature. Naj bo preprosto: nekaj sto do nekaj tisoč ploskev je čisto dovolj.

**Dodatno branje:**

* [Modifikator Mirror (Blender Manual)](https://docs.blender.org/manual/en/5.2/modeling/modifiers/generate/mirror.html)
* [Loop Cut and Slide (Blender Manual)](https://docs.blender.org/manual/en/5.2/modeling/meshes/editing/edge/loopcut_slide.html)
* [Uveljavljanje transformacij (Blender Manual)](https://docs.blender.org/manual/en/5.2/scene_layout/object/editing/apply.html)

## Izvoz FBX s pravo velikostjo in usmerjenostjo (M2)

Blender ima za os navzgor Z, Unity pa Y. To uredijo nastavitve izvoza FBX, tako da modela v Unityju nikoli ne vrtite ali povečujete. Iste nastavitve uporabite za vse, kar izvozite (lik za Mixamo in rekvizite za Unity).

1. Izberite objekt(e), nato **File → Export → FBX (.fbx)**.
2. **Include:** obkljukajte *Selected Objects*, Object Types *Mesh* (in *Armature* za B1).
3. **Transform:** Scale **1.0**, *Apply Scalings* **FBX All**, Forward **−Z Forward**, Up **Y Up**, obkljukajte *Apply Unit* in **Apply Transform**.
4. FBX povlecite v Unityjevo okno Project. V Inspectorju na zavihku **Model** pustite *Scale Factor* 1 in vklopljen *Convert Units*.
5. Postavite ga v sceno poleg privzete **kapsule** (visoke 2 m). Vaš lik naj bo malo nižji, stoji na tleh in gleda v smer modre puščice Z.

> **Popravite v Blenderju, ne v Unityju.** Če model leži, je drobcen ali ogromen, ali gleda nazaj, spremenite nastavitve izvoza (ali uveljavite transformacije) in ga izvozite znova. Vrtenje GameObjecta v Unityju težavo le skrije in za M2 ne šteje.

**Dodatno branje:**

* [Izvoz FBX (Blender Manual)](https://docs.blender.org/manual/en/5.2/files/import_export/fbx_legacy.html)
* [Uvoz modela (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/importing-model-files)
* [Zavihek Model: Scale Factor in Convert Units (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/fbximporter-model)

## Mixamo rig in animacije v Unityju (M3)

### V Mixamu

1. Na [mixamo.com](https://www.mixamo.com/) kliknite **Upload Character** in izberite svoj FBX.
2. Auto-rigger vas prosi, da postavite oznake na **brado, zapestja, komolce, kolena in mednožje**. Uporabite *Skeleton LOD: Standard* in kliknite Next. Preverite predogled: če se roke ali noge čudno upogibajo, se vrnite in premaknite oznake.
3. **Najprej prenesite lik:** *Format* **FBX for Unity (.fbx)**, *Pose* **T-pose**, kar vam da riggiran model **s kožo** (skin).
4. Izberite animacije (poiščite *Idle* in *Walking*). Pri hoji in teku obkljukajte **In Place**, ker lik premika vaš kontroler, ne animacija. Vsako prenesite z možnostjo **Without Skin** (samo animacija, veliko manjše datoteke).

### V Unityju

1. Uvozite FBX lika. Na zavihku **Rig** nastavite *Animation Type* na **Humanoid**, *Avatar Definition* na **Create From This Model** in kliknite Apply. Unity preveri kosti in zgradi Avatar.
2. Za vsak FBX z animacijo: zavihek **Rig**, *Animation Type* **Humanoid**, *Avatar Definition* **Copy From Other Avatar**, izberite avatar svojega lika, Apply. Na zavihku **Animation** pri idle in walk obkljukajte **Loop Time**.
3. Ustvarite **Animator Controller** s stanjema *Idle* in *Walk* ter parametrom tipa float **Speed** (ali ponovno uporabite blend tree iz Jama 2). Dodelite ga **Animatorju** lika.
4. Če uporabljate animacije *In Place*, na Animatorju izklopite **Apply Root Motion**.

> **Koža enkrat, animacije brez kože.** Mrežo potrebuje samo lik. Če vsako animacijo prenesete s kožo, je projekt po nepotrebnem velik, kar je tudi glavni razlog, da zip preseže 100 MB.

**Dodatno branje:**

* [Mixamo rigging in animacija (Adobe Help)](https://helpx.adobe.com/creative-cloud/help/mixamo-rigging-animation.html)
* [Mixamo FAQ (Adobe Help)](https://helpx.adobe.com/en/creative-cloud/faq/mixamo-faq.html)
* [Uvoz modela s humanoidnimi animacijami (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/configuringthe-avatar)
* [Humanoid Avatar (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/avatar-creationand-setup)
* [Retargeting humanoidnih animacij (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/avatar-creationand-setup/retargeting)
* [Okno Animator (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/animation-animator-controller/animator-window)

## Igralni lik, lastni rekviziti in materiali (S1, S2, S3)

### Igralni lik (S1)

Lik postavite pod igralca iz Jama 2 (ali pod nov CharacterController s Cinemachine kamero) in hitrost gibanja posredujte Animatorju:

```csharp
[SerializeField] Animator animator;
[SerializeField] CharacterController controller;

void Update() {
    Vector3 v = controller.velocity;
    animator.SetFloat("Speed", new Vector3(v.x, 0f, v.z).magnitude);
}
```

Prehod Idle → Walk naj se zgodi, ko je *Speed* večji od približno 0,1, in nazaj, ko je manjši. Odkljukajte *Has Exit Time*, da je preklop takojšen.

### Lastni rekviziti (S2)

V Blenderju zmodelirajte vsaj dva rekvizita (svetilko, skrinjo, kažipot, klop). Uveljavite transformacije, izvozite ju z istimi nastavitvami FBX kot zgoraj in jima v Unityju dodajte colliderje. Rekviziti, ki so del zgodbe (skrinja z zapiskom, svetilka, ki se prižge), naredijo žanr bolj jasen.

### Materiali na modelu (S3)

V Blenderju odprite **Material Properties**, kliknite **New** in nastavite *Base Color*. Dodajte drugo mesto za material, v Edit Mode izberite ploskve in kliknite **Assign**. V Unity pridejo materiali skupaj s FBX; na zavihku **Materials** jih z **Extract Materials** izvlecite, da jih lahko urejate kot URP materiale. Če so se barve na poti skozi Mixamo izgubile, v Unityju ustvarite URP Lit materiale in jih dodelite pod *Remapped Materials*.

**Dodatno branje:**

* [Dodeljevanje materialov (Blender Manual)](https://docs.blender.org/manual/en/5.2/render/materials/assignment.html)
* [Zavihek Materials (Unity)](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/fbximporter-materials)

## Ročni rig, ključne sličice in Timeline prizor (B1, B2, B3)

### Ročni rig in weight painting (B1)

Vzemite enega od rekvizitov ali drug, preprostejši lik. V Blenderju: **Add → Armature**, nato v Edit Mode ekstrudirajte kosti (**E**) vzdolž oblike. Izberite mrežo, nato s **Shift** še armaturo in uporabite **Parent (Ctrl+P) → With Automatic Weights**. Armaturo postavite v pozo, da jo preizkusite, in kjer se kaj napačno upogne, popravite v načinu **Weight Paint**.

### Ročno animirana animacija (B2)

Nekaj animirajte sami s ključnimi sličicami. V Blenderju se z miško postavite nad lastnost in pritisnite **I** za ključno sličico, premaknite časovnico, spremenite vrednost in jo znova označite. V Unityju isto deluje v **Window → Animation → Animation** z gumbom za snemanje. Vrata, ki se odprejo, ko igralec prebere zapisek, so dovolj.

### Timeline prizor (B3)

Odprite **Window → Sequencing → Timeline**. Če ga ni v meniju, iz Package Managerja dodajte paket **Timeline**. Izberite prazen GameObject, v oknu Timeline kliknite **Create** in dodajte sledi: **Animation Track** za kamero (ali Cinemachine kamero), ki se premika skozi sceno, in še Activation ali Animation sled za nekaj, kar se zgodi. Na Playable Directorju obkljukajte *Play On Awake* za uvodni prizor, ali pa iz triggerja pokličite `director.Play()`.

**Dodatno branje:**

* [Armature (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/armatures/introduction.html)
* [Armature Deform Parent: With Automatic Weights (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/armatures/skinning/parenting.html)
* [Način Weight Paint (Blender Manual)](https://docs.blender.org/manual/en/5.2/sculpt_paint/weight_paint/introduction.html)
* [Ključne sličice (Blender Manual)](https://docs.blender.org/manual/en/5.2/animation/keyframes/introduction.html)
* [Delo s Timelinom (Unity)](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/wf-overview.html)
* [Timeline (Unity)](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/index.html)

## Demo

* Približno **2 minuti**: okoli 90 sekund igranja in eno vprašanje učitelja.
* Postavke predstavite **v vrstnem redu kriterijev** (M1 do B3), da jih lahko vsako preverimo v okviru časa.
* Začnite s sprehodom kot vaš lik in sprožite prvi trenutek zgodbe. To v prvih 20 sekundah pokaže M1, M3, S1 in žanr. Za M2 imejte ob liku pripravljeno kapsulo, Blender pa odprt v ozadju.
* V zadnjih minutah posnemite **60 do 90 sekund** posnetka zaslona in ga shranite skupaj s projektom.

## Oddaja

e-učilnica ne deluje, zato me tokrat **vprašajte osebno**, kako oddati. [ODDAJA do 11:40](https://univerzaupr-my.sharepoint.com/:f:/g/personal/89243015_student_upr_si/IgD0GGSE2SVxQ44gqzMW6XgcARUD7JVvNuHwBIY3zuyAyaQ?e=FH59A0)

Medtem lahko že izpolnite [oddajni listek](Jam_5_Submission_Slip.html): odprite ga, kliknite **Download raw file**, preneseno datoteko odprite v brskalniku, jo izpolnite in kliknite *Copy text*.

Naj bo projekt majhen: pred zipanjem izbrišite `Library`, `Temp`, `Obj`, `Logs`, `Build` in `.vs`, animacije iz Mixama pa prenesite **brez kože** (Without Skin).

---

*Game Jam 5 · pripovedna raziskovalna igra (Blender → Mixamo → Unity) · 25 točk · lik in točkovani rekviziti morajo biti vaši modeli iz Blenderja · rigging in animacije iz Mixama so dovoljeni. Povezave kažejo na Blender 5.2 LTS Manual, Adobovo pomoč za Mixamo in Unity 6.3 Manual.*
