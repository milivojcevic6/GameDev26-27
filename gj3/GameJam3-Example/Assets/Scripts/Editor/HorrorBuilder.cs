using System.Linq;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// =====================================================================
//  HorrorBuilder  (editor helper - NOT part of the game)
// ---------------------------------------------------------------------
//  GameJam3 / 1. Build Enemy Assets : Enemy.controller, 2 EnemyData, Enemy prefab
//  GameJam3 / 2. Build Level        : the ward, player, enemies, lights
//
//  The NavMesh is NOT baked here on purpose: select "Level" and press
//  Bake on the NavMesh Surface yourself - that's the M1 lesson.
// =====================================================================
public static class HorrorBuilder
{
    private const string XBot = "Assets/Characters/X Bot@Idle.fbx";
    private const string WalkFbx = "Assets/Characters/Standard Walk.fbx";
    private const string RunFbx = "Assets/Characters/Running.fbx";
    private const string EnemyControllerPath = "Assets/Animations/Enemy.controller";
    private const string PlayerControllerPath = "Assets/Animations/Player.controller";
    private const string EnemyPrefabPath = "Assets/Prefabs/Enemy.prefab";
    private const string ScenePath = "Assets/Scenes/Ward.unity";
    private const int MudArea = 3;   // Project Settings -> Navigation -> Areas: "Mud", cost 5

    // ------------------------------------------------------------------ 1
    [MenuItem("GameJam3/1. Build Enemy Assets")]
    public static void BuildEnemyAssets()
    {
        Folder("Assets", "Animations"); Folder("Assets", "Enemies"); Folder("Assets", "Prefabs");

        // --- Animator: the Jam 2 blend tree again, but fed by agent.velocity (M2) ---
        AssetDatabase.DeleteAsset(EnemyControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(EnemyControllerPath);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(Clip(XBot, "Idle"), 0f);
        tree.AddChild(Clip(WalkFbx, "Walk"), 1.5f);
        tree.AddChild(Clip(RunFbx, "Run"), 5f);

        // --- two variants of ONE enemy (M3) ---
        Material stalkerMat = Mat("Stalker_Body", new Color(0.25f, 0.32f, 0.24f), new Color(0.02f, 0.05f, 0.02f));
        Material runnerMat = Mat("Runner_Body", new Color(0.6f, 0.07f, 0.05f), new Color(0.08f, 0f, 0f));

        Data("Stalker", d =>
        {
            d.displayName = "Stalker"; d.patrolSpeed = 1.0f; d.chaseSpeed = 3.0f;
            d.sightRange = 11f; d.fieldOfView = 120f; d.searchTime = 7f; d.bodyMaterial = stalkerMat;
        });
        Data("Runner", d =>
        {
            d.displayName = "Runner"; d.patrolSpeed = 1.8f; d.chaseSpeed = 5.0f;
            d.sightRange = 6f; d.fieldOfView = 90f; d.searchTime = 2.5f; d.bodyMaterial = runnerMat;
        });

        // --- the ONE enemy prefab ---
        var root = new GameObject("Enemy");
        var agent = root.AddComponent<NavMeshAgent>();
        agent.radius = 0.35f; agent.height = 1.8f;
        agent.angularSpeed = 360f; agent.acceleration = 12f;
        agent.stoppingDistance = 0.2f;

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(XBot));
        model.name = "Model";
        model.transform.SetParent(root.transform, false);
        Animator animator = model.GetComponent<Animator>();
        animator.runtimeAnimatorController = ctrl;
        animator.applyRootMotion = false;   // the AGENT moves the enemy, not the animation

        // A faint glow around the head: you see them coming in the dark. EnemyAI
        // also changes its colour with the AI state (white / red / yellow).
        Light eyes = new GameObject("Eye Glow").AddComponent<Light>();
        eyes.transform.SetParent(root.transform, false);
        eyes.transform.localPosition = new Vector3(0, 1.7f, 0.3f);
        eyes.type = LightType.Point; eyes.color = new Color(1f, 0.15f, 0.1f);
        eyes.intensity = 1.5f; eyes.range = 3f;

        var ai = root.AddComponent<EnemyAI>();
        SetRef(ai, "animator", animator);

        PrefabUtility.SaveAsPrefabAsset(root, EnemyPrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        Debug.Log("GameJam3: Enemy.controller, Stalker/Runner data and Enemy prefab created.");
    }

    private static void Data(string name, System.Action<EnemyData> fill)
    {
        string path = $"Assets/Enemies/{name}.asset";
        var d = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (d == null) { d = ScriptableObject.CreateInstance<EnemyData>(); AssetDatabase.CreateAsset(d, path); }
        fill(d);
        EditorUtility.SetDirty(d);
    }

    // ------------------------------------------------------------------ 2
    [MenuItem("GameJam3/2. Build Level")]
    public static void BuildLevel()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material floorMat = TilesPBR();
        Material wallMat = Mat("Wall", new Color(0.32f, 0.34f, 0.32f));
        Material mudMat = Mat("Mud", new Color(0.22f, 0.15f, 0.07f), smoothness: 0.85f);
        Material crateMat = Mat("Crate", new Color(0.35f, 0.27f, 0.18f));
        Material doorMat = Mat("Door_Metal", new Color(0.45f, 0.3f, 0.2f), metallic: 0.6f);
        Material keyMat = Mat("Key_Gold", new Color(1f, 0.8f, 0.2f), new Color(1f, 0.7f, 0.1f) * 1.5f);
        Material batteryMat = Mat("Battery", new Color(0.4f, 1f, 0.3f), new Color(0.2f, 0.8f, 0.1f));
        Material checkpointMat = Mat("Checkpoint", new Color(0.1f, 0.3f, 0.6f), new Color(0.1f, 0.4f, 1f) * 0.15f);
        Material playerMat = Mat("Player_Body", new Color(0.2f, 0.45f, 0.9f));

        // ================= the ward (everything the NavMesh is baked from) =================
        Transform level = new GameObject("Level (NavMesh Surface)").transform;
        var surface = level.gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;            // only what's under Level
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

        Box("Floor", level, new Vector3(0, -0.1f, 0), new Vector3(30, 0.2f, 30), floorMat);
        Box("ExitFloor", level, new Vector3(0, -0.1f, 16.5f), new Vector3(2, 0.2f, 3), floorMat);

        // outer walls (exit gap in the north wall at x = -1..1)
        WallX(level, -15, -15, 15, wallMat);
        WallZ(level, -15, -15, 15, wallMat);
        WallZ(level, 15, -15, 15, wallMat);
        WallX(level, 15, -15, -1, wallMat); WallX(level, 15, 1, 15, wallMat);
        // start room | hall   (one doorway in the middle)
        WallX(level, -6, -15, -1, wallMat); WallX(level, -6, 1, 15, wallMat);
        // hall | key room     (two doorways: west x=-11..-9, east x=9..11)
        WallX(level, 6, -15, -11, wallMat); WallX(level, 6, -9, 9, wallMat); WallX(level, 6, 11, 15, wallMat);

        // a bit of cover
        Box("Crate", level, new Vector3(6, 0.6f, -3.5f), Vector3.one * 1.2f, crateMat);
        Box("Crate", level, new Vector3(-7, 0.6f, 4), Vector3.one * 1.2f, crateMat);
        Box("Crate", level, new Vector3(3.5f, 0.6f, 11), Vector3.one * 1.2f, crateMat);
        Box("Crate", level, new Vector3(-3, 0.6f, 8.5f), Vector3.one * 1.2f, crateMat);

        // B2: the mud patch. Same floor for the eye, but a costly AREA for the agent.
        GameObject mud = Box("Mud (NavMesh area: Mud, cost 5)", level, new Vector3(0, 0.01f, 0), new Vector3(8, 0.02f, 5), mudMat);
        var mod = mud.AddComponent<NavMeshModifier>();
        mod.overrideArea = true;
        mod.area = MudArea;

        // ================= doors: NOT under Level, so they are not baked into the NavMesh =================
        Transform doors = new GameObject("Doors").transform;

        // ================= player (copied set-up from Jam 2) =================
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 0.05f, -12);
        var cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 0.9f, 0); cc.height = 1.8f; cc.radius = 0.3f;

        GameObject pModel = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(XBot));
        pModel.name = "XBot (model + Animator)";
        pModel.transform.SetParent(player.transform, false);
        foreach (var r in pModel.GetComponentsInChildren<SkinnedMeshRenderer>()) r.sharedMaterial = playerMat;
        Animator pAnim = pModel.GetComponent<Animator>();
        pAnim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(PlayerControllerPath);
        pAnim.applyRootMotion = false;

        PlayerController pc = player.AddComponent<PlayerController>();
        SetRef(pc, "animator", pAnim);

        Transform camTarget = new GameObject("CameraTarget").transform;
        camTarget.SetParent(player.transform, false);
        camTarget.localPosition = new Vector3(0, 1.2f, 0);

        // flashlight = spot light on the player (S4 + the scarce resource)
        Light spot = new GameObject("Flashlight (Spot Light)").AddComponent<Light>();
        spot.transform.SetParent(player.transform, false);
        spot.transform.localPosition = new Vector3(0, 1.3f, 0.35f);
        spot.transform.localRotation = Quaternion.Euler(20f, 0, 0);   // tilted down at the floor
        spot.type = LightType.Spot;
        spot.range = 18f; spot.spotAngle = 60f; spot.innerSpotAngle = 25f;
        spot.intensity = 25f; spot.color = new Color(1f, 0.95f, 0.85f);
        spot.shadows = LightShadows.Soft;
        Flashlight fl = player.AddComponent<Flashlight>();
        SetRef(fl, "player", pc);
        SetRef(fl, "spot", spot);

        // ================= doors =================
        // S3: side door the player closes with E. Carving obstacle.
        GameObject sideDoor = Box("Side Door (NavMesh Obstacle, Carve)", doors, new Vector3(10, 1.5f, 6), new Vector3(2, 3, 0.3f), doorMat);
        var obstacle = sideDoor.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.carving = true;
        var sd = sideDoor.AddComponent<SlidingDoor>();
        SetRef(sd, "player", pc);
        SetValue(sd, "openOffset", new Vector3(2.2f, 0, 0));

        // Exit door: locked until the key's event opens it (slides up).
        GameObject exitDoor = Box("Exit Door (locked)", doors, new Vector3(0, 1.5f, 15), new Vector3(2, 3, 0.4f), doorMat);
        var exitObstacle = exitDoor.AddComponent<NavMeshObstacle>();
        exitObstacle.shape = NavMeshObstacleShape.Box;
        exitObstacle.carving = true;
        var ed = exitDoor.AddComponent<SlidingDoor>();
        SetValue(ed, "openOffset", new Vector3(0, 3.2f, 0));
        SetBool(ed, "startOpen", false);

        GameObject exitZone = new GameObject("ExitZone");
        exitZone.transform.position = new Vector3(0, 1, 16.3f);
        var ez = exitZone.AddComponent<BoxCollider>(); ez.isTrigger = true; ez.size = new Vector3(2, 2, 1.5f);
        exitZone.AddComponent<ExitZone>();

        // ================= key + its event listeners (S1) =================
        Light alarm = PointLight("Alarm Light (red)", new Vector3(0, 2.7f, 11), new Color(1f, 0.1f, 0.05f), 0f, 18f);
        AlarmLight alarmScript = alarm.gameObject.AddComponent<AlarmLight>();

        GameObject key = Box("Key", null, new Vector3(-12.5f, 1f, 12.5f), new Vector3(0.5f, 0.15f, 0.25f), keyMat);
        key.GetComponent<BoxCollider>().isTrigger = true;
        key.GetComponent<BoxCollider>().size = new Vector3(3, 6, 6);   // easy to grab
        PointLight("Key Glow", key.transform.position + Vector3.up * 0.5f, new Color(1f, 0.8f, 0.3f), 1.5f, 3f).transform.SetParent(key.transform, true);
        KeyPickup kp = key.AddComponent<KeyPickup>();
        UnityEventTools.AddVoidPersistentListener(kp.onPickedUp, ed.Open);
        UnityEventTools.AddVoidPersistentListener(kp.onPickedUp, alarmScript.TurnOn);
        // (the third listener, the Stalker, is added below once the enemies exist)

        // ================= checkpoints (S2) + batteries =================
        Checkpoint("Checkpoint A (start room)", new Vector3(0, 0, -8.5f), checkpointMat);
        Checkpoint("Checkpoint B (hall)", new Vector3(-12.5f, 0, 4f), checkpointMat);
        Battery(new Vector3(13, 0.25f, -12.5f), batteryMat);
        Battery(new Vector3(13, 0.25f, 4f), batteryMat);

        // ================= enemies: two instances of ONE prefab (M3) =================
        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        EnemyAI stalker = Enemy(enemyPrefab, "Enemy - Stalker", "Stalker", new Vector3(-11, 0, 0), player.transform,
            new[] { new Vector3(-11, 0, 0), new Vector3(11, 0, 0) });          // straight line... across the mud? (B2)
        Enemy(enemyPrefab, "Enemy - Runner", "Runner", new Vector3(-6, 0, 9.5f), player.transform,
            new[] { new Vector3(-6, 0, 9.5f), new Vector3(7, 0, 9.5f), new Vector3(7, 0, 13), new Vector3(-6, 0, 13) });

        // Listener 3 of the key's event: the Stalker hears the alarm and comes to look.
        UnityEventTools.AddVoidPersistentListener(kp.onPickedUp, stalker.HearAlarm);

        // ================= camera (Cinemachine, from Jam 2) =================
        Camera mainCam = Camera.main;
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = Color.black;
        mainCam.gameObject.AddComponent<CinemachineBrain>();
        var cm = new GameObject("CM Follow Camera").AddComponent<CinemachineCamera>();
        cm.Follow = camTarget; cm.LookAt = camTarget;
        cm.transform.position = new Vector3(0, 10, -17);
        var follow = cm.gameObject.AddComponent<CinemachineFollow>();
        follow.FollowOffset = new Vector3(0, 15f, -6.5f);   // high and steep: walls hide less, you see who is coming
        follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        follow.TrackerSettings.PositionDamping = new Vector3(0.5f, 0.5f, 0.5f);
        cm.gameObject.AddComponent<CinemachineRotationComposer>().Damping = new Vector2(0.3f, 0.3f);

        // ================= mood lighting (S4) =================
        // Careful: by now the scene has MANY lights (flashlight, lamps...). The first
        // version used FindFirstObjectByType<Light>() and dimmed the FLASHLIGHT instead.
        Light moon = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
        moon.name = "Moonlight (dim)";
        moon.transform.rotation = Quaternion.Euler(60f, 30f, 0f);
        moon.color = new Color(0.45f, 0.55f, 0.85f);
        moon.intensity = 0.12f;
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.035f, 0.04f, 0.055f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.02f, 0.02f, 0.03f);
        RenderSettings.fogDensity = 0.035f;

        PointLight("Lamp - start room", new Vector3(0, 2.7f, -11), new Color(1f, 0.75f, 0.5f), 1.2f, 7f, true);
        PointLight("Lamp - hall", new Vector3(-10, 2.7f, 0), new Color(1f, 0.75f, 0.5f), 1.5f, 9f, true);
        PointLight("Lamp - key room", new Vector3(9, 2.7f, 12), new Color(0.6f, 0.8f, 1f), 1.2f, 7f, true);

        var volume = new GameObject("Global Volume (vignette, bloom)").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = HorrorProfile();

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("GameJam3: level built. Now select 'Level (NavMesh Surface)' and press Bake!");
    }

    // ----------------------------------------------------------------- pieces

    private static EnemyAI Enemy(GameObject prefab, string name, string dataName, Vector3 pos, Transform player, Vector3[] points)
    {
        var e = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        e.name = name;
        e.transform.position = pos;

        Transform route = new GameObject(name + " patrol route").transform;
        var pts = points.Select((p, i) =>
        {
            var t = new GameObject("Point " + (i + 1)).transform;
            t.SetParent(route); t.position = p;
            return t;
        }).ToArray();

        // These are prefab OVERRIDES: same prefab, different data asset.
        var so = new SerializedObject(e.GetComponent<EnemyAI>());
        so.FindProperty("data").objectReferenceValue = AssetDatabase.LoadAssetAtPath<EnemyData>($"Assets/Enemies/{dataName}.asset");
        so.FindProperty("player").objectReferenceValue = player;
        var arr = so.FindProperty("patrolPoints");
        arr.arraySize = pts.Length;
        for (int i = 0; i < pts.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = pts[i];
        so.ApplyModifiedPropertiesWithoutUndo();
        return e.GetComponent<EnemyAI>();
    }

    private static void Checkpoint(string name, Vector3 pos, Material mat)
    {
        GameObject cp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cp.name = name;
        cp.transform.position = pos + Vector3.up * 0.03f;
        cp.transform.localScale = new Vector3(1.8f, 0.03f, 1.8f);
        cp.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(cp.GetComponent<Collider>());
        var trigger = cp.AddComponent<BoxCollider>();      // tall trigger, the visual is flat
        trigger.isTrigger = true;
        trigger.size = new Vector3(1f, 60f, 1f);
        Light glow = PointLight("Glow", pos + Vector3.up * 0.6f, new Color(0.3f, 0.6f, 1f), 1f, 3f);
        glow.transform.SetParent(cp.transform, true);
        SetRef(cp.AddComponent<global::Checkpoint>(), "glow", glow);
    }

    private static void Battery(Vector3 pos, Material mat)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        b.name = "Battery";
        b.transform.position = pos;
        b.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        b.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(b.GetComponent<Collider>());
        var c = b.AddComponent<SphereCollider>(); c.isTrigger = true; c.radius = 4f;
        b.AddComponent<BatteryPickup>();
    }

    // Only the room lamps cast shadows: every shadowed point light costs 6 shadow maps.
    private static Light PointLight(string name, Vector3 pos, Color color, float intensity, float range, bool shadows = false)
    {
        var l = new GameObject(name).AddComponent<Light>();
        l.type = LightType.Point;
        l.transform.position = pos;
        l.color = color; l.intensity = intensity; l.range = range;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return l;
    }

    private static void WallX(Transform parent, float z, float x0, float x1, Material m)
        => Box("Wall", parent, new Vector3((x0 + x1) / 2f, 1.5f, z), new Vector3(Mathf.Abs(x1 - x0) + 0.4f, 3f, 0.4f), m);

    private static void WallZ(Transform parent, float x, float z0, float z1, Material m)
        => Box("Wall", parent, new Vector3(x, 1.5f, (z0 + z1) / 2f), new Vector3(0.4f, 3f, Mathf.Abs(z1 - z0) + 0.4f), m);

    private static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = center;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    // ----------------------------------------------------------------- assets

    private static Material TilesPBR()
    {
        const string normal = "Assets/Textures/Tiles_Normal.png";
        var ti = (TextureImporter)AssetImporter.GetAtPath(normal);
        if (ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
        Material m = Mat("Floor_Tiles_PBR", new Color(0.55f, 0.55f, 0.52f), smoothness: 0.35f);   // darker tint = dirtier
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tiles_Albedo.png"));
        m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normal));
        m.SetTextureScale("_BaseMap", new Vector2(8, 8));
        m.EnableKeyword("_NORMALMAP");
        return m;
    }

    private static Material Mat(string name, Color color, Color? emission = null, float smoothness = 0.2f, float metallic = 0f)
    {
        Folder("Assets", "Materials");
        string path = $"Assets/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Metallic", metallic);
        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    private static VolumeProfile HorrorProfile()
    {
        const string path = "Assets/Settings/HorrorVolume.asset";
        AssetDatabase.DeleteAsset(path);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        var vignette = profile.Add<Vignette>(true);
        vignette.intensity.Override(0.45f);
        vignette.smoothness.Override(0.5f);
        var bloom = profile.Add<Bloom>(true);
        bloom.intensity.Override(1.2f);
        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);
        foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    private static AnimationClip Clip(string fbx, string name)
        => AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().First(c => c.name == name);

    private static void Folder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{name}")) AssetDatabase.CreateFolder(parent, name);
    }

    private static void SetRef(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetValue(Object target, string field, Vector3 value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).vector3Value = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetBool(Object target, string field, bool value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).boolValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
