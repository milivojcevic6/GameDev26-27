using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Tutorial 3 worked solution: applies the scene-side fixes in bulk.
// Each menu item is one fix, so you can measure between them.
// The two script fixes (1 and 2) are file changes, not menu items.
public static class ApplyFixes
{
    const string Menu = "Tools/Optimization Demo/Solution/";
    const string GenMeshes = "Assets/OptimizationDemo/Generated/Meshes/";

    // ---------- Fix 3: URP asset ----------
    [MenuItem(Menu + "Fix 3 - SRP Batcher on, shadow distance 40")]
    public static void Fix3_UrpAsset()
    {
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
            "Assets/Settings/PC_RPAsset.asset");
        if (asset == null) { Debug.LogError("PC_RPAsset not found"); return; }

        var so = new SerializedObject(asset);
        so.FindProperty("m_UseSRPBatcher").boolValue = true;
        so.FindProperty("m_ShadowDistance").floatValue = 40f;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        Debug.Log("Fix 3: SRP Batcher on, shadow distance 300 -> 40.");
    }

    // ---------- Fix 4: static flags ----------
    [MenuItem(Menu + "Fix 4 - Mark level and statues Static")]
    public static void Fix4_Static()
    {
        var flags = StaticEditorFlags.ContributeGI
                  | StaticEditorFlags.OccluderStatic
                  | StaticEditorFlags.OccludeeStatic
                  | StaticEditorFlags.BatchingStatic
                  | StaticEditorFlags.ReflectionProbeStatic;

        int n = 0;
        foreach (string path in new[] { "Level/Floors", "Level/Walls", "Props/Statues" })
        {
            GameObject root = GameObject.Find(path);
            if (root == null) { Debug.LogWarning("Not found: " + path); continue; }
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
                n++;
            }
        }
        MarkSceneDirty();
        Debug.Log("Fix 4: marked " + n + " objects Static (batching, GI, occluder, occludee).");
    }

    // ---------- Fix 5: LOD groups on the statues ----------
    [MenuItem(Menu + "Fix 5 - Add LOD Groups to statues")]
    public static void Fix5_Lods()
    {
        Mesh lod1 = AssetDatabase.LoadAssetAtPath<Mesh>(GenMeshes + "Statue_LOD1.asset");
        Mesh lod2 = AssetDatabase.LoadAssetAtPath<Mesh>(GenMeshes + "Statue_LOD2.asset");
        if (lod1 == null || lod2 == null)
        {
            Debug.LogError("Statue_LOD1/LOD2 not found. Run Tools > Optimization Demo > Rebuild Demo Scene first.");
            return;
        }

        GameObject statues = GameObject.Find("Props/Statues");
        if (statues == null) { Debug.LogError("Props/Statues not found"); return; }

        int n = 0;
        foreach (Transform statue in statues.transform)
        {
            if (statue.GetComponent<LODGroup>() != null) continue;

            var rend0 = statue.GetComponent<MeshRenderer>();
            if (rend0 == null) continue;
            Material mat = rend0.sharedMaterial;

            Renderer r1 = MakeLodChild(statue, "LOD1", lod1, mat);
            Renderer r2 = MakeLodChild(statue, "LOD2", lod2, mat);

            var group = statue.gameObject.AddComponent<LODGroup>();
            group.SetLODs(new[]
            {
                new LOD(0.50f, new[] { (Renderer)rend0 }),
                new LOD(0.15f, new[] { r1 }),
                new LOD(0.03f, new[] { r2 }),   // below 0.03 the statue is culled
            });
            group.RecalculateBounds();
            n++;
        }
        MarkSceneDirty();
        Debug.Log("Fix 5: added LOD Groups to " + n + " statues (LOD0 180 seg, LOD1 48, LOD2 12, then culled).");
    }

    static Renderer MakeLodChild(Transform parent, string name, Mesh mesh, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        GameObjectUtility.SetStaticEditorFlags(go,
            GameObjectUtility.GetStaticEditorFlags(parent.gameObject));
        return r;
    }

    // ---------- Fix 6: occlusion culling bake ----------
    [MenuItem(Menu + "Fix 6 - Bake occlusion culling")]
    public static void Fix6_Occlusion()
    {
        StaticOcclusionCulling.smallestOccluder = 2f;
        StaticOcclusionCulling.smallestHole = 0.5f;
        StaticOcclusionCulling.backfaceThreshold = 100f;
        Debug.Log("Fix 6: baking occlusion culling, this takes a while...");
        StaticOcclusionCulling.Compute();
        Debug.Log("Fix 6: occlusion bake done.");
    }

    // ---------- Fix 7: pebble texture import settings ----------
    [MenuItem(Menu + "Fix 7 - Pebble texture 256, compressed, mipmaps")]
    public static void Fix7_Texture()
    {
        const string path = "Assets/OptimizationDemo/Generated/Textures/PebbleNoise_4096.png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { Debug.LogError("PebbleNoise_4096 not found at " + path); return; }

        importer.maxTextureSize = 256;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.mipmapEnabled = true;
        importer.isReadable = false;
        importer.SaveAndReimport();
        Debug.Log("Fix 7: pebble texture 4096 uncompressed R/W -> 256 compressed, mipmaps on, R/W off.");
    }

    // ---------- Fix 8: room lights ----------
    [MenuItem(Menu + "Fix 8a - Turn shadows off on room lights (quick)")]
    public static void Fix8a_LightShadowsOff()
    {
        int n = 0;
        foreach (Light l in LightsInScene())
        {
            if (l.type != LightType.Point) continue;
            l.shadows = LightShadows.None;
            n++;
        }
        MarkSceneDirty();
        Debug.Log("Fix 8a: shadows off on " + n + " point lights.");
    }

    [MenuItem(Menu + "Fix 8b - Set room lights to Baked (proper)")]
    public static void Fix8b_LightsBaked()
    {
        int n = 0;
        foreach (Light l in LightsInScene())
        {
            if (l.type != LightType.Point) continue;
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
            n++;
        }
        Lightmapping.lightingSettings.lightmapResolution = 10f;
        Lightmapping.lightingSettings.lightmapMaxSize = 1024;
        MarkSceneDirty();
        Debug.Log("Fix 8b: " + n + " point lights set to Baked. Now run Window > Rendering > Lighting > Generate Lighting.");
    }

    static Light[] LightsInScene()
    {
        GameObject root = GameObject.Find("Lights");
        return root != null
            ? root.GetComponentsInChildren<Light>(true)
            : Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
    }

    static void MarkSceneDirty()
    {
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }
}
