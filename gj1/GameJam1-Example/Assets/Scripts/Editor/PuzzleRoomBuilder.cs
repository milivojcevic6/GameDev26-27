using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// =====================================================================
//  PuzzleRoomBuilder  (editor helper - NOT part of the game)
// ---------------------------------------------------------------------
//  Placing 20 cubes by hand is boring and teaches nothing, so this menu
//  item ( GameJam1 > Build Puzzle Room ) does the grey-boxing for us:
//  floor, walls, plates, blocks, players, camera and the manager.
//
//  The INTERESTING parts are left for you to do by hand in the editor:
//    - layers + collision matrix        (M4)
//    - the PBR material                 (S1)
//    - prefab + prefab variant          (B1)
//    - Hinge / Spring / Fixed joints    (S2, S3, B2)
//
//  Because it lives in a folder called "Editor", Unity never includes
//  it in a build.
// =====================================================================
public static class PuzzleRoomBuilder
{
    private const string ScenePath = "Assets/Scenes/PuzzleRoom.unity";
    private const string MaterialFolder = "Assets/Materials";

    [MenuItem("GameJam1/Build Puzzle Room")]
    public static void Build()
    {
        // The layers must exist first (we add them in Project Settings > Tags and Layers).
        int playerLayer = LayerMask.NameToLayer("Player");
        int pushableLayer = LayerMask.NameToLayer("Pushable");
        int decorationLayer = LayerMask.NameToLayer("Decoration");
        bool hasPushableTag = System.Array.IndexOf(UnityEditorInternal.InternalEditorUtility.tags, "Pushable") >= 0;
        if (playerLayer < 0 || pushableLayer < 0 || decorationLayer < 0 || !hasPushableTag)
        {
            EditorUtility.DisplayDialog("Missing layers / tag",
                "Create the layers Player, Pushable and Decoration and the tag Pushable first\n(Project Settings > Tags and Layers).", "OK");
            return;
        }

        // Fresh scene with a camera + directional light.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- colours ----------
        Material floorMat = Mat("Floor", new Color(0.55f, 0.55f, 0.58f));
        Material wallMat  = Mat("Wall",  new Color(0.80f, 0.78f, 0.72f));
        Material woodMat  = Mat("Wood",  new Color(0.55f, 0.35f, 0.18f));
        Material plateMat = Mat("Plate", new Color(0.60f, 0.15f, 0.15f));
        Material blueMat  = Mat("PlayerRigidbody", new Color(0.20f, 0.45f, 0.95f));
        Material orangeMat= Mat("PlayerCC", new Color(1.00f, 0.55f, 0.10f));
        Material greenMat = Mat("Bush",  new Color(0.25f, 0.60f, 0.25f));
        Material goldMat  = Mat("Gold",  new Color(1.00f, 0.80f, 0.20f));
        Material blockMat = Mat("BlockGrey", new Color(0.70f, 0.70f, 0.70f));

        Transform level = new GameObject("Level").transform;

        // ---------- main room 20 x 20 ----------
        Box("Floor",      level, new Vector3(0, -0.5f, 0),      new Vector3(20, 1, 20), floorMat);
        Box("Wall_South", level, new Vector3(0, 1.5f, -10.5f),  new Vector3(22, 3, 1),  wallMat);
        Box("Wall_East",  level, new Vector3(10.5f, 1.5f, 0),   new Vector3(1, 3, 22),  wallMat);
        Box("Wall_West",  level, new Vector3(-10.5f, 1.5f, 0),  new Vector3(1, 3, 22),  wallMat);
        // north wall has a 3 m hole in the middle for the gate
        Box("Wall_North_L", level, new Vector3(-6.25f, 1.5f, 10.5f), new Vector3(9.5f, 3, 1), wallMat);
        Box("Wall_North_R", level, new Vector3( 6.25f, 1.5f, 10.5f), new Vector3(9.5f, 3, 1), wallMat);

        // ---------- goal area behind the gate ----------
        Box("Goal_Floor",  level, new Vector3(0, -0.5f, 14.5f), new Vector3(6, 1, 7), floorMat);
        Box("Goal_Wall_W", level, new Vector3(-3.5f, 1.5f, 14.5f), new Vector3(1, 3, 7), wallMat);
        Box("Goal_Wall_E", level, new Vector3( 3.5f, 1.5f, 14.5f), new Vector3(1, 3, 7), wallMat);
        Box("Goal_Wall_N", level, new Vector3(0, 1.5f, 18.5f),   new Vector3(8, 3, 1), wallMat);

        // ---------- alcove (south-east corner) where the heavy block waits ----------
        // 5 m deep: room for the plank to fall flat AND for the player to walk behind the heavy block
        Box("Alcove_Wall", level, new Vector3(7.5f, 1.5f, -5.5f), new Vector3(5, 3, 1), wallMat);

        // ---------- the gate (HingeJoint added by hand) ----------
        GameObject gate = Box("Gate", null, new Vector3(0, 1.5f, 10.5f), new Vector3(2.9f, 3, 0.3f), woodMat);
        gate.AddComponent<Rigidbody>().mass = 5f;

        // ---------- breakable plank closing the alcove (FixedJoint added by hand) ----------
        // Slightly smaller than the opening: if it touches the floor/walls the physics
        // engine pushes them apart on frame 1 and the joint snaps before you even play!
        GameObject plank = Box("BreakablePlank", null, new Vector3(4.8f, 1.02f, -8f), new Vector3(0.3f, 2f, 3.9f), woodMat);
        plank.AddComponent<Rigidbody>().mass = 2f;
        plank.AddComponent<BreakablePlank>();

        // ---------- bouncy platform (SpringJoint added by hand) ----------
        GameObject pad = Box("SpringPlatform", null, new Vector3(-7f, 0.8f, -7f), new Vector3(2f, 0.3f, 2f), greenMat);
        Rigidbody padRb = pad.AddComponent<Rigidbody>();
        padRb.constraints = RigidbodyConstraints.FreezeRotation |
                            RigidbodyConstraints.FreezePositionX |
                            RigidbodyConstraints.FreezePositionZ;   // only bob up and down

        // ---------- pressure plates ----------
        PressurePlate plateA = Plate("Plate_A", new Vector3(-5f, 0.05f, 4f), plateMat);
        PressurePlate plateB = Plate("Plate_B", new Vector3( 5f, 0.05f, 4f), plateMat);

        // ---------- the pushable block (we turn it into a prefab by hand) ----------
        GameObject block = Box("PushableBlock", null, new Vector3(-5f, 0.6f, -2f), Vector3.one * 1.2f, blockMat);
        block.AddComponent<Rigidbody>().mass = 1f;
        block.layer = pushableLayer;
        block.tag = "Pushable";

        // ---------- decoration: collides with NOTHING (collision matrix demo) ----------
        Bush(level, new Vector3(-3f, 0.4f, -5f), greenMat, decorationLayer);
        Bush(level, new Vector3( 3f, 0.4f,  0f), greenMat, decorationLayer);
        Bush(level, new Vector3(-8f, 0.4f,  6f), greenMat, decorationLayer);

        // ---------- goal orb ----------
        GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        goal.name = "GoalOrb";
        goal.transform.position = new Vector3(0, 1f, 15.5f);
        goal.transform.localScale = Vector3.one * 0.8f;
        goal.GetComponent<Renderer>().sharedMaterial = goldMat;
        goal.GetComponent<Collider>().isTrigger = true;
        goal.AddComponent<GoalPickup>();

        // ---------- player #1: Rigidbody ----------
        GameObject rbPlayer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        rbPlayer.name = "Player_Rigidbody";
        rbPlayer.transform.position = new Vector3(0, 1f, -7f);
        rbPlayer.GetComponent<Renderer>().sharedMaterial = blueMat;
        rbPlayer.layer = playerLayer;
        rbPlayer.tag = "Player";
        Rigidbody prb = rbPlayer.AddComponent<Rigidbody>();
        prb.interpolation = RigidbodyInterpolation.Interpolate;               // smooth on screen
        prb.collisionDetectionMode = CollisionDetectionMode.Continuous;       // don't tunnel through the plank
        rbPlayer.AddComponent<PlayerRigidbodyMover>();

        // ---------- player #2: CharacterController ----------
        GameObject ccPlayer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        ccPlayer.name = "Player_CharacterController";
        ccPlayer.transform.position = new Vector3(0, 1f, -7f);
        ccPlayer.GetComponent<Renderer>().sharedMaterial = orangeMat;
        ccPlayer.layer = playerLayer;
        ccPlayer.tag = "Player";
        Object.DestroyImmediate(ccPlayer.GetComponent<CapsuleCollider>());  // the CC is its own collider
        ccPlayer.AddComponent<CharacterController>();
        ccPlayer.AddComponent<PlayerCharacterControllerMover>();
        ccPlayer.SetActive(false);

        // ---------- camera ----------
        GameObject cam = Camera.main.gameObject;
        cam.transform.position = new Vector3(0, 13f, -13f);
        FollowCamera follow = cam.AddComponent<FollowCamera>();
        Set(follow, "target", rbPlayer.transform);

        // ---------- game manager: switcher + puzzle logic + spawner ----------
        GameObject manager = new GameObject("GameManager");

        PlayerSwitcher switcher = manager.AddComponent<PlayerSwitcher>();
        Set(switcher, "rigidbodyPlayer", rbPlayer);
        Set(switcher, "characterControllerPlayer", ccPlayer);
        Set(switcher, "followCamera", follow);

        PuzzleManager puzzle = manager.AddComponent<PuzzleManager>();
        var so = new SerializedObject(puzzle);
        var platesProp = so.FindProperty("plates");
        platesProp.arraySize = 2;
        platesProp.GetArrayElementAtIndex(0).objectReferenceValue = plateA;
        platesProp.GetArrayElementAtIndex(1).objectReferenceValue = plateB;
        so.ApplyModifiedPropertiesWithoutUndo();
        // gateHinge is dragged in by hand once the HingeJoint exists

        Transform spawnPoint = new GameObject("BlockSpawnPoint").transform;
        spawnPoint.position = new Vector3(-5f, 1f, -2f);
        spawnPoint.SetParent(manager.transform);
        BlockSpawner spawner = manager.AddComponent<BlockSpawner>();
        Set(spawner, "spawnPoint", spawnPoint);
        Set(spawner, "currentBlock", block);
        // blockPrefab is dragged in by hand once the prefab exists

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Puzzle room built and saved to " + ScenePath);
    }

    // ----------------------------------------------------------------- helpers

    private static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static PressurePlate Plate(string name, Vector3 pos, Material mat)
    {
        GameObject go = Box(name, null, pos, new Vector3(1.6f, 0.1f, 1.6f), mat);
        BoxCollider col = go.GetComponent<BoxCollider>();
        col.isTrigger = true;
        // The plate is only 0.1 tall - make the trigger volume 1 m tall
        // (size is in local space, so 10 x 0.1 scale = 1 m).
        col.size = new Vector3(1f, 10f, 1f);
        col.center = new Vector3(0f, 5f, 0f);
        return go.AddComponent<PressurePlate>();
    }

    private static void Bush(Transform parent, Vector3 pos, Material mat, int layer)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bush (Decoration)";
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 0.8f;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        go.layer = layer;
    }

    private static Material Mat(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets", "Materials");

        string path = $"{MaterialFolder}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // Sets a private [SerializeField] from editor code.
    private static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
