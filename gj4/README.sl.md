# Game Jam 4: UI, zvok in vizualna dodelava

Kriteriji ocenjevanja in gradivo za pripravo. English version: [README.md](README.md)

> **Žanr:** prvoosebna streljanka (FPS, obvezno) · **Glavne teme:** meniji in HUD, Shader Graph, pečena osvetlitev, Audio Mixer · **Trajanje:** 180 min · **Točke:** 25

| Skupina | Kdaj | Kje | Rok oddaje (zaprtje) |
|---|---|---|---|
| Slovenska | ponedeljek, 7. december 2026, 9.00 do 12.00 | RLab2 | 11.20 (11.50) |
| Angleška | sreda, 9. december 2026, 8.30 do 11.30 | RLab1 | 10.50 (11.20) |

> **e-učilnica trenutno ne deluje**, zato je gradivo tudi tukaj. Kako oddate, je opisano [na koncu strani](#oddaja).

## Vsebina

1. [Obseg in pravila](#obseg-in-pravila)
2. [Kriteriji ocenjevanja](#kriteriji-ocenjevanja)
3. [Glavni meni (M1)](#glavni-meni-m1)
4. [HUD v živo (M2)](#hud-v-živo-m2)
5. [Shader Graph, ki ga upravlja skripta (M3)](#shader-graph-ki-ga-upravlja-skripta-m3)
6. [Pečena osvetlitev (M4)](#pečena-osvetlitev-m4)
7. [Meni za pavzo in zaslon z rezultati (S1, S2)](#meni-za-pavzo-in-zaslon-z-rezultati-s1-s2)
8. [Audio Mixer (S3)](#audio-mixer-s3)
9. [Skaliranje UI (S4)](#skaliranje-ui-s4)
10. [Sonde, animiran UI in vertex shader (B1, B2, B3)](#sonde-animiran-ui-in-vertex-shader-b1-b2-b3)
11. [Demo](#demo)
12. [Oddaja](#oddaja)

Dosedanji jami so bili o tem, kako igra deluje. Ta je o tem, kako izgleda, kako zveni in kako je zapakirana: meni, iz katerega se igra začne, HUD, ki igralcu pove, kaj se dogaja, shader, ki se odzove, ko nekaj zadenete, osvetlitev, ki je vnaprej pečena namesto računana sproti, in zvok, katerega glasnost lahko igralec nastavi. Prav to loči prototip od igre.

Žanr je obvezen: igra mora na demu delovati kot prvoosebna streljanka. Kamera v višini oči igralca, orožje ali vsaj merek, nekaj, v kar streljate, ter zdravje ali naboji, ki jih spremljate. Če ocenjevalec v prvih 30 sekundah ne prepozna FPS-ja, pogoj glede žanra ni izpolnjen.

## Obseg in pravila

* **FPS kontroler se ne ocenjuje.** Lahko ga napišete sami (kamera kot otrok igralca, obračanje z miško prek Input Systema) ali uporabite Unityjev brezplačni paket *Starter Assets - FirstPerson* iz Asset Storea. Točke so za UI, shader, osvetlitev in zvok, ne za premikanje.
* **Streljanje je lahko preprosto.** En `Physics.Raycast` iz sredine kamere ob kliku je dovolj. Tarče so lahko statične, lahko pa ponovno uporabite sovražnika iz Jama 3.
* **Uporabljamo uGUI (Canvas).** Meniji in HUD so narejeni s Canvasom, gumbi in TextMeshPro besedilom, ne z UI Toolkitom.
* **Ostanite znotraj tega, kar smo obdelali.** Čas, porabljen za neobdelana orodja (lastni 3D modeli, multiplayer, zapleten sistem orožij), ne prinese točk in vam poje jam.
* **Pogoj za opravljen jam:** igro predstavite in dosežete vsaj 15 točk, pri čemer so vsi Must kriteriji v celoti izpolnjeni. Must kriteriji so vse ali nič, pri Should in Bonus so možne delne točke.

> **Prvič kliknite Import.** Ko prvič dodate TextMeshPro besedilo, Unity vpraša glede TMP Essential Resources. Kliknite **Import TMP Essentials**, sicer se besedilo ne prikaže. Če ste okno zaprli, je ukaz v **Window → TextMeshPro → Import TMP Essential Resources**.

## Kriteriji ocenjevanja

25 točk: 15 Must, 7 Should, 3 Bonus.

| # | Kriterij | Točke | Pokažite na demu |
|---|---|---|---|
| | **MUST: 15 TOČK (VSE ALI NIČ PRI VSAKEM KRITERIJU)** | | |
| M1 | **Glavni meni.** Ločena scena z gumbom za začetek igre in gumbom za izhod. Začetek naloži sceno z igro. | 4 | Demo začnite v meniju in igro zaženite z gumbom. |
| M2 | **HUD v živo.** Vsaj dve vrednosti na zaslonu (na primer zdravje in naboji), ki se med igranjem posodabljata. | 4 | Streljajte in izgubite nekaj zdravja, da se obe vrednosti vidno spremenita. |
| M3 | **Shader Graph, ki ga upravlja skripta.** Vaš lasten Shader Graph z izpostavljeno lastnostjo, ki jo skripta med igro spreminja, na primer blisk ob zadetku. | 4 | Zadenite tarčo, pokažite učinek, nato odprite graf in pokažite lastnost na Blackboardu. |
| M4 | **Pečena osvetlitev.** Statični objekti, luči v načinu Baked ali Mixed in generirane lightmape. | 3 | Odprite okno Lighting in pokažite pečene lightmape. |
| | **SHOULD: 7 TOČK (DELNE TOČKE MOŽNE)** | | |
| S1 | **Meni za pavzo.** Tipka (npr. Esc) ustavi igro in odpre meni z gumboma za nadaljevanje in vrnitev v glavni meni. | 2 | Med igro pritisnite Esc, pokažite, da se je igra ustavila, in nadaljujte. |
| S2 | **Zaslon z rezultati.** Na koncu igre (zmaga ali poraz) zaslon z izidom, npr. točke, čas ali število zadetkov, in gumb za ponovno igro. | 2 | Končajte igro in pokažite zaslon z rezultati. |
| S3 | **Audio Mixer s skupinama SFX in glasba ter nastavitvami glasnosti.** Mixer s skupinama SFX in Music, izpostavljenima parametroma glasnosti in drsnikoma v meniju, ki ju spreminjata. | 2 | Premaknite drsnik za glasbo, nato za SFX, da se razlika sliši. |
| S4 | **Skaliranje UI pri dveh razmerjih stranic.** Canvas Scaler nastavljen na Scale With Screen Size in UI, ki ostane berljiv in na mestu pri dveh različnih razmerjih. | 1 | V Game pogledu preklopite med npr. 16:9 in 4:3. |
| | **BONUS: 3 TOČKE (DELNE TOČKE MOŽNE)** | | |
| B1 | **Light ali reflection sonde.** Light Probes (ali Adaptive Probe Volume) za premikajoče se objekte ali Reflection Probe za odseve na sijočih površinah. | 1 | Pokažite premikajoč se objekt, ki dobi pečeno svetlobo, ali odsev. |
| B2 | **Animirani prehodi UI.** Meniji, ki se ne pojavijo kar naenkrat, ampak s prehodom, npr. pojemanjem ali drsenjem. | 1 | Odprite in zaprite meni. |
| B3 | **Shader z vertex displacementom.** Shader Graph, ki premika oglišča, npr. vihrajoča zastava, voda ali utripajoč objekt. | 1 | Pokažite objekt, ki se premika zaradi shaderja. |

## Glavni meni (M1)

1. Ustvarite novo sceno, na primer `MainMenu`, in dodajte Canvas (desni klik v Hierarchy → **UI → Canvas**).
2. Dodajte naslov (**UI → Text - TextMeshPro**) in dva gumba (**UI → Button - TextMeshPro**).
3. Spodnjo skripto dajte na prazen GameObject in jo v Inspectorju povežite pod gumbovim **On Click ()**.
4. Obe sceni dodajte v **File → Build Profiles → Scene List**, meni na prvo mesto.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {
    public void Play() { SceneManager.LoadScene("Game"); }
    public void Quit() { Application.Quit(); }
}
```

> **Scena mora biti v Scene List.** `LoadScene` najde samo scene, dodane v **Build Profiles → Scene List**. Če je tam ni, dobite napako, da scena ne obstaja, čeprav jo vidite v oknu Project. `Application.Quit()` v editorju ne naredi ničesar, deluje samo v buildu.

**Dodatno branje:**

* [Canvas (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/UICanvas.html)
* [Button (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Button.html)
* [SceneManager.LoadScene](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scenemanagement/scenemanager/loadscene)

## HUD v živo (M2)

HUD je Canvas v sceni z igro z nekaj besedili, ki jih posodablja skripta. Besedilo posodobite, ko se vrednost spremeni (ob strelu, ob zadetku), ne vsak frame.

```csharp
using TMPro;

[SerializeField] TMP_Text healthText;
[SerializeField] TMP_Text ammoText;

public void UpdateHud(int health, int ammo) {
    healthText.text = "HP " + health;
    ammoText.text = ammo + " / 30";
}
```

Če ste v Jamu 3 naredili dogodek (S1), ga lahko uporabite tudi tukaj: dogodek "zadetek" dobi HUD kot še enega poslušalca.

Za merek na sredini zaslona je dovolj majhna slika ali `+` v TextMeshPro besedilu, zasidranem na sredino Canvasa.

**Dodatno branje:**

* [TextMesh Pro v uGUI](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/TextMeshPro/index.html)

## Shader Graph, ki ga upravlja skripta (M3)

Shader določa, kako izgleda površina. Ko ima shader lastnost, ki jo lahko nastavi skripta, se lahko videz odziva na dogajanje v igri.

V URP projektu je Shader Graph že na voljo. Primer: blisk, ko nekaj zadenete.

1. Desni klik v oknu Project → **Create → Shader Graph → URP → Lit Shader Graph**. Odprite ga z dvojnim klikom.
2. Na **Blackboard** dodajte lastnost tipa **Float** z imenom `Flash Amount`. V **Graph Inspectorju** preverite njeno ime **Reference**, na primer `_FlashAmount`.
3. Dodajte Base Color (Color) ali teksturo, nato vozlišče **Lerp**: A je osnovna barva, B je bela, T je Flash Amount. Izhod povežite na **Base Color** (ali **Emission**, da žari).
4. Shranite (**Save Asset**), iz grafa naredite material in ga dodelite tarči.

```csharp
[SerializeField] Renderer rend;
static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

public void Hit() { StartCoroutine(Flash()); }

IEnumerator Flash() {
    rend.material.SetFloat(FlashId, 1f);
    yield return new WaitForSeconds(0.1f);
    rend.material.SetFloat(FlashId, 0f);
}
```

Strel, ki to sproži, je lahko en sam raycast iz kamere:

```csharp
if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 100f)
    && hit.collider.TryGetComponent(out Target target)) {
    target.Hit();
}
```

> **Uporabite Reference, ne prikaznega imena.** `SetFloat("Flash Amount", ...)` ne naredi ničesar in ne javi napake. Skripta mora uporabiti ime Reference iz Graph Inspectorja, na primer `_FlashAmount`. In graf shranite, preden ga preizkusite.

**Dodatno branje:**

* [Ustvarjanje shader grafa in uporaba z materialom](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/First-Shader-Graph.html)
* [Blackboard in lastnosti](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Blackboard.html)
* [Material.SetFloat](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/material/setfloat)
* [Material.SetColor](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/material/setcolor)

## Pečena osvetlitev (M4)

Pečena osvetlitev svetlobo in sence izračuna vnaprej in jih shrani v teksture (lightmape). Igra izgleda bolje in teče hitreje, cena pa je, da se pečena svetloba med igro ne spreminja.

1. Izberite vse objekte v nivoju, ki se ne premikajo (tla, stene, zaboji), in obkljukajte **Static** desno zgoraj v Inspectorju (vsaj **Contribute GI**).
2. Lučem nastavite **Mode** na **Baked** ali **Mixed**.
3. Odprite **Window → Rendering → Lighting** in kliknite **Generate Lighting**.

> **Peka traja.** Prvo peko začnite zgodaj in medtem delajte na meniju. Med preizkušanjem v oknu Lighting znižajte **Lightmap Resolution**, da bo peka hitrejša. Premikajoči se objekti (igralec, tarče) iz lightmap ne dobijo svetlobe, za to so sonde (B1).

**Dodatno branje:**

* [Lightmape (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/direct-and-indirect-lighting/lightmapping)

## Meni za pavzo in zaslon z rezultati (S1, S2)

### Meni za pavzo (S1)

Meni za pavzo je panel na HUD Canvasu, ki je skrit, dokler ga tipka ne prikaže. Igro ustavite s `Time.timeScale` in sprostite kazalec, da se da klikniti gumbe.

```csharp
[SerializeField] GameObject pauseMenu;
bool paused;

public void TogglePause() {
    paused = !paused;
    pauseMenu.SetActive(paused);
    Time.timeScale = paused ? 0f : 1f;
    Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
    Cursor.visible = paused;
}
```

Gumb "nazaj v glavni meni" naj pred `LoadScene` nastavi `Time.timeScale = 1f`, sicer se naslednja igra začne zamrznjena.

### Zaslon z rezultati (S2)

Še en skrit panel, ki se pokaže, ko se igra konča: vse tarče zadete, čas je potekel ali zdravje je padlo na nič. Pokaže izid (točke, čas, natančnost) in ima gumb, ki znova naloži sceno.

**Dodatno branje:**

* [Time in timeScale](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time)
* [Cursor.lockState](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/cursor/lockstate)

## Audio Mixer (S3)

1. Desni klik v oknu Project → **Create → Audio Mixer**. Odprite ga (**Window → Audio → Audio Mixer**).
2. Pod **Master** dodajte dve skupini: **Music** in **SFX**.
3. Na vsakem AudioSource nastavite **Output** na ustrezno skupino.
4. Izberite skupino, v Inspectorju desni klik na **Volume** → **Expose ... to script**. V oknu mixerja (**Exposed Parameters**, desno zgoraj) ga preimenujte, na primer v `MusicVolume`.
5. V meni dodajte drsnik (**UI → Slider**) z **Min Value** 0.0001 in **Max Value** 1 ter ga povežite s skripto.

```csharp
using UnityEngine.Audio;

[SerializeField] AudioMixer mixer;

public void SetMusicVolume(float value) {   // drsnik od 0.0001 do 1
    mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20f);
}
```

> **Glasnost je v decibelih.** Mixer pričakuje vrednosti od približno -80 dB (tiho) do 0 dB (polna glasnost), zato vrednost drsnika pretvorimo z `Log10(value) * 20`. Minimum drsnika naj ostane 0.0001, ne 0, ker logaritem ničle ne obstaja.

**Dodatno branje:**

* [Audio Mixer (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/audio/mixer)
* [AudioMixer.SetFloat in izpostavljeni parametri](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/audio/audiomixer/setfloat)
* [Slider (uGUI)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Slider.html)

## Skaliranje UI (S4)

Na vsakem Canvasu nastavite **Canvas Scaler → UI Scale Mode** na **Scale With Screen Size** in referenčno ločljivost na npr. 1920 × 1080. Elemente zasidrajte v kot ali na sredino, kamor spadajo. Nato v Game pogledu s spustnim seznamom za razmerje preklopite med npr. 16:9 in 4:3 in preverite, da nič ne pade z zaslona.

**Dodatno branje:**

* [Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html)
* [Oblikovanje UI za več ločljivosti](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/HOWTO-UIMultiResolution.html)

## Sonde, animiran UI in vertex shader (B1, B2, B3)

### Light ali reflection sonde (B1)

Premikajoči se objekti iz lightmap ne dobijo svetlobe, zato so v pečeni sceni temni. **Light Probes** shranijo pečeno svetlobo v točkah v prostoru, premikajoči se objekti pa jo berejo iz njih. V URP je najhitreje z **Adaptive Probe Volume**, ki sonde postavi namesto vas. **Reflection Probe** zajame okolico, da sijoče površine (orožje, kovina, voda) odsevajo prostor namesto neba.

### Animirani prehodi UI (B2)

Panelu dodajte **CanvasGroup** in animirajte njegov alpha. Pazite na `Time.unscaledDeltaTime`: meni za pavzo se odpre ravno takrat, ko je `timeScale` nič, zato bi navaden `deltaTime` animacijo zamrznil.

```csharp
IEnumerator Fade(CanvasGroup group, float to) {
    float from = group.alpha, t = 0f;
    while (t < 0.3f) {
        t += Time.unscaledDeltaTime;
        group.alpha = Mathf.Lerp(from, to, t / 0.3f);
        yield return null;
    }
    group.alpha = to;
}
```

Šteje tudi Animator na panelu, če ima **Update Mode** nastavljen na **Unscaled Time**.

### Shader z vertex displacementom (B3)

V Shader Graphu ima **Master Stack** poleg dela Fragment tudi del **Vertex** z vhodom **Position**. Vzemite vozlišče **Position** (Object), prištejte **Normal Vector**, pomnožen s sinusom vozlišča **Time** in majhnim faktorjem, ter rezultat povežite na **Vertex → Position**. Objekt bo utripal ali valoval.

**Dodatno branje:**

* [Light Probes (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/direct-and-indirect-lighting/light-probes)
* [Adaptive Probe Volumes v URP](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/lighting/probevolumes)
* [Reflection Probes (Manual)](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/reflections/reflection-probes)
* [Master Stack (Vertex in Fragment)](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Master-Stack.html)
* [Vozlišče Position](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.3/manual/Position-Node.html)

## Demo

* Približno **2 minuti**: okoli 90 sekund igranja in eno vprašanje učitelja.
* Postavke predstavite **v vrstnem redu kriterijev** (M1 do B3), da jih lahko vsako preverimo v okviru časa.
* Začnite v glavnem meniju, zaženite igro in ustrelite tarčo. To v prvih 20 sekundah pokaže M1, M2, M3 in žanr. Okni Lighting in Audio Mixer imejte pripravljeni.
* V zadnjih minutah posnemite **60 do 90 sekund** posnetka zaslona in ga naložite skupaj s projektom.

## Oddaja

Oddaja je enaka kot prejšnjič:

1. **ZIP projekta** z imenom `Jam4_Priimek_Ime.zip`. Prej izbrišite `Library`, `Temp`, `Obj`, `Logs`, `Build` in `.vs`, obdržite `Assets`, `Packages` in `ProjectSettings`. Če je zip večji od 100 MB, ga naložite v svojo OneDrive podmapo in to zapišite v `submission.txt`.
2. **Demo video** (60 do 90 s, .mp4) in 3 do 5 posnetkov zaslona v svoji podmapi (`Priimek_Ime`) skupne OneDrive mape.
3. **Oddajni listek**: izpolnite ga, kliknite *Copy text*, rezultat prilepite v `submission.txt` in ga naložite skupaj z zipom.

Zip in `submission.txt` oddate na strani **Game Jam 4 Oddaja** v e-učilnici. Če e-učilnica ob koncu jama še vedno ne bo delovala, mi to povejte na vajah in vam bom povedal, kam naložiti.

---

*Game Jam 4 · prvoosebna streljanka (UI, zvok in vizualna dodelava) · 25 točk · FPS kontroler se ne ocenjuje · Starter Assets in brezplačni asseti so dovoljeni. Povezave kažejo na Unity 6.3 Manual in Scripting API ter dokumentacijo paketov uGUI in Shader Graph.*
