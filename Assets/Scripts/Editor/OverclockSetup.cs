using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tools > Overclock > Run Full Setup: creates the enemy/wave assets, wires the battle, Dead and
// Title scenes, and sets the build order. Only creates what's missing, so it's safe to re-run.
public static class OverclockSetup
{
    private const string ArtDir = "Assets/Art/Placeholders";
    private const string EnemyDir = "Assets/Data/Enemies";
    private const string WaveDir = "Assets/Data/Waves";
    private const string BattleScenePath = "Assets/Scenes/SampleScene.unity";
    private const string DeadScenePath = "Assets/Scenes/Dead.unity";
    private const string TitleScenePath = "Assets/Scenes/Title.unity";

    private static TMP_FontAsset uiFont;

    private enum Shape { Box, Circle, Diamond, Ellipse, Window, Tall, Triangle }

    private class EnemySpec
    {
        public string name; public int hp; public int atk;
        public EnemyAbilityType ability; public int value;
        public int heat; public int armor; public bool boss;
        public bool glitch; public bool bonded;
        public Shape shape; public Color color; public int px;
    }

    // Wave 1 stats; EnemyView scales them up for later waves.
    private static readonly EnemySpec[] Specs =
    {
        new() { name = "Desktop Turret",   hp = 6,  atk = 2, shape = Shape.Box,      color = new Color(0.60f, 0.65f, 0.70f), px = 320 },
        new() { name = "Dust Bunny",       hp = 5,  atk = 2, ability = EnemyAbilityType.ClogCooling,   shape = Shape.Circle,  color = new Color(0.78f, 0.72f, 0.62f), px = 300 },
        new() { name = "Fan Drone",        hp = 5,  atk = 2, shape = Shape.Diamond,  color = new Color(0.30f, 0.80f, 0.90f), px = 320 },
        new() { name = "Pop-up Virus",     hp = 2,  atk = 1, glitch = true,          shape = Shape.Window,  color = new Color(0.92f, 0.92f, 0.96f), px = 280 },
        new() { name = "Soldering Beetle", hp = 7,  atk = 2, heat = 10,              shape = Shape.Ellipse, color = new Color(1.00f, 0.50f, 0.10f), px = 320 },
        new() { name = "Surge Protector",  hp = 8,  atk = 0, ability = EnemyAbilityType.ShieldAllies,  value = 3, shape = Shape.Tall,     color = new Color(1.00f, 0.88f, 0.20f), px = 340 },
        new() { name = "Giant Robot",      hp = 16, atk = 3, ability = EnemyAbilityType.PiercingCombo, value = 2, armor = 5, bonded = true, shape = Shape.Box, color = new Color(0.35f, 0.45f, 0.75f), px = 420 },
        new() { name = "Tiana",            hp = 10, atk = 2, ability = EnemyAbilityType.HealAllies,    value = 3, bonded = true, shape = Shape.Triangle, color = new Color(1.00f, 0.50f, 0.80f), px = 400 },
        new() { name = "anSON",            hp = 45, atk = 3, boss = true,            shape = Shape.Diamond, color = new Color(0.55f, 0.20f, 0.85f), px = 520 },
    };

    private class WaveSpec { public string file; public string title; public string[] enemies; }

    private static readonly WaveSpec[] Waves =
    {
        new() { file = "Wave 01", title = "Boot Up",              enemies = new[] { "Desktop Turret", "Desktop Turret" } },
        new() { file = "Wave 02", title = "Dust Storm",           enemies = new[] { "Dust Bunny", "Desktop Turret", "Dust Bunny" } },
        new() { file = "Wave 03", title = "Spin Up",              enemies = new[] { "Fan Drone", "Dust Bunny", "Fan Drone", "Desktop Turret" } },
        new() { file = "Wave 04", title = "Hot Solder",           enemies = new[] { "Soldering Beetle", "Fan Drone", "Soldering Beetle" } },
        new() { file = "Wave 05", title = "Pop-up Storm",         enemies = new[] { "Pop-up Virus", "Pop-up Virus", "Pop-up Virus", "Pop-up Virus", "Pop-up Virus", "Pop-up Virus" } },
        new() { file = "Wave 06", title = "Power Strip",          enemies = new[] { "Surge Protector", "Desktop Turret", "Soldering Beetle" } },
        new() { file = "Wave 07", title = "Heavy Metal (elite)",  enemies = new[] { "Surge Protector", "Giant Robot" } },
        new() { file = "Wave 08", title = "Malware",              enemies = new[] { "Pop-up Virus", "Pop-up Virus", "Pop-up Virus", "Dust Bunny", "Soldering Beetle", "Pop-up Virus", "Pop-up Virus" } },
        new() { file = "Wave 09", title = "Firewall",             enemies = new[] { "Surge Protector", "Giant Robot", "Fan Drone" } },
        new() { file = "Wave 10", title = "Power Couple (elite)", enemies = new[] { "Tiana", "Giant Robot" } },
        new() { file = "Wave 11", title = "anSON",                enemies = new[] { "anSON" } },
    };

    [MenuItem("Tools/Overclock/Run Full Setup")]
    public static void RunFullSetup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        try
        {
            EnsureFolder("Assets/Art");
            EnsureFolder(ArtDir);
            EnsureFolder(WaveDir);

            EditorUtility.DisplayProgressBar("Overclock setup", "Enemies", 0.1f);
            Dictionary<string, EnemyData> enemies = CreateEnemies();

            EditorUtility.DisplayProgressBar("Overclock setup", "Waves", 0.3f);
            List<WaveData> waves = CreateWaves(enemies);

            EditorUtility.DisplayProgressBar("Overclock setup", "Battle scene", 0.5f);
            SetupBattleScene(waves);

            EditorUtility.DisplayProgressBar("Overclock setup", "Game over scene", 0.65f);
            SetupGameOverScene();

            EditorUtility.DisplayProgressBar("Overclock setup", "Title scene", 0.8f);
            SetupTitleScene();

            EditorUtility.DisplayProgressBar("Overclock setup", "Build settings", 0.95f);
            SetupBuildScenes();

            AssetDatabase.SaveAssets();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        EditorSceneManager.OpenScene(TitleScenePath);
        Debug.Log("[Overclock setup] Done. Open the Title scene and press Play.");
        EditorUtility.DisplayDialog("Overclock setup", "Done!\n\nEnemies, 11 waves, Title scene, game over wiring and build order are set up.\nThe Title scene is open: press Play to test.", "OK");
    }

    // Enemies missing from this list, or whose file is gone, get a generated placeholder.
    private static readonly Dictionary<string, string> EnemyArt = new()
    {
        { "Desktop Turret", "Assets/Sprites/Enemies/Desk Computer Turret.png" },
        { "Fan Drone",      "Assets/Sprites/Enemies/Computer Fan Drone.png" },
        { "Giant Robot",    "Assets/Sprites/Enemies/One Armed Giant.png" },
        { "Pop-up Virus",   "Assets/Sprites/Enemies/Pop Up Virus.png" },
        { "anSON",          "Assets/Sprites/Enemies/anSON.png" },
    };

    // Only fills in empty or broken Image references; stats, waves and scenes are left alone.
    [MenuItem("Tools/Overclock/Fix Missing Enemy Sprites")]
    public static void FixMissingEnemySprites()
    {
        EnsureFolder("Assets/Art");
        EnsureFolder(ArtDir);
        int fixedCount = 0;
        foreach (EnemySpec spec in Specs)
        {
            string path = $"{EnemyDir}/{spec.name}.asset";
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
            if (data == null)
            {
                Debug.LogWarning($"[Overclock setup] {path} not found, skipped.");
                continue;
            }

            SerializedObject so = new(data);
            SerializedProperty img = so.FindProperty("<Image>k__BackingField");
            if (img.objectReferenceValue != null) continue; // a deleted sprite reads as null too

            Sprite sprite = FindEnemyArt(spec.name);
            string source = sprite != null ? "team art" : "a placeholder";
            if (sprite == null) sprite = MakePlaceholderSprite(spec);

            img.objectReferenceValue = sprite;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
            fixedCount++;
            Debug.Log($"[Overclock setup] {spec.name}: sprite was missing, now uses {source} ({(sprite != null ? sprite.name : "none")}).", data);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[Overclock setup] Fixed {fixedCount} enemy sprite(s).");
        EditorUtility.DisplayDialog("Overclock setup", $"Fixed {fixedCount} enemy sprite(s). See the Console for details.", "OK");
    }

    private static Sprite FindEnemyArt(string enemyName)
    {
        if (!EnemyArt.TryGetValue(enemyName, out string path)) return null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (asset is Sprite sprite) return sprite;
        }
        return null;
    }

    private static Dictionary<string, EnemyData> CreateEnemies()
    {
        Dictionary<string, EnemyData> result = new();
        foreach (EnemySpec spec in Specs)
        {
            string path = $"{EnemyDir}/{spec.name}.asset";
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<EnemyData>();
                AssetDatabase.CreateAsset(data, path);

                SerializedObject so = new(data);
                so.FindProperty("<Health>k__BackingField").intValue = spec.hp;
                so.FindProperty("<AttackPower>k__BackingField").intValue = spec.atk;
                so.FindProperty("<Ability>k__BackingField").enumValueIndex = (int)spec.ability;
                so.FindProperty("<AbilityValue>k__BackingField").intValue = spec.value;
                so.FindProperty("<HeatPerHit>k__BackingField").intValue = spec.heat;
                so.FindProperty("<StartingArmor>k__BackingField").intValue = spec.armor;
                so.FindProperty("<IsBoss>k__BackingField").boolValue = spec.boss;
                so.FindProperty("<GlitchJitter>k__BackingField").boolValue = spec.glitch;
                so.FindProperty("<Bonded>k__BackingField").boolValue = spec.bonded;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            SerializedObject imgSo = new(data);
            SerializedProperty img = imgSo.FindProperty("<Image>k__BackingField");
            if (img.objectReferenceValue == null)
            {
                Sprite art = FindEnemyArt(spec.name);
                img.objectReferenceValue = art != null ? art : MakePlaceholderSprite(spec);
                imgSo.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorUtility.SetDirty(data);
            result[spec.name] = data;
        }

        SerializedObject boss = new(result["anSON"]);
        SerializedProperty summon = boss.FindProperty("<BossSummon>k__BackingField");
        if (summon.objectReferenceValue == null)
        {
            summon.objectReferenceValue = result["Pop-up Virus"];
            boss.FindProperty("<BossSummonCount>k__BackingField").intValue = 2;
            boss.ApplyModifiedPropertiesWithoutUndo();
        }
        return result;
    }

    private static List<WaveData> CreateWaves(Dictionary<string, EnemyData> enemies)
    {
        List<WaveData> result = new();
        foreach (WaveSpec spec in Waves)
        {
            string path = $"{WaveDir}/{spec.file}.asset";
            WaveData wave = AssetDatabase.LoadAssetAtPath<WaveData>(path);
            if (wave == null)
            {
                wave = ScriptableObject.CreateInstance<WaveData>();
                AssetDatabase.CreateAsset(wave, path);

                SerializedObject so = new(wave);
                so.FindProperty("<Title>k__BackingField").stringValue = spec.title;
                SerializedProperty list = so.FindProperty("<Enemies>k__BackingField");
                list.arraySize = spec.enemies.Length;
                for (int e = 0; e < spec.enemies.Length; e++)
                {
                    list.GetArrayElementAtIndex(e).objectReferenceValue = enemies[spec.enemies[e]];
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(wave);
            }
            result.Add(wave);
        }
        return result;
    }

    private static void SetupBattleScene(List<WaveData> waves)
    {
        Scene scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
        EnemySystem enemySystem = FindInScene<EnemySystem>(scene);
        if (enemySystem == null)
        {
            Debug.LogError("[Overclock setup] No EnemySystem found in SampleScene.");
            return;
        }

        SerializedObject so = new(enemySystem);
        SerializedProperty list = so.FindProperty("waves");
        list.arraySize = waves.Count;
        for (int i = 0; i < waves.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = waves[i];
        so.FindProperty("maxRounds").intValue = waves.Count;

        TMP_Text banner = so.FindProperty("roundBannerText").objectReferenceValue as TMP_Text;
        so.ApplyModifiedProperties();

        if (banner != null)
        {
            uiFont = banner.font;
            Undo.RecordObject(banner, "Banner auto size");
            banner.fontSizeMax = Mathf.Max(banner.fontSize, 36f);
            banner.fontSizeMin = 18f;
            banner.enableAutoSizing = true;
            banner.alignment = TextAlignmentOptions.Center;
            EditorUtility.SetDirty(banner);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void SetupGameOverScene()
    {
        Scene scene = EditorSceneManager.OpenScene(DeadScenePath, OpenSceneMode.Single);
        Canvas canvas = FindInScene<Canvas>(scene);
        if (canvas == null)
        {
            Debug.LogError("[Overclock setup] No Canvas found in Dead scene.");
            return;
        }

        GameOverScreen screen = canvas.GetComponent<GameOverScreen>();
        if (screen == null) screen = Undo.AddComponent<GameOverScreen>(canvas.gameObject);

        TextMeshProUGUI headline = null;
        Button retry = null;
        foreach (TextMeshProUGUI t in FindAllInScene<TextMeshProUGUI>(scene))
        {
            string upper = t.text.ToUpper();
            if (upper.Contains("DIED")) headline = t;
            else if (upper.Contains("RETRY")) retry = t.GetComponentInParent<Button>();
        }
        if (uiFont == null && headline != null) uiFont = headline.font;

        SerializedObject so = new(screen);
        if (headline != null) so.FindProperty("headlineText").objectReferenceValue = headline;

        // The detail line is a smaller copy of the headline placed just under it.
        TextMeshProUGUI detail = so.FindProperty("detailText").objectReferenceValue as TextMeshProUGUI;
        if (detail == null && headline != null)
        {
            GameObject copy = Object.Instantiate(headline.gameObject, headline.transform.parent);
            copy.name = "DetailText";
            Undo.RegisterCreatedObjectUndo(copy, "Detail text");
            detail = copy.GetComponent<TextMeshProUGUI>();
            detail.text = "Reached ...";
            detail.fontSize = Mathf.Max(14f, headline.fontSize * 0.4f);
            detail.enableAutoSizing = false;
            RectTransform hr = headline.rectTransform;
            RectTransform dr = detail.rectTransform;
            dr.anchoredPosition = hr.anchoredPosition - new Vector2(0f, hr.rect.height * 0.6f);
            so.FindProperty("detailText").objectReferenceValue = detail;
        }
        so.ApplyModifiedProperties();

        if (retry != null)
        {
            ReplaceListeners(retry, () => AddListener(retry, screen.RestartGame));

            bool hasMenu = false;
            foreach (TextMeshProUGUI t in FindAllInScene<TextMeshProUGUI>(scene))
            {
                if (t.text.ToUpper() == "MENU") hasMenu = true;
            }
            // MENU is a copy of RETRY placed under it.
            if (!hasMenu)
            {
                GameObject menuGo = Object.Instantiate(retry.gameObject, retry.transform.parent);
                menuGo.name = "Menu";
                Undo.RegisterCreatedObjectUndo(menuGo, "Menu button");
                RectTransform rr = retry.GetComponent<RectTransform>();
                RectTransform mr = menuGo.GetComponent<RectTransform>();
                mr.anchoredPosition = rr.anchoredPosition - new Vector2(0f, rr.rect.height * 1.4f);
                menuGo.GetComponentInChildren<TextMeshProUGUI>().text = "MENU";
                Button menu = menuGo.GetComponent<Button>();
                ReplaceListeners(menu, () => AddListener(menu, screen.BackToTitle));
            }
        }
        else
        {
            Debug.LogWarning("[Overclock setup] Could not find the RETRY button in Dead scene. Wire it to GameOverScreen.RestartGame by hand.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void SetupTitleScene()
    {
        if (File.Exists(TitleScenePath))
        {
            Debug.Log("[Overclock setup] Title scene already exists, leaving it as is.");
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.04f, 0.09f);
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        GameObject canvasGo = new("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.layer = LayerMask.NameToLayer("UI");
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject esGo = new("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        esGo.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

        TextMeshProUGUI title = MakeText(canvasGo.transform, "Title", "OVERCLOCK!", 140f, new Vector2(0f, 220f), new Vector2(1400f, 220f));
        title.color = new Color(1f, 0.35f, 0.2f);
        TextMeshProUGUI tagline = MakeText(canvasGo.transform, "Tagline", "cranked to 11", 48f, new Vector2(0f, 90f), new Vector2(1000f, 80f));
        tagline.color = new Color(1f, 0.85f, 0.6f);

        GameObject logicGo = new("TitleScreen");
        TitleScreen titleScreen = logicGo.AddComponent<TitleScreen>();
        SerializedObject so = new(titleScreen);
        so.FindProperty("titleText").objectReferenceValue = title;
        so.ApplyModifiedPropertiesWithoutUndo();

        Button start = MakeButton(canvasGo.transform, "Start", "START", new Vector2(0f, -120f));
        AddListener(start, titleScreen.StartGame);
        Button quit = MakeButton(canvasGo.transform, "Quit", "QUIT", new Vector2(0f, -260f));
        AddListener(quit, titleScreen.QuitGame);

        EditorSceneManager.SaveScene(scene, TitleScenePath);
    }

    private static TextMeshProUGUI MakeText(Transform parent, string name, string text, float size, Vector2 pos, Vector2 box)
    {
        GameObject go = new(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        RectTransform rt = tmp.rectTransform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        return tmp;
    }

    private static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
    {
        GameObject go = new(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(0.95f, 0.3f, 0.15f);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(420f, 110f);

        TextMeshProUGUI tmp = MakeText(go.transform, "Text", label, 56f, Vector2.zero, Vector2.zero);
        tmp.color = Color.white;
        RectTransform trt = tmp.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.sizeDelta = Vector2.zero;
        return go.GetComponent<Button>();
    }

    private static void SetupBuildScenes()
    {
        string[] order = { TitleScenePath, BattleScenePath, DeadScenePath };
        List<EditorBuildSettingsScene> scenes = new();
        foreach (string p in order) scenes.Add(new EditorBuildSettingsScene(p, true));
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (System.Array.IndexOf(order, s.path) < 0) scenes.Add(s);
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static Sprite MakePlaceholderSprite(EnemySpec spec)
    {
        string path = $"{ArtDir}/{spec.name}.png";
        if (!File.Exists(path))
        {
            int n = spec.px;
            Texture2D tex = new(n, n, TextureFormat.RGBA32, false);
            Color outline = spec.color * 0.45f; outline.a = 1f;
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f;
                    float v = (y + 0.5f) / n * 2f - 1f;
                    Color c = Color.clear;
                    if (Inside(spec.shape, u, v, 0f)) c = Inside(spec.shape, u, v, 0.06f) ? spec.color : outline;
                    if (spec.shape == Shape.Window && c == spec.color && v > 0.45f) c = new Color(0.85f, 0.15f, 0.2f); // pop-up title bar
                    c = Eye(c, u, v, -0.3f, 0.1f);
                    c = Eye(c, u, v, 0.3f, 0.1f);
                    px[y * n + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
        }

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static bool Inside(Shape shape, float u, float v, float inset)
    {
        float r = 0.92f - inset;
        switch (shape)
        {
            case Shape.Box:      return Mathf.Abs(u) < r * 0.85f && Mathf.Abs(v) < r * 0.8f;
            case Shape.Tall:     return Mathf.Abs(u) < r * 0.5f && Mathf.Abs(v) < r;
            case Shape.Window:   return Mathf.Abs(u) < r && Mathf.Abs(v) < r * 0.7f;
            case Shape.Circle:   return u * u + v * v < r * r;
            case Shape.Ellipse:  return (u * u) / (r * r) + (v * v) / (r * r * 0.45f) < 1f;
            case Shape.Diamond:  return Mathf.Abs(u) + Mathf.Abs(v) < r;
            case Shape.Triangle: return v > -r * 0.8f && Mathf.Abs(u) < (r * 0.9f - v) * 0.6f;
        }
        return false;
    }

    private static Color Eye(Color c, float u, float v, float cx, float cy)
    {
        if (c.a <= 0f) return c;
        float d = (u - cx) * (u - cx) + (v - cy) * (v - cy);
        if (d < 0.0036f) return Color.black;
        if (d < 0.0144f) return Color.white;
        return c;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    private static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T found = root.GetComponentInChildren<T>(true);
            if (found != null) return found;
        }
        return null;
    }

    private static List<T> FindAllInScene<T>(Scene scene) where T : Component
    {
        List<T> all = new();
        foreach (GameObject root in scene.GetRootGameObjects()) all.AddRange(root.GetComponentsInChildren<T>(true));
        return all;
    }

    private static void ReplaceListeners(Button button, System.Action addNew)
    {
        Undo.RecordObject(button, "Wire button");
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            UnityEventTools.RemovePersistentListener(button.onClick, i);
        }
        addNew();
        EditorUtility.SetDirty(button);
    }

    private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }
}
