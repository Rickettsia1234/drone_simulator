using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class TopDownDemoSetup
{
    private const string InputPath = "Assets/Input/PlayerBasicInputs.inputactions";
    private const string ConfigPath = "Assets/ScriptableObjects/RobotMathConfig.asset";
    private const string TargetTexturePath = "Assets/Textures/TargetConcentric.png";
    private const string TargetModelPath = "Assets/Models/TargetDisc.obj";
    private const string RobotPrefabPath = "Assets/RobotSphere/Assets/Prefab/robotSphere.prefab";
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    private const string FloorMatPath = "Assets/Materials/FloorMat.mat";
    private const string LeftMarkerMatPath = "Assets/Materials/LeftMarkerMat.mat";
    private const string RightMarkerMatPath = "Assets/Materials/RightMarkerMat.mat";
    private const string TargetMatPath = "Assets/Materials/TargetMat.mat";
    private const string LineMatPath = "Assets/Materials/LineUnlit.mat";

    private const string RobotBodyDiffPath = "Assets/RobotSphere/Assets/Models/Materials/body_diff.mat";
    private const string RobotEyeMatPath = "Assets/RobotSphere/Assets/Models/Materials/eye_matAi.mat";
    private const string RobotVisorMatPath = "Assets/RobotSphere/Assets/Models/Materials/visor_matAi.mat";

    [MenuItem("Tools/Fix RobotSphere URP Materials")]
    public static void FixRobotSphereMaterials()
    {
        bool isUrp = GraphicsSettings.currentRenderPipeline;
        Shader litShader = Shader.Find(isUrp ? "Universal Render Pipeline/Lit" : "Standard");

        Material bodyMat = AssetDatabase.LoadAssetAtPath<Material>(RobotBodyDiffPath);
        Texture bodyTex = bodyMat.GetTexture("_MainTex");
        bodyMat.shader = litShader;
        bodyMat.SetTexture("_BaseMap", bodyTex);
        bodyMat.SetColor("_BaseColor", Color.white);
        bodyMat.SetTexture("_MetallicGlossMap", bodyTex);
        bodyMat.SetFloat("_Metallic", 0.488f);
        bodyMat.SetFloat("_Smoothness", 0.444f);
        bodyMat.SetFloat("_Surface", 0f);
        bodyMat.DisableKeyword("_SPECGLOSSMAP");
        bodyMat.EnableKeyword("_METALLICSPECGLOSSMAP");
        EditorUtility.SetDirty(bodyMat);

        Material eyeMat = AssetDatabase.LoadAssetAtPath<Material>(RobotEyeMatPath);
        eyeMat.shader = litShader;
        eyeMat.SetColor("_BaseColor", new Color(0f, 1f, 1f, 1f));
        eyeMat.SetFloat("_Smoothness", 0.5f);
        eyeMat.SetFloat("_Surface", 0f);
        eyeMat.EnableKeyword("_EMISSION");
        eyeMat.SetColor("_EmissionColor", new Color(0f, 4f, 4f, 1f));
        eyeMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(eyeMat);

        Material visorMat = AssetDatabase.LoadAssetAtPath<Material>(RobotVisorMatPath);
        visorMat.shader = litShader;
        visorMat.SetFloat("_WorkflowMode", 0f);
        visorMat.SetFloat("_Surface", 1f);
        visorMat.SetFloat("_Blend", 1f);
        visorMat.SetFloat("_SrcBlend", (float)BlendMode.One);
        visorMat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        visorMat.SetFloat("_ZWrite", 0f);
        visorMat.renderQueue = (int)RenderQueue.Transparent;
        visorMat.SetOverrideTag("RenderType", "Transparent");
        visorMat.EnableKeyword("_SPECULAR_SETUP");
        visorMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        visorMat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        visorMat.SetColor("_BaseColor", new Color(0f, 1f, 1f, 0.491f));
        visorMat.SetColor("_SpecColor", new Color(0f, 0.30882353f, 0.30882353f, 1f));
        visorMat.SetFloat("_Smoothness", 1f);
        EditorUtility.SetDirty(visorMat);

        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/Setup TopDown Drone Demo")]
    public static void SetupDemo()
    {
        Directory.CreateDirectory("Assets/Input");
        Directory.CreateDirectory("Assets/ScriptableObjects");
        Directory.CreateDirectory("Assets/Textures");
        Directory.CreateDirectory("Assets/Materials");

        bool isUrp = GraphicsSettings.currentRenderPipeline;
        Shader litShader = Shader.Find(isUrp ? "Universal Render Pipeline/Lit" : "Standard");
        Shader lineShader = Shader.Find("Sprites/Default");

        InputActionAsset inputAsset = CreateInputActionsAsset();
        RobotMathConfig config = CreateConfigAsset();
        Texture2D targetTex = CreateTargetTexture();

        Material floorMat = CreateLitMaterial(FloorMatPath, litShader, new Color(0.22f, 0.24f, 0.28f, 1f), isUrp);
        Material leftMarkerMat = CreateLitMaterial(LeftMarkerMatPath, litShader, new Color(0.2f, 0.9f, 0.95f, 1f), isUrp);
        Material rightMarkerMat = CreateLitMaterial(RightMarkerMatPath, litShader, new Color(1f, 0.5f, 0.15f, 1f), isUrp);
        Material targetMat = CreateLitMaterial(TargetMatPath, litShader, Color.white, isUrp);
        targetMat.SetTexture(isUrp ? "_BaseMap" : "_MainTex", targetTex);
        EditorUtility.SetDirty(targetMat);

        Material lineMat = CreateLineMaterial(LineMatPath, lineShader);

        ClearPreviousDemoObjects();

        Camera mainCam = Camera.main;
        mainCam.transform.position = new Vector3(0f, 20f, 0f);
        mainCam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        mainCam.orthographic = true;
        mainCam.orthographicSize = 9.5f;
        mainCam.clearFlags = CameraClearFlags.SolidColor;
        mainCam.backgroundColor = new Color(0.12f, 0.14f, 0.18f, 1f);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(3f, 1f, 3f);
        floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;

        GameObject robot = new GameObject("Robot");
        robot.transform.position = Vector3.zero;
        robot.transform.rotation = Quaternion.identity;

        Rigidbody robotRb = robot.AddComponent<Rigidbody>();
        robotRb.useGravity = false;
        robotRb.constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        RobotTracker tracker = robot.AddComponent<RobotTracker>();

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(robot.transform, false);

        GameObject robotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RobotPrefabPath);
        GameObject robotModel = Object.Instantiate(robotPrefab, visual.transform);
        robotModel.name = "RobotSphereModel";
        robotModel.transform.localPosition = Vector3.zero;
        robotModel.transform.localRotation = Quaternion.identity;
        robotModel.transform.localScale = new Vector3(18f, 18f, 18f);
        Object.DestroyImmediate(robotModel.GetComponent<RobotFreeAnim>());
        robotModel.GetComponent<Animator>().applyRootMotion = false;

        GameObject leftMarker = CreateTurnMarker("LeftTurnMarker", robot.transform, new Vector3(-1.35f, 0.14f, 0.2f), -1f, leftMarkerMat);
        GameObject rightMarker = CreateTurnMarker("RightTurnMarker", robot.transform, new Vector3(1.35f, 0.14f, 0.2f), 1f, rightMarkerMat);
        leftMarker.SetActive(false);
        rightMarker.SetActive(false);

        GameObject target = new GameObject("Target");
        target.transform.position = new Vector3(3f, 0.06f, 4f);
        target.transform.localScale = new Vector3(1.3f, 1f, 1.3f);

        MeshFilter targetMeshFilter = target.AddComponent<MeshFilter>();
        targetMeshFilter.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(TargetModelPath);

        MeshRenderer targetRenderer = target.AddComponent<MeshRenderer>();
        targetRenderer.sharedMaterial = targetMat;

        BoxCollider targetCollider = target.AddComponent<BoxCollider>();
        targetCollider.size = new Vector3(1f, 0.12f, 1f);

        Rigidbody targetRb = target.AddComponent<Rigidbody>();
        targetRb.useGravity = true;
        targetRb.constraints = RigidbodyConstraints.FreezeRotation;
        targetRb.linearDamping = 0f;
        targetRb.interpolation = RigidbodyInterpolation.Interpolate;

        TargetController targetController = target.AddComponent<TargetController>();
        SerializedObject targetSo = new SerializedObject(targetController);
        targetSo.FindProperty("config").objectReferenceValue = config;
        targetSo.FindProperty("targetRenderer").objectReferenceValue = targetRenderer;
        targetSo.ApplyModifiedPropertiesWithoutUndo();

        PlayerInput playerInput = target.AddComponent<PlayerInput>();
        SerializedObject inputSo = new SerializedObject(playerInput);
        inputSo.FindProperty("m_Actions").objectReferenceValue = inputAsset;
        inputSo.FindProperty("m_DefaultActionMap").stringValue = "Player";
        inputSo.FindProperty("m_NotificationBehavior").enumValueIndex = (int)PlayerNotifications.SendMessages;
        inputSo.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject trackerSo = new SerializedObject(tracker);
        trackerSo.FindProperty("config").objectReferenceValue = config;
        trackerSo.FindProperty("target").objectReferenceValue = targetController;
        trackerSo.ApplyModifiedPropertiesWithoutUndo();

        GameObject visualizerObj = new GameObject("VectorVisualizer");
        VectorVisualizer visualizer = visualizerObj.AddComponent<VectorVisualizer>();

        LineRenderer forwardLine = CreateLine("ForwardLine", visualizerObj.transform, lineMat, new Color(0.15f, 0.55f, 1f, 1f), 0.08f, true);
        LineRenderer toTargetLine = CreateLine("ToTargetLine", visualizerObj.transform, lineMat, new Color(1f, 0.55f, 0.1f, 1f), 0.08f, true);
        LineRenderer dotProjectionLine = CreateLine("DotProjectionLine", visualizerObj.transform, lineMat, Color.green, 0.11f, true);
        LineRenderer crossPerpendicularLine = CreateLine("CrossPerpendicularLine", visualizerObj.transform, lineMat, new Color(0f, 0.9f, 1f, 1f), 0.08f, true);
        LineRenderer leftBoundaryLine = CreateLine("LeftBoundaryLine", visualizerObj.transform, lineMat, new Color(1f, 0.92f, 0.35f, 0.75f), 0.04f, true);
        LineRenderer rightBoundaryLine = CreateLine("RightBoundaryLine", visualizerObj.transform, lineMat, new Color(1f, 0.92f, 0.35f, 0.75f), 0.04f, true);
        LineRenderer laserLine = CreateLine("LaserLine", visualizerObj.transform, lineMat, new Color(1f, 0.15f, 0.15f, 1f), 0.12f, false);

        SerializedObject vizSo = new SerializedObject(visualizer);
        vizSo.FindProperty("tracker").objectReferenceValue = tracker;
        vizSo.FindProperty("lineHeight").floatValue = 0.08f;
        vizSo.FindProperty("forwardLine").objectReferenceValue = forwardLine;
        vizSo.FindProperty("toTargetLine").objectReferenceValue = toTargetLine;
        vizSo.FindProperty("dotProjectionLine").objectReferenceValue = dotProjectionLine;
        vizSo.FindProperty("crossPerpendicularLine").objectReferenceValue = crossPerpendicularLine;
        vizSo.FindProperty("leftBoundaryLine").objectReferenceValue = leftBoundaryLine;
        vizSo.FindProperty("rightBoundaryLine").objectReferenceValue = rightBoundaryLine;
        vizSo.FindProperty("laserLine").objectReferenceValue = laserLine;
        vizSo.FindProperty("leftTurnMarker").objectReferenceValue = leftMarker;
        vizSo.FindProperty("rightTurnMarker").objectReferenceValue = rightMarker;
        vizSo.ApplyModifiedPropertiesWithoutUndo();

        CreateHud(tracker);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    public static void RunBatchSetup()
    {
        EditorSceneManager.OpenScene(ScenePath);
        FixRobotSphereMaterials();
        SetupDemo();
        EditorSceneManager.SaveOpenScenes();
    }

    private static InputActionAsset CreateInputActionsAsset()
    {
        InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
        asset.name = "PlayerBasicInputs";

        InputActionMap playerMap = asset.AddActionMap("Player");
        InputAction moveAction = playerMap.AddAction("Move", InputActionType.Value);
        moveAction.expectedControlType = "Vector2";
        moveAction.wantsInitialStateCheck = true;

        moveAction.AddCompositeBinding("2DVector(mode=0)")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        File.WriteAllText(InputPath, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(InputPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
    }

    private static RobotMathConfig CreateConfigAsset()
    {
        AssetDatabase.DeleteAsset(ConfigPath);
        RobotMathConfig config = ScriptableObject.CreateInstance<RobotMathConfig>();
        AssetDatabase.CreateAsset(config, ConfigPath);
        return config;
    }

    private static Texture2D CreateTargetTexture()
    {
        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float maxRadius = size * 0.5f;

        Color yellow = new Color(1f, 0.85f, 0.1f, 1f);
        Color red = new Color(0.9f, 0.18f, 0.18f, 1f);
        Color blue = new Color(0.15f, 0.45f, 0.9f, 1f);
        Color black = new Color(0.1f, 0.1f, 0.12f, 1f);
        Color white = new Color(0.95f, 0.95f, 0.95f, 1f);
        Color outline = new Color(0.05f, 0.05f, 0.05f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / maxRadius;

                Color color;
                if (r < 0.18f)
                {
                    color = yellow;
                }
                else if (r < 0.20f)
                {
                    color = outline;
                }
                else if (r < 0.38f)
                {
                    color = red;
                }
                else if (r < 0.40f)
                {
                    color = outline;
                }
                else if (r < 0.58f)
                {
                    color = blue;
                }
                else if (r < 0.60f)
                {
                    color = outline;
                }
                else if (r < 0.78f)
                {
                    color = black;
                }
                else if (r < 0.80f)
                {
                    color = outline;
                }
                else if (r < 0.96f)
                {
                    color = white;
                }
                else
                {
                    color = outline;
                }

                tex.SetPixel(x, y, color);
            }
        }

        tex.Apply();
        File.WriteAllBytes(TargetTexturePath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(TargetTexturePath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(TargetTexturePath);
    }

    private static Material CreateLitMaterial(string path, Shader shader, Color color, bool isUrp)
    {
        AssetDatabase.DeleteAsset(path);
        Material mat = new Material(shader);
        mat.SetColor(isUrp ? "_BaseColor" : "_Color", color);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static Material CreateLineMaterial(string path, Shader shader)
    {
        AssetDatabase.DeleteAsset(path);
        Material mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static void ClearPreviousDemoObjects()
    {
        string[] names = { "Floor", "Robot", "Target", "VectorVisualizer", "TrackingHudCanvas" };
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            for (int j = 0; j < names.Length; j++)
            {
                if (roots[i].name == names[j])
                {
                    Object.DestroyImmediate(roots[i]);
                    break;
                }
            }
        }
    }

    private static GameObject CreateTurnMarker(string name, Transform parent, Vector3 localPos, float dirX, Material mat)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = localPos;

        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shaft.name = "Shaft";
        shaft.transform.SetParent(root.transform, false);
        shaft.transform.localPosition = new Vector3(-dirX * 0.1f, 0f, 0f);
        shaft.transform.localScale = new Vector3(0.55f, 0.08f, 0.14f);
        shaft.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(shaft.GetComponent<Collider>());

        GameObject headUpper = GameObject.CreatePrimitive(PrimitiveType.Cube);
        headUpper.name = "HeadUpper";
        headUpper.transform.SetParent(root.transform, false);
        headUpper.transform.localPosition = new Vector3(dirX * 0.16f, 0f, 0.14f);
        headUpper.transform.localRotation = Quaternion.Euler(0f, dirX > 0f ? 45f : -45f, 0f);
        headUpper.transform.localScale = new Vector3(0.38f, 0.08f, 0.12f);
        headUpper.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(headUpper.GetComponent<Collider>());

        GameObject headLower = GameObject.CreatePrimitive(PrimitiveType.Cube);
        headLower.name = "HeadLower";
        headLower.transform.SetParent(root.transform, false);
        headLower.transform.localPosition = new Vector3(dirX * 0.16f, 0f, -0.14f);
        headLower.transform.localRotation = Quaternion.Euler(0f, dirX > 0f ? -45f : 45f, 0f);
        headLower.transform.localScale = new Vector3(0.38f, 0.08f, 0.12f);
        headLower.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(headLower.GetComponent<Collider>());

        return root;
    }

    private static LineRenderer CreateLine(string name, Transform parent, Material mat, Color color, float width, bool enabledByDefault)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.sharedMaterial = mat;
        lr.startColor = color;
        lr.endColor = color;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.shadowCastingMode = ShadowCastingMode.Off;
        lr.receiveShadows = false;
        lr.alignment = LineAlignment.View;
        lr.enabled = enabledByDefault;
        return lr;
    }

    private static void CreateHud(RobotTracker tracker)
    {
        GameObject canvasObj = new GameObject("TrackingHudCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();
        TrackingHud hud = canvasObj.AddComponent<TrackingHud>();

        GameObject panelObj = new GameObject("HudPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.02f, 0.78f);
        panelRect.anchorMax = new Vector2(0.42f, 0.98f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.65f);

        VerticalLayoutGroup layout = panelObj.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(20, 20, 14, 14);
        layout.spacing = 6f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Text statusText = CreateHudText("StatusText", panelObj.transform, defaultFont, "현재 상태: -");
        Text dotText = CreateHudText("DotText", panelObj.transform, defaultFont, "내적 (Dot): 0.000 / 발사 임계값: 0.000");
        Text crossText = CreateHudText("CrossText", panelObj.transform, defaultFont, "외적 Y (Cross.y): 0.000");
        Text angleText = CreateHudText("AngleText", panelObj.transform, defaultFont, "사이각: 0.0°");
        Text hitCountText = CreateHudText("HitCountText", panelObj.transform, defaultFont, "명중 횟수: 0");

        SerializedObject hudSo = new SerializedObject(hud);
        hudSo.FindProperty("tracker").objectReferenceValue = tracker;
        hudSo.FindProperty("statusText").objectReferenceValue = statusText;
        hudSo.FindProperty("dotText").objectReferenceValue = dotText;
        hudSo.FindProperty("crossText").objectReferenceValue = crossText;
        hudSo.FindProperty("angleText").objectReferenceValue = angleText;
        hudSo.FindProperty("hitCountText").objectReferenceValue = hitCountText;
        hudSo.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Text CreateHudText(string name, Transform parent, Font font, string initialText)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        Text text = textObj.AddComponent<Text>();
        text.font = font;
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleLeft;
        text.text = initialText;
        return text;
    }
}
