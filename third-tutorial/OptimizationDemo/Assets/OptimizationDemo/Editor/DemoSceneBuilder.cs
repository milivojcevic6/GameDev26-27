using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds the Tutorial 3 demo scene: 36 rooms full of crates, statues, pebbles and lights.
// The scene is generated on first open (and with Tools > Optimization Demo > Rebuild Demo Scene),
// so the repo stays small. The generated files are git-ignored.
[InitializeOnLoad]
public static class DemoSceneBuilder
{
    const string ScenePath = "Assets/Scenes/OptimizationDemo.unity";
    const string GenRoot = "Assets/OptimizationDemo/Generated";

    const int Rooms = 6;          // 6 x 6 rooms
    const float RoomSize = 20f;
    const float WallHeight = 6f;
    const float Door = 4f;
    const int CratesPerRoom = 40;
    const int PebblesPerRoom = 10;

    static DemoSceneBuilder()
    {
        if (Application.isBatchMode) return;
        EditorApplication.delayCall += AutoBuild;
    }

    static void AutoBuild()
    {
        if (SessionState.GetBool("OptimizationDemo.Checked", false)) return;
        SessionState.SetBool("OptimizationDemo.Checked", true);
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath)) return;

        Debug.Log("Optimization Demo: building the demo scene for the first time (this takes a moment).");
        Build();
    }

    [MenuItem("Tools/Optimization Demo/Rebuild Demo Scene")]
    public static void BuildFromMenu()
    {
        if (!EditorUtility.DisplayDialog("Rebuild demo scene",
                "This deletes the generated scene, meshes, textures and materials and builds them again. Your fixes in the scene will be lost.",
                "Rebuild", "Cancel"))
            return;
        Build();
    }

    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        try
        {
            Random.InitState(42);

            EditorUtility.DisplayProgressBar("Optimization Demo", "Preparing folders", 0.05f);
            if (AssetDatabase.IsValidFolder(GenRoot)) AssetDatabase.DeleteAsset(GenRoot);
            EnsureFolder("Assets/OptimizationDemo");
            EnsureFolder(GenRoot);
            EnsureFolder(GenRoot + "/Textures");
            EnsureFolder(GenRoot + "/Meshes");
            EnsureFolder(GenRoot + "/Materials");
            EnsureFolder("Assets/Scenes");

            EditorUtility.DisplayProgressBar("Optimization Demo", "Generating a large texture", 0.15f);
            Texture2D bigTexture = CreateBigTexture(GenRoot + "/Textures/PebbleNoise_4096.png");

            EditorUtility.DisplayProgressBar("Optimization Demo", "Generating statue meshes", 0.35f);
            Mesh statueHigh = SaveMesh(MakeBlob(180), GenRoot + "/Meshes/Statue_LOD0.asset");
            SaveMesh(MakeBlob(48), GenRoot + "/Meshes/Statue_LOD1.asset");
            SaveMesh(MakeBlob(12), GenRoot + "/Meshes/Statue_LOD2.asset");

            EditorUtility.DisplayProgressBar("Optimization Demo", "Creating materials", 0.45f);
            Material floorMat = MakeMaterial("Floor", new Color(0.35f, 0.36f, 0.38f), null);
            Material wallMat = MakeMaterial("Wall", new Color(0.62f, 0.6f, 0.56f), null);
            Material crateMat = MakeMaterial("Crate", new Color(0.72f, 0.5f, 0.3f), null);
            Material statueMat = MakeMaterial("Statue", new Color(0.8f, 0.8f, 0.85f), null);
            Material pebbleMat = MakeMaterial("Pebble", Color.white, bigTexture);

            EditorUtility.DisplayProgressBar("Optimization Demo", "Building the level", 0.55f);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject level = new GameObject("Level");
            GameObject floors = Child(level, "Floors");
            GameObject walls = Child(level, "Walls");
            GameObject props = new GameObject("Props");
            GameObject crates = Child(props, "Crates");
            GameObject statues = Child(props, "Statues");
            GameObject pebbles = Child(props, "Pebbles");
            GameObject lights = new GameObject("Lights");

            BuildWalls(walls, wallMat);

            for (int rx = 0; rx < Rooms; rx++)
            {
                for (int rz = 0; rz < Rooms; rz++)
                {
                    Vector3 c = RoomCenter(rx, rz);

                    Box(floors, "Floor_" + rx + "_" + rz, c + new Vector3(0f, -0.1f, 0f), new Vector3(RoomSize, 0.2f, RoomSize), floorMat);

                    for (int i = 0; i < CratesPerRoom; i++)
                    {
                        Vector3 p = c + RandomSpot();
                        float s = Random.Range(0.6f, 1.1f);
                        GameObject crate = Box(crates, "Crate_" + rx + "_" + rz + "_" + i, p + new Vector3(0f, s * 0.5f, 0f), Vector3.one * s, crateMat);
                        crate.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                        Spinner spinner = crate.AddComponent<Spinner>();
                        spinner.speed = Random.Range(10f, 60f);
                    }

                    for (int i = 0; i < PebblesPerRoom; i++)
                    {
                        Vector3 p = c + RandomSpot();
                        float s = Random.Range(0.15f, 0.3f);
                        Box(pebbles, "Pebble_" + rx + "_" + rz + "_" + i, p + new Vector3(0f, s * 0.5f, 0f), Vector3.one * s, pebbleMat);
                    }

                    int n = 0;
                    foreach (Vector2 corner in new[] { new Vector2(-6f, -6f), new Vector2(6f, -6f), new Vector2(-6f, 6f), new Vector2(6f, 6f) })
                    {
                        GameObject statue = new GameObject("Statue_" + rx + "_" + rz + "_" + n++);
                        statue.transform.SetParent(statues.transform);
                        statue.transform.position = c + new Vector3(corner.x, 1.3f, corner.y);
                        statue.transform.localScale = Vector3.one * 1.2f;
                        statue.AddComponent<MeshFilter>().sharedMesh = statueHigh;
                        statue.AddComponent<MeshRenderer>().sharedMaterial = statueMat;
                    }

                    GameObject lampGo = new GameObject("RoomLight_" + rx + "_" + rz);
                    lampGo.transform.SetParent(lights.transform);
                    lampGo.transform.position = c + new Vector3(0f, 5f, 0f);
                    Light lamp = lampGo.AddComponent<Light>();
                    lamp.type = LightType.Point;
                    lamp.range = 14f;
                    lamp.intensity = 6f;
                    lamp.color = new Color(1f, 0.9f, 0.75f);
                    lamp.shadows = LightShadows.Soft;
                    lamp.lightmapBakeType = LightmapBakeType.Realtime;
                }
            }

            GameObject sunGo = new GameObject("Directional Light");
            sunGo.transform.SetParent(lights.transform);
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            sun.lightmapBakeType = LightmapBakeType.Realtime;

            EditorUtility.DisplayProgressBar("Optimization Demo", "Camera and HUD", 0.85f);
            List<Vector3> tour = new List<Vector3>();
            for (int rz = 0; rz < Rooms; rz++)
            {
                for (int k = 0; k < Rooms; k++)
                {
                    int rx = rz % 2 == 0 ? k : Rooms - 1 - k;
                    tour.Add(RoomCenter(rx, rz) + new Vector3(0f, 1.8f, 0f));
                }
            }
            for (int i = tour.Count - 2; i > 0; i--) tour.Add(tour[i]);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = tour[0];
            camGo.transform.rotation = Quaternion.LookRotation(Vector3.right);
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 500f;
            camGo.AddComponent<AudioListener>();
            FlyCamera fly = camGo.AddComponent<FlyCamera>();
            fly.tour = tour.ToArray();

            new GameObject("Stats").AddComponent<StatsHud>();

            EditorUtility.DisplayProgressBar("Optimization Demo", "Saving", 0.95f);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            Debug.Log("Optimization Demo: scene ready at " + ScenePath + ". Press Play and open Window > Analysis > Profiler.");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    // ---------- level helpers ----------

    static Vector3 RoomCenter(int rx, int rz)
    {
        return new Vector3(rx * RoomSize, 0f, rz * RoomSize);
    }

    // A random spot inside a room, away from the camera corridors and the statues.
    static Vector3 RandomSpot()
    {
        for (int tries = 0; tries < 50; tries++)
        {
            float x = Random.Range(-8.5f, 8.5f);
            float z = Random.Range(-8.5f, 8.5f);
            if (Mathf.Abs(x) < 2.5f || Mathf.Abs(z) < 2.5f) continue;
            if (Mathf.Abs(Mathf.Abs(x) - 6f) < 1.5f && Mathf.Abs(Mathf.Abs(z) - 6f) < 1.5f) continue;
            return new Vector3(x, 0f, z);
        }
        return new Vector3(4f, 0f, 4f);
    }

    static void BuildWalls(GameObject parent, Material mat)
    {
        float half = RoomSize * 0.5f;
        float pieceLen = (RoomSize - Door) * 0.5f;
        float pieceOffset = Door * 0.5f + pieceLen * 0.5f;
        int id = 0;

        // Walls running along X (at the edges between rows of rooms)
        for (int line = 0; line <= Rooms; line++)
        {
            float z = line * RoomSize - half;
            bool outer = line == 0 || line == Rooms;
            for (int rx = 0; rx < Rooms; rx++)
            {
                float cx = rx * RoomSize;
                if (outer)
                    Box(parent, "Wall_" + id++, new Vector3(cx, WallHeight * 0.5f, z), new Vector3(RoomSize, WallHeight, 0.4f), mat);
                else
                {
                    Box(parent, "Wall_" + id++, new Vector3(cx - pieceOffset, WallHeight * 0.5f, z), new Vector3(pieceLen, WallHeight, 0.4f), mat);
                    Box(parent, "Wall_" + id++, new Vector3(cx + pieceOffset, WallHeight * 0.5f, z), new Vector3(pieceLen, WallHeight, 0.4f), mat);
                }
            }
        }

        // Walls running along Z (at the edges between columns of rooms)
        for (int line = 0; line <= Rooms; line++)
        {
            float x = line * RoomSize - half;
            bool outer = line == 0 || line == Rooms;
            for (int rz = 0; rz < Rooms; rz++)
            {
                float cz = rz * RoomSize;
                if (outer)
                    Box(parent, "Wall_" + id++, new Vector3(x, WallHeight * 0.5f, cz), new Vector3(0.4f, WallHeight, RoomSize), mat);
                else
                {
                    Box(parent, "Wall_" + id++, new Vector3(x, WallHeight * 0.5f, cz - pieceOffset), new Vector3(0.4f, WallHeight, pieceLen), mat);
                    Box(parent, "Wall_" + id++, new Vector3(x, WallHeight * 0.5f, cz + pieceOffset), new Vector3(0.4f, WallHeight, pieceLen), mat);
                }
            }
        }
    }

    static GameObject Child(GameObject parent, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        return go;
    }

    static GameObject Box(GameObject parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent.transform);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    // ---------- assets ----------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string leaf = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    static Material MakeMaterial(string name, Color color, Texture2D tex)
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null)
        {
            Debug.LogWarning("Optimization Demo: URP Lit shader not found, using the default shader.");
            lit = Shader.Find("Standard");
        }
        Material mat = new Material(lit);
        mat.name = name;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        if (tex != null)
        {
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            mat.mainTexture = tex;
        }
        AssetDatabase.CreateAsset(mat, GenRoot + "/Materials/" + name + ".mat");
        return mat;
    }

    static Texture2D CreateBigTexture(string path)
    {
        const int size = 4096;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.004f, y * 0.004f) * 0.7f + Mathf.PerlinNoise(x * 0.02f, y * 0.02f) * 0.3f;
                byte v = (byte)(90 + n * 140f);
                pixels[y * size + x] = new Color32(v, (byte)(v * 0.95f), (byte)(v * 0.85f), 255);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply(false);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.maxTextureSize = 4096;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Mesh SaveMesh(Mesh mesh, string path)
    {
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    // A bumpy sphere. seg = number of rings and segments; 180 gives about 65,000 triangles.
    static Mesh MakeBlob(int seg)
    {
        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> tris = new List<int>();

        for (int y = 0; y <= seg; y++)
        {
            float v = (float)y / seg;
            float theta = v * Mathf.PI;
            for (int x = 0; x <= seg; x++)
            {
                float u = (float)x / seg;
                float phi = u * Mathf.PI * 2f;
                Vector3 n = new Vector3(Mathf.Sin(theta) * Mathf.Cos(phi), Mathf.Cos(theta), Mathf.Sin(theta) * Mathf.Sin(phi));
                float r = 1f + 0.12f * Mathf.Sin(phi * 5f) * Mathf.Sin(theta * 4f);
                verts.Add(n * r);
                uvs.Add(new Vector2(u, v));
            }
        }

        for (int y = 0; y < seg; y++)
        {
            for (int x = 0; x < seg; x++)
            {
                int i = y * (seg + 1) + x;
                AddTri(verts, tris, i, i + seg + 1, i + 1);
                AddTri(verts, tris, i + 1, i + seg + 1, i + seg + 2);
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Statue_" + seg;
        mesh.indexFormat = verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // Adds a triangle facing outwards (Unity draws the side where the vertices go clockwise).
    static void AddTri(List<Vector3> v, List<int> tris, int a, int b, int c)
    {
        Vector3 normal = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
        Vector3 centre = v[a] + v[b] + v[c];
        if (Vector3.Dot(normal, centre) < 0f)
        {
            int t = b; b = c; c = t;
        }
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
    }
}
