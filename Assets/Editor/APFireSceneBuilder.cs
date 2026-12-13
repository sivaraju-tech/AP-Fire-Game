using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class APFireSceneBuilder
{
    [MenuItem("Tools/Build AP Fire Scene")]
    public static void Build()
    {
        BuildScene(true);
    }

    public static void BuildScene(bool showDialog)
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");

        // Project settings
        PlayerSettings.productName = "AP FIRE GAME";
        PlayerSettings.companyName = "Sivaraju";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.sivaraju.apfiregame");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var cam = Camera.main;
        cam.farClipPlane = 5000f;

        var green = MakeMat("AP_Ground", new Color(0.25f, 0.55f, 0.25f), false);
        var red = MakeMat("AP_Enemy", new Color(0.85f, 0.15f, 0.15f), false);
        var zoneMat = MakeMat("AP_Zone", new Color(0.2f, 0.5f, 1f, 0.2f), true);

        // Start location (Guntur)
        Vector3 start = APDistricts.ToWorld(16.31f, 80.44f);

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        UnityEngine.Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.transform.position = start + new Vector3(0, 2, -10);
        var cc = player.AddComponent<CharacterController>();
        var health = player.AddComponent<Health>();
        var pc = player.AddComponent<PlayerController>();
        var weapon = player.AddComponent<Weapon>();
        pc.weapon = weapon;

        var pivot = new GameObject("CameraPivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0, 0.7f, 0);
        cam.transform.SetParent(pivot.transform, false);
        cam.transform.localPosition = new Vector3(0.6f, 0.5f, -3.5f);
        cam.transform.localRotation = Quaternion.identity;
        pc.cameraPivot = pivot.transform;
        weapon.cam = cam;

        // Map manager
        var gm = new GameObject("GameManager");
        var battle = gm.AddComponent<BattleManager>();
        battle.enemiesRemaining = 8;
        var map = gm.AddComponent<APMapManager>();
        map.player = player.transform;
        map.startDistrict = "Guntur";
        map.groundMaterial = green;

        // Enemy bots
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 2f / 8f;
            var d = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            d.name = "Enemy_" + i;
            UnityEngine.Object.DestroyImmediate(d.GetComponent<CapsuleCollider>());
            d.transform.position = start + new Vector3(Mathf.Cos(a) * 25f, 1f, Mathf.Sin(a) * 25f);
            d.GetComponent<Renderer>().sharedMaterial = red;
            var enemyHealth = d.AddComponent<Health>();
            d.AddComponent<DestroyOnDeath>();
            var ai = d.AddComponent<EnemyAI>();   // also adds CharacterController
            ai.target = player.transform;
            ai.battle = battle;
            // FIX: persistent listener, so it is saved inside the scene
            UnityEventTools.AddPersistentListener(enemyHealth.onDeath, battle.OnEnemyDied);
        }
        UnityEventTools.AddPersistentListener(health.onDeath, battle.OnPlayerDied);

        // Safe zone
        var zoneObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        zoneObj.name = "SafeZoneVisual";
        UnityEngine.Object.DestroyImmediate(zoneObj.GetComponent<Collider>());
        zoneObj.GetComponent<Renderer>().sharedMaterial = zoneMat;
        zoneObj.transform.position = start;
        var zone = gm.AddComponent<SafeZone>();
        zone.visual = zoneObj.transform;
        zone.startRadius = 300f;
        zone.stageRadii = new float[] { 180f, 90f, 40f, 10f };
        zoneObj.transform.SetParent(null);
        gm.transform.position = start;

        // UI
        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var esGO = new GameObject("EventSystem", typeof(EventSystem));
        var newModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (newModule != null) esGO.AddComponent(newModule); else esGO.AddComponent<StandaloneInputModule>();

        var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        // Look pad (right half), created first so buttons sit on top
        var lookRt = MakeRect("LookPad", canvasGO.transform);
        lookRt.anchorMin = new Vector2(0.4f, 0); lookRt.anchorMax = new Vector2(1, 1);
        lookRt.offsetMin = lookRt.offsetMax = Vector2.zero;
        var lookImg = lookRt.gameObject.AddComponent<Image>(); lookImg.color = new Color(0, 0, 0, 0);
        var look = lookRt.gameObject.AddComponent<TouchLook>();
        pc.look = look;

        // Joystick
        var bg = MakeRect("Joystick", canvasGO.transform);
        bg.anchorMin = bg.anchorMax = Vector2.zero;
        bg.anchoredPosition = new Vector2(280, 280); bg.sizeDelta = new Vector2(320, 320);
        var bgImg = bg.gameObject.AddComponent<Image>(); bgImg.sprite = knob; bgImg.color = new Color(1, 1, 1, 0.25f);
        var handle = MakeRect("Handle", bg);
        handle.sizeDelta = new Vector2(130, 130);
        var hImg = handle.gameObject.AddComponent<Image>(); hImg.sprite = knob; hImg.color = new Color(1, 1, 1, 0.7f); hImg.raycastTarget = false;
        var joy = bg.gameObject.AddComponent<VirtualJoystick>();
        joy.background = bg; joy.handle = handle; joy.radius = 160f;
        pc.joystick = joy;

        // Buttons
        var fire = MakeButton("FireButton", "FIRE", canvasGO.transform, knob, new Vector2(-260, 320), 240, new Color(0.9f, 0.1f, 0.1f, 0.85f));
        UnityEventTools.AddPersistentListener(fire.onClick, weapon.Fire);
        var reload = MakeButton("ReloadButton", "RELOAD", canvasGO.transform, knob, new Vector2(-520, 160), 160, new Color(0.2f, 0.4f, 0.9f, 0.85f));
        UnityEventTools.AddPersistentListener(reload.onClick, weapon.Reload);

        // Crosshair
        var ch = MakeRect("Crosshair", canvasGO.transform);
        ch.sizeDelta = new Vector2(14, 14);
        var chImg = ch.gameObject.AddComponent<Image>(); chImg.sprite = knob; chImg.color = Color.white; chImg.raycastTarget = false;

        // HUD text
        var hudRt = MakeRect("HUD", canvasGO.transform);
        hudRt.anchorMin = hudRt.anchorMax = new Vector2(0, 1); hudRt.pivot = new Vector2(0, 1);
        hudRt.anchoredPosition = new Vector2(40, -40); hudRt.sizeDelta = new Vector2(500, 200);
        var hudText = hudRt.gameObject.AddComponent<Text>();
        hudText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hudText.fontSize = 44; hudText.color = Color.white; hudText.raycastTarget = false;
        var hud = canvasGO.AddComponent<HUD>();
        hud.health = health; hud.weapon = weapon; hud.zone = zone; hud.text = hudText;
        hud.battle = battle;

        var restart = MakeButton("RestartButton", "PLAY AGAIN", canvasGO.transform, knob,
            new Vector2(-260, 320), 240, new Color(0.1f, 0.65f, 0.2f, 0.95f));
        UnityEventTools.AddPersistentListener(restart.onClick, battle.Restart);
        restart.gameObject.SetActive(false);
        hud.restartButton = restart.gameObject;

        string path = "Assets/Scenes/APFire.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("AP FIRE scene built. Press Play!");
        if (showDialog)
            EditorUtility.DisplayDialog("AP FIRE GAME", "Scene ready! Press Play to test.\nFor phone: File > Build Profiles > Android > Build And Run.", "OK");
    }

    static RectTransform MakeRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static Button MakeButton(string name, string label, Transform parent, Sprite sprite, Vector2 pos, float size, Color col)
    {
        var rt = MakeRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, size);
        var img = rt.gameObject.AddComponent<Image>(); img.sprite = sprite; img.color = col;
        var btn = rt.gameObject.AddComponent<Button>(); btn.targetGraphic = img;
        var t = MakeRect("Label", rt);
        t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
        var txt = t.gameObject.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.text = label; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white;
        txt.fontSize = (int)(size * 0.2f); txt.raycastTarget = false;
        return btn;
    }

    static Material MakeMat(string name, Color c, bool transparent)
    {
        var sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        var m = new Material(sh);
        m.SetColor("_BaseColor", c); m.SetColor("_Color", c);
        if (transparent)
        {
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
        }
        string p = "Assets/Materials/" + name + ".mat";
        AssetDatabase.DeleteAsset(p);
        AssetDatabase.CreateAsset(m, p);
        return m;
    }
}
