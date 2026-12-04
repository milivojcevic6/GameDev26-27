using System.Linq;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// =====================================================================
//  PlatformerBuilder  (editor helper - NOT part of the game)
// ---------------------------------------------------------------------
//  Three menu items under "GameJam2", run them in order:
//    1. Setup Character Imports   - Mixamo FBX -> Humanoid, clips, loops
//    2. Build Animator Controller - blend tree + Jump/Fall/Land states
//    3. Build Level               - platforms, player, Cinemachine, lights
//
//  Everything here CAN be done by hand (and the README shows where to
//  click), but scripting it means you can rebuild in one click and
//  read exactly what each setting is.
// =====================================================================
public static class PlatformerBuilder
{
    private const string CharFolder = "Assets/Characters/";
    private const string XBot = CharFolder + "X Bot@Idle.fbx";
    private const string WalkFbx = CharFolder + "Standard Walk.fbx";
    private const string RunFbx = CharFolder + "Running.fbx";
    private const string JumpFbx = CharFolder + "Jumping.fbx";
    private const string ControllerPath = "Assets/Animations/Player.controller";
    private const string ScenePath = "Assets/Scenes/Platformer.unity";

    // ------------------------------------------------------------------ 1
    [MenuItem("GameJam2/1. Setup Character Imports")]
    public static void SetupImports()
    {
        // The character model makes its OWN avatar (Humanoid, Create From This Model).
        var baseImp = (ModelImporter)AssetImporter.GetAtPath(XBot);
        baseImp.animationType = ModelImporterAnimationType.Human;
        baseImp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        baseImp.SaveAndReimport();
        SetClips(baseImp, new[] { Clip("Idle", 0f, 1f, loop: true) });

        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(XBot).OfType<Avatar>().First();

        // Every animation file COPIES that avatar, exactly like the Mixamo tip in the PDF.
        foreach (string path in new[] { WalkFbx, RunFbx, JumpFbx })
        {
            var imp = (ModelImporter)AssetImporter.GetAtPath(path);
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
            imp.sourceAvatar = avatar;
            imp.SaveAndReimport();
        }

        SetClips((ModelImporter)AssetImporter.GetAtPath(WalkFbx), new[] { Clip("Walk", 0f, 1f, loop: true) });
        SetClips((ModelImporter)AssetImporter.GetAtPath(RunFbx), new[] { Clip("Run", 0f, 1f, loop: true) });

        // One Mixamo "Jumping" file, cut into three clips: take-off, in the air, landing.
        SetClips((ModelImporter)AssetImporter.GetAtPath(JumpFbx), new[]
        {
            Clip("JumpUp", 0.22f, 0.42f, loop: false, bakeY: false),
            Clip("InAir",  0.42f, 0.52f, loop: true,  bakeY: false),
            Clip("Land",   0.60f, 0.90f, loop: false, bakeY: false),
        });

        Debug.Log("GameJam2: character imports set up (Humanoid + clips).");
    }

    private struct ClipSpec { public string name; public float from, to; public bool loop, bakeY; }

    private static ClipSpec Clip(string name, float from, float to, bool loop, bool bakeY = true)
        => new ClipSpec { name = name, from = from, to = to, loop = loop, bakeY = bakeY };

    private static void SetClips(ModelImporter imp, ClipSpec[] specs)
    {
        ModelImporterClipAnimation source = imp.defaultClipAnimations[0];
        float first = source.firstFrame, last = source.lastFrame, len = last - first;

        imp.clipAnimations = specs.Select(s => new ModelImporterClipAnimation
        {
            name = s.name,
            takeName = source.takeName,
            firstFrame = first + len * s.from,
            lastFrame = first + len * s.to,
            loopTime = s.loop,
            // "Bake Into Pose": keep the character in place, our script moves it.
            lockRootRotation = true,
            lockRootPositionXZ = true,
            lockRootHeightY = s.bakeY,          // jump clips: let OUR code do the height
            keepOriginalOrientation = true,
            keepOriginalPositionY = true,
            keepOriginalPositionXZ = true,
        }).ToArray();
        imp.SaveAndReimport();
    }

    private static AnimationClip LoadClip(string fbx, string name)
        => AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().First(c => c.name == name);

    // ------------------------------------------------------------------ 2
    [MenuItem("GameJam2/2. Build Animator Controller")]
    public static void BuildController()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Animations")) AssetDatabase.CreateFolder("Assets", "Animations");
        AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);

        // Locomotion blend tree: Idle (0) -> Walk (2) -> Run (6)   (M3)
        AnimatorState loco = ctrl.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(LoadClip(XBot, "Idle"), 0f);
        tree.AddChild(LoadClip(WalkFbx, "Walk"), 2f);
        tree.AddChild(LoadClip(RunFbx, "Run"), 6f);

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState jump = sm.AddState("Jump", new Vector3(300, 0, 0));
        AnimatorState fall = sm.AddState("Fall", new Vector3(550, 100, 0));
        AnimatorState land = sm.AddState("Land", new Vector3(300, 200, 0));
        jump.motion = LoadClip(JumpFbx, "JumpUp");
        fall.motion = LoadClip(JumpFbx, "InAir");
        land.motion = LoadClip(JumpFbx, "Land");
        sm.defaultState = loco;

        // Tidy the graph so it reads left -> right (purely cosmetic).
        var children = sm.states;
        for (int i = 0; i < children.Length; i++)
            if (children[i].state == loco) children[i].position = new Vector3(30, 200, 0);
        sm.states = children;
        sm.anyStatePosition = new Vector3(30, 50, 0);
        sm.entryPosition = new Vector3(30, 120, 0);

        // Jump/land states (S3). "Has Exit Time" OFF = react instantly to input.
        Transition(loco, jump, 0.08f).AddCondition(AnimatorConditionMode.If, 0, "Jump");
        Transition(jump, fall, 0.15f).AddCondition(AnimatorConditionMode.Less, 0f, "VerticalSpeed");
        Transition(loco, fall, 0.2f).AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded"); // walked off a ledge
        Transition(fall, land, 0.08f).AddCondition(AnimatorConditionMode.If, 0, "Grounded");

        // Land -> Locomotion: wait for most of the clip, unless we're already running off.
        var landDone = land.AddTransition(loco);
        landDone.hasExitTime = true; landDone.exitTime = 0.7f; landDone.duration = 0.2f;
        Transition(land, loco, 0.15f).AddCondition(AnimatorConditionMode.Greater, 1f, "Speed");

        // IK Pass must be ON for OnAnimatorIK to be called (B1).
        var layers = ctrl.layers;
        layers[0].iKPass = true;
        ctrl.layers = layers;

        AssetDatabase.SaveAssets();
        Debug.Log("GameJam2: Animator Controller built at " + ControllerPath);
    }

    private static AnimatorStateTransition Transition(AnimatorState from, AnimatorState to, float duration)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = duration;
        return t;
    }

    // ------------------------------------------------------------------ 3
    [MenuItem("GameJam2/3. Build Level")]
    public static void BuildLevel()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // ---------- materials ----------
        Material stone = StonePBR();
        Material grass = Mat("Grass", new Color(0.35f, 0.6f, 0.3f));
        Material mover = Mat("MovingPlatform", new Color(0.95f, 0.55f, 0.15f));
        Material gold = Mat("Gold", new Color(1f, 0.8f, 0.2f), emission: new Color(1f, 0.7f, 0.1f) * 2f);
        Material cyan = Mat("LookTarget", new Color(0.3f, 0.9f, 1f), emission: new Color(0.2f, 0.8f, 1f) * 3f);
        Material body = Mat("XBot_Body", new Color(0.2f, 0.45f, 0.9f));
        Material joints = Mat("XBot_Joints", new Color(0.9f, 0.9f, 0.9f));

        // ---------- platforms (position = TOP centre) ----------
        Transform level = new GameObject("Level").transform;
        Platform("Start", level, new Vector3(0, 0, 0), new Vector2(8, 8), grass);
        Platform("P1", level, new Vector3(0, 0, 9), new Vector2(4, 4), stone);          // 3 m gap: run + jump
        Platform("P2_Up", level, new Vector3(4, 1, 14), new Vector2(3, 3), stone);      // one step higher
        Platform("P3_Up", level, new Vector3(0, 2, 19), new Vector2(3, 3), stone);
        GameObject moving = Platform("MovingPlatform", null, new Vector3(0, 2, 24), new Vector2(3, 3), mover, 0.5f);
        moving.AddComponent<MovingPlatform>();
        Platform("P4", level, new Vector3(0, 2, 37), new Vector2(5, 5), stone);
        Platform("Stair1", level, new Vector3(3, 3, 41.5f), new Vector2(2.5f, 2.5f), stone);
        Platform("Stair2", level, new Vector3(6, 4, 43.5f), new Vector2(2.5f, 2.5f), stone);
        Platform("GoalPlatform", level, new Vector3(6, 5, 48), new Vector2(6, 6), grass);

        // ---------- goal gem ----------
        GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gem.name = "GoalGem";
        gem.transform.position = new Vector3(6, 6.2f, 48);
        gem.transform.rotation = Quaternion.Euler(45, 0, 45);
        gem.transform.localScale = Vector3.one * 0.7f;
        gem.GetComponent<Renderer>().sharedMaterial = gold;
        gem.GetComponent<Collider>().isTrigger = true;
        gem.AddComponent<Goal>();

        // ---------- something for the head to look at (B1) ----------
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "LookTarget (glowing orb)";
        orb.transform.position = new Vector3(-3.2f, 2.2f, 2.5f);
        orb.transform.localScale = Vector3.one * 0.6f;
        orb.GetComponent<Renderer>().sharedMaterial = cyan;
        Object.DestroyImmediate(orb.GetComponent<Collider>());

        // ---------- player ----------
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 0.05f, -2);
        var cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 0.9f, 0); cc.height = 1.8f; cc.radius = 0.3f; cc.stepOffset = 0.3f;

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(XBot));
        model.name = "XBot (model + Animator)";
        model.transform.SetParent(player.transform, false);
        foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            r.sharedMaterial = r.name.Contains("Joints") ? joints : body;

        Animator animator = model.GetComponent<Animator>();
        if (animator == null) animator = model.AddComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        animator.avatar = AssetDatabase.LoadAllAssetsAtPath(XBot).OfType<Avatar>().First();
        animator.applyRootMotion = false;   // OUR script moves the player, not the animation

        HeadLookIK look = model.AddComponent<HeadLookIK>();
        SetRef(look, "lookTarget", orb.transform);

        PlayerController pc = player.AddComponent<PlayerController>();
        SetRef(pc, "animator", animator);
        SetRef(pc, "headLook", look);

        Transform camTarget = new GameObject("CameraTarget").transform;
        camTarget.SetParent(player.transform, false);
        camTarget.localPosition = new Vector3(0, 1.4f, 0);

        // ---------- Cinemachine (M2) ----------
        Camera mainCam = Camera.main;
        var brain = mainCam.gameObject.AddComponent<CinemachineBrain>();
        brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 1.5f);

        var followCam = new GameObject("CM Follow Camera").AddComponent<CinemachineCamera>();
        followCam.transform.position = new Vector3(0, 4, -9);
        followCam.Follow = camTarget;
        followCam.LookAt = camTarget;
        followCam.Priority = 10;
        var follow = followCam.gameObject.AddComponent<CinemachineFollow>();
        follow.FollowOffset = new Vector3(0, 3.5f, -7f);
        follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
        follow.TrackerSettings.PositionDamping = new Vector3(0.8f, 0.5f, 0.8f);   // tuned: smooth, not laggy
        var aim = followCam.gameObject.AddComponent<CinemachineRotationComposer>();
        aim.Damping = new Vector2(0.4f, 0.4f);

        // ---------- second camera + trigger zone (B2) ----------
        var vistaCam = new GameObject("CM Vista Camera (moving platform)").AddComponent<CinemachineCamera>();
        vistaCam.transform.position = new Vector3(13, 9, 27);
        vistaCam.LookAt = camTarget;
        vistaCam.Priority = 0;
        vistaCam.gameObject.AddComponent<CinemachineRotationComposer>();

        GameObject zone = new GameObject("CameraZone (moving platform)");
        zone.transform.position = new Vector3(0, 4, 27.5f);
        var box = zone.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(8, 8, 14);
        SetRef(zone.AddComponent<CameraZone>(), "zoneCamera", vistaCam);

        // ---------- lighting (S4) ----------
        Light sun = Object.FindFirstObjectByType<Light>();
        sun.transform.rotation = Quaternion.Euler(40f, -35f, 0f);
        sun.color = new Color(1f, 0.92f, 0.8f);
        sun.intensity = 1.4f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.55f, 0.7f, 0.95f);
        RenderSettings.ambientEquatorColor = new Color(0.6f, 0.55f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.18f, 0.15f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.7f, 0.8f, 0.95f);
        RenderSettings.fogDensity = 0.012f;

        var volume = new GameObject("Global Volume (bloom)").AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("GameJam2: level built and saved to " + ScenePath);
    }

    // ----------------------------------------------------------------- helpers

    private static GameObject Platform(string name, Transform parent, Vector3 top, Vector2 size, Material mat, float height = 1f)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = top - Vector3.up * height / 2f;
        go.transform.localScale = new Vector3(size.x, height, size.y);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static Material Mat(string name, Color color, Color? emission = null)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        string path = $"Assets/Materials/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission.Value);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // URP Lit with a real albedo + normal map (S4 carry-over from Jam 1).
    private static Material StonePBR()
    {
        const string normalPath = "Assets/Textures/Stone_Normal.png";
        var ti = (TextureImporter)AssetImporter.GetAtPath(normalPath);
        if (ti.textureType != TextureImporterType.NormalMap)
        {
            ti.textureType = TextureImporterType.NormalMap;   // the step everyone forgets
            ti.SaveAndReimport();
        }
        Material mat = Mat("Stone_PBR", Color.white);
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Stone_Albedo.png"));
        mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath));
        mat.EnableKeyword("_NORMALMAP");
        mat.SetFloat("_Smoothness", 0.25f);
        return mat;
    }

    private static void SetRef(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
