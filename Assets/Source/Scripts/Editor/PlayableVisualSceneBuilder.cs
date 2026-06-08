using System;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PlayableVisualSceneBuilder
{
    private const string SCENE_PATH = "Assets/Source/Scenes/SampleScene.unity";
    private const string BACKGROUND_PATH = "Assets/Source/Sprites/BG.png";
    private const string KNIGHT_PATH = "Assets/Source/Materials/3D/heroes/DF_Knight_2_idle.fbx";
    private const string GOBLIN_PATH = "Assets/Source/Materials/3D/mobs/Goblin_fishing_rod_idle.fbx";
    private const string RED_GOBLIN_PATH = "Assets/Source/Materials/3D/mobs/Goblin_red_idle.fbx";
    private const string CHEST_PATH = "Assets/Source/Materials/3D/chest/Chest.FBX";
    private const string MONSTER_SPRITE_PATH = "Assets/Source/Materials/Sequences/Sprut_01/Sprut_01_00000.png";
    private const string KNIGHT_TEXTURE_PATH = "Assets/Source/Materials/3D/heroes/DF_Knight_2_HQ_blue.png";
    private const string GOBLIN_TEXTURE_PATH = "Assets/Source/Materials/3D/mobs/FB_Goblin1 copy.png";
    private const string CHEST_TEXTURE_PATH = "Assets/Source/Materials/3D/chest/Chest04.png";

    [MenuItem("Tools/Playable Ads/Rebuild Visual Scene")]
    public static void RebuildVisualScene()
    {
        EditorSceneManager.OpenScene(SCENE_PATH);

        DestroyIfExists("PlayableRoot");
        DestroyIfExists("PlayableBackground");

        ConfigureCamera();
        ConfigureLighting();

        GameObject root = new GameObject("PlayableRoot");
        GameObject routesRoot = CreateChild(root.transform, "Routes");
        GameObject targetsRoot = CreateChild(root.transform, "Targets");

        CreateBackground();

        Transform heroStartPoint = CreatePoint(root.transform, "HeroStartPoint", new Vector3(-2.15f, -0.7f, 0f));
        HeroController hero = CreateHero(root.transform, heroStartPoint);

        EnemySlot dockMonster = CreateSpriteTarget(
            targetsRoot.transform,
            "Enemy_BottomLeft_Power_5",
            MONSTER_SPRITE_PATH,
            new Vector3(-1.75f, -1.28f, 0f),
            5,
            BadgeColor.Red,
            new Vector2(0.38f, 0.38f));

        EnemySlot dockArcher = CreateModelTarget(
            targetsRoot.transform,
            "Enemy_RightDock_Power_3",
            RED_GOBLIN_PATH,
            GOBLIN_TEXTURE_PATH,
            new Vector3(1.7f, -0.82f, 0f),
            3,
            BadgeColor.Red,
            new Vector3(45f, 45f, 45f),
            new Vector3(0f, 205f, 0f),
            new Vector3(0f, 0.95f, 0f));

        EnemySlot chest = CreateModelTarget(
            targetsRoot.transform,
            "Reward_Chest_Power_3",
            CHEST_PATH,
            CHEST_TEXTURE_PATH,
            new Vector3(0.22f, -0.4f, 0f),
            3,
            BadgeColor.Green,
            new Vector3(2.6f, 2.6f, 2.6f),
            new Vector3(0f, 145f, 0f),
            new Vector3(0f, 0.7f, 0f));

        EnemySlot topGuard = CreateModelTarget(
            targetsRoot.transform,
            "Enemy_TopGuard_Power_6",
            RED_GOBLIN_PATH,
            GOBLIN_TEXTURE_PATH,
            new Vector3(1.65f, 1.55f, 0f),
            6,
            BadgeColor.Red,
            new Vector3(55f, 55f, 55f),
            new Vector3(0f, 195f, 0f),
            new Vector3(0f, 0.95f, 0f));

        EnemySlot[] targets = { dockMonster, dockArcher, chest, topGuard };

        SetRoute(dockMonster, CreateRoute(routesRoot.transform, "Route_BottomLeftEnemy", new[]
        {
            new Vector3(-2.15f, -0.7f, 0f),
            new Vector3(-2.05f, -1.05f, 0f),
            new Vector3(-1.75f, -1.02f, 0f)
        }));

        SetRoute(dockArcher, CreateRoute(routesRoot.transform, "Route_RightDockEnemy", new[]
        {
            new Vector3(-2.15f, -0.7f, 0f),
            new Vector3(-1.0f, -0.85f, 0f),
            new Vector3(0.85f, -0.85f, 0f),
            new Vector3(1.45f, -0.78f, 0f)
        }));

        SetRoute(chest, CreateRoute(routesRoot.transform, "Route_Chest", new[]
        {
            new Vector3(-2.15f, -0.7f, 0f),
            new Vector3(-1.1f, -0.85f, 0f),
            new Vector3(-0.2f, -0.58f, 0f),
            new Vector3(0.12f, -0.48f, 0f)
        }));

        SetRoute(topGuard, CreateRoute(routesRoot.transform, "Route_TopGuard", new[]
        {
            new Vector3(-2.15f, -0.7f, 0f),
            new Vector3(-0.2f, -0.58f, 0f),
            new Vector3(0.6f, 0.35f, 0f),
            new Vector3(1.35f, 1.2f, 0f)
        }));

        SetBlockers(topGuard, chest, dockArcher);

        EndScreenView endScreen = CreateEndScreen(root.transform);

        PlayableGameController controller = root.AddComponent<PlayableGameController>();
        SetPrivateField(controller, "_hero", hero);
        SetPrivateField(controller, "_enemySlots", targets);
        SetPrivateField(controller, "_endScreenView", endScreen);
        SetPrivateField(controller, "_heroStartPoint", heroStartPoint);
        SetPrivateField(controller, "_startHeroPower", 2);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("Playable visual scene rebuilt.");
    }

    private static void ConfigureCamera()
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        camera.transform.position = new Vector3(-0.15f, -0.35f, -10f);
        camera.transform.rotation = Quaternion.identity;
        camera.orthographic = true;
        camera.orthographicSize = 4.75f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.03f, 0.05f, 0.06f, 1f);
    }

    private static void ConfigureLighting()
    {
        DestroyIfExists("Visual Directional Light");

        GameObject lightObject = new GameObject("Visual Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.94f, 0.84f, 1f);
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f, 1f);
    }

    private static void CreateBackground()
    {
        Sprite backgroundSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BACKGROUND_PATH);
        GameObject background = new GameObject("PlayableBackground");
        SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = backgroundSprite;
        renderer.sortingOrder = -20;
        background.transform.position = new Vector3(0f, -0.08f, 3.5f);
        background.transform.localScale = new Vector3(0.0088f, 0.0088f, 1f);
    }

    private static HeroController CreateHero(Transform parent, Transform startPoint)
    {
        GameObject hero = new GameObject("Hero_Knight");
        hero.transform.SetParent(parent);
        hero.transform.position = startPoint.position;

        GameObject visual = InstantiateAsset(KNIGHT_PATH, hero.transform, "KnightVisual");
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localEulerAngles = new Vector3(0f, 145f, 0f);
        visual.transform.localScale = new Vector3(0.38f, 0.38f, 0.38f);
        ApplyTexture(visual, KNIGHT_TEXTURE_PATH);

        HeroController controller = hero.AddComponent<HeroController>();
        TMP_Text label = CreateBadge(hero.transform, "HeroPowerBadge", new Vector3(0f, 1.05f, -0.3f), "2", BadgeColor.Blue);
        SetPrivateField(controller, "_body", visual.transform);
        SetPrivateField(controller, "_powerText", label);

        return controller;
    }

    private static EnemySlot CreateModelTarget(Transform parent, string name, string assetPath, string texturePath, Vector3 position, int power, BadgeColor badgeColor, Vector3 scale, Vector3 rotation, Vector3 badgeOffset)
    {
        GameObject slotObject = CreateSlotRoot(parent, name, position);
        GameObject visual = InstantiateAsset(assetPath, slotObject.transform, "Visual");
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localEulerAngles = rotation;
        visual.transform.localScale = scale;
        ApplyTexture(visual, texturePath);

        BoxCollider collider = slotObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(1.1f, 1.4f, 1f);
        collider.center = new Vector3(0f, 0.35f, 0f);

        Renderer renderer = visual.GetComponentInChildren<Renderer>();
        TMP_Text label = CreateBadge(slotObject.transform, "PowerBadge", badgeOffset, power.ToString(), badgeColor);

        EnemySlot slot = slotObject.AddComponent<EnemySlot>();
        SetPrivateField(slot, "_powerText", label);
        SetPrivateField(slot, "_renderer", renderer);
        SetPrivateField(slot, "_collider", collider);
        SetPrivateField(slot, "_power", power);

        return slot;
    }

    private static EnemySlot CreateSpriteTarget(Transform parent, string name, string spritePath, Vector3 position, int power, BadgeColor badgeColor, Vector2 size)
    {
        GameObject slotObject = CreateSlotRoot(parent, name, position);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(slotObject.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = 5;

        BoxCollider collider = slotObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(1.2f, 1.2f, 1f);
        collider.center = Vector3.zero;

        TMP_Text label = CreateBadge(slotObject.transform, "PowerBadge", new Vector3(0f, 0.78f, -0.3f), power.ToString(), badgeColor);

        EnemySlot slot = slotObject.AddComponent<EnemySlot>();
        SetPrivateField(slot, "_powerText", label);
        SetPrivateField(slot, "_renderer", spriteRenderer);
        SetPrivateField(slot, "_collider", collider);
        SetPrivateField(slot, "_power", power);

        return slot;
    }

    private static GameObject CreateSlotRoot(Transform parent, string name, Vector3 position)
    {
        GameObject slotObject = new GameObject(name);
        slotObject.transform.SetParent(parent);
        slotObject.transform.position = position;
        return slotObject;
    }

    private static HeroRoute CreateRoute(Transform parent, string name, Vector3[] positions)
    {
        GameObject routeObject = new GameObject(name);
        routeObject.transform.SetParent(parent);
        HeroRoute route = routeObject.AddComponent<HeroRoute>();
        Transform[] points = new Transform[positions.Length];

        for (int i = 0; i < positions.Length; i++)
            points[i] = CreatePoint(routeObject.transform, "Point_" + (i + 1), positions[i]);

        SetPrivateField(route, "_points", points);
        return route;
    }

    private static Transform CreatePoint(Transform parent, string name, Vector3 position)
    {
        GameObject point = new GameObject(name);
        point.transform.SetParent(parent);
        point.transform.position = position;
        return point.transform;
    }

    private static TMP_Text CreateBadge(Transform parent, string name, Vector3 localPosition, string text, BadgeColor badgeColor)
    {
        GameObject badge = new GameObject(name);
        badge.transform.SetParent(parent);
        badge.transform.localPosition = localPosition;

        GameObject background = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        background.name = "BadgeBackground";
        background.transform.SetParent(badge.transform);
        background.transform.localPosition = Vector3.zero;
        background.transform.localScale = new Vector3(0.34f, 0.34f, 0.08f);
        UnityEngine.Object.DestroyImmediate(background.GetComponent<Collider>());
        Renderer renderer = background.GetComponent<Renderer>();
        renderer.sharedMaterial = CreateBadgeMaterial(badgeColor);

        GameObject labelObject = new GameObject("Value");
        labelObject.transform.SetParent(badge.transform);
        labelObject.transform.localPosition = new Vector3(0f, -0.04f, -0.08f);
        TMP_Text label = labelObject.AddComponent<TextMeshPro>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 4.7f;
        label.color = Color.white;
        label.text = text;
        label.rectTransform.sizeDelta = new Vector2(1f, 0.7f);

        return label;
    }

    private static EndScreenView CreateEndScreen(Transform parent)
    {
        GameObject canvasObject = new GameObject("EndScreenCanvas");
        canvasObject.transform.SetParent(parent);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("EndScreenPanel");
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.72f);
        CanvasGroup canvasGroup = panel.AddComponent<CanvasGroup>();
        PlayNowCtaBridge ctaBridge = panel.AddComponent<PlayNowCtaBridge>();
        EndScreenView endScreen = panel.AddComponent<EndScreenView>();

        TMP_Text title = CreateEndScreenText(panel.transform, "Title", "WIN", 82f, new Vector2(0.1f, 0.55f), new Vector2(0.9f, 0.75f));
        Button button = CreatePlayNowButton(panel.transform);

        SetPrivateField(endScreen, "_canvasGroup", canvasGroup);
        SetPrivateField(endScreen, "_titleText", title);
        SetPrivateField(endScreen, "_playNowButton", button);
        SetPrivateField(endScreen, "_ctaBridge", ctaBridge);

        return endScreen;
    }

    private static TMP_Text CreateEndScreenText(Transform parent, string name, string text, float fontSize, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI label = textObject.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = fontSize;
        label.color = Color.white;
        label.text = text;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return label;
    }

    private static Button CreatePlayNowButton(Transform parent)
    {
        GameObject buttonObject = new GameObject("PlayNowButton");
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(1f, 0.78f, 0.1f, 1f);
        Button button = buttonObject.AddComponent<Button>();
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.22f, 0.32f);
        rect.anchorMax = new Vector2(0.78f, 0.45f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TMP_Text text = CreateEndScreenText(buttonObject.transform, "Text", "PLAY NOW", 34f, Vector2.zero, Vector2.one);
        text.fontStyle = FontStyles.Bold;
        text.color = new Color(0.12f, 0.08f, 0.02f, 1f);

        return button;
    }

    private static GameObject InstantiateAsset(string path, Transform parent, string name)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        if (asset == null)
            throw new InvalidOperationException("Asset not found: " + path);

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        instance.name = name;
        instance.transform.SetParent(parent);
        return instance;
    }

    private static void ApplyTexture(GameObject target, string texturePath)
    {
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);

        if (texture == null)
            return;

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        for (int i = 0; i < renderers.Length; i++)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.mainTexture = texture;
            renderers[i].sharedMaterial = material;
        }
    }

    private static void SetRoute(EnemySlot slot, HeroRoute route)
    {
        SetPrivateField(slot, "_route", route);
    }

    private static void SetBlockers(EnemySlot slot, params EnemySlot[] blockers)
    {
        SetPrivateField(slot, "_blockers", blockers);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

        if (field == null)
            throw new InvalidOperationException("Field not found: " + target.GetType().Name + "." + fieldName);

        field.SetValue(target, value);
    }

    private static GameObject CreateChild(Transform parent, string name)
    {
        GameObject child = new GameObject(name);
        child.transform.SetParent(parent);
        return child;
    }

    private static void DestroyIfExists(string name)
    {
        GameObject gameObject = GameObject.Find(name);

        if (gameObject != null)
            UnityEngine.Object.DestroyImmediate(gameObject);
    }

    private static Material CreateBadgeMaterial(BadgeColor color)
    {
        Material material = new Material(Shader.Find("Unlit/Color"));

        switch (color)
        {
            case BadgeColor.Blue:
                material.color = new Color(0.05f, 0.45f, 1f, 1f);
                break;

            case BadgeColor.Green:
                material.color = new Color(0.1f, 0.85f, 0.18f, 1f);
                break;

            default:
                material.color = new Color(1f, 0.08f, 0.04f, 1f);
                break;
        }

        return material;
    }

    private enum BadgeColor
    {
        Blue,
        Red,
        Green
    }
}
