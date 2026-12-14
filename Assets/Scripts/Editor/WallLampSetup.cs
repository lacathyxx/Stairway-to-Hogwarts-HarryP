using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class WallLampSetup
{
    const string ModelFolder = "Assets/Models/WallLamp";
    const string ModelPath = ModelFolder + "/WallLamp.fbx";
    const string MaterialFolder = "Assets/Materials/WallLamp";
    const string PrefabPath = "Assets/Prefabs/Wall_Lamp.prefab";
    const string GroupName = "Tower_WallLamps";
    const float Scale = 0.8f;
    const float LampHeight = 1.34f;

    struct Lamp
    {
        public char wall;
        public float u, y;
        public bool light;
        public Lamp(char wall, float u, float y, bool light) { this.wall = wall; this.u = u; this.y = y; this.light = light; }
    }

    static readonly Lamp[] Lamps =
    {
        new Lamp('S', 5f, 1.9f, true), new Lamp('S', 10.5f, 1.9f, false),
        new Lamp('N', 5f, 1.9f, false), new Lamp('N', 15f, 1.9f, true),
        new Lamp('W', 7f, 1.9f, true), new Lamp('W', 13f, 1.9f, false),
        new Lamp('E', 7f, 1.9f, false), new Lamp('E', 13f, 1.9f, true),

        new Lamp('S', 4f, 5.9f, true), new Lamp('S', 10f, 5.9f, false), new Lamp('S', 16f, 5.9f, true),
        new Lamp('N', 10f, 5.9f, false), new Lamp('W', 10f, 5.9f, true), new Lamp('E', 10f, 5.9f, false),

        new Lamp('W', 4f, 9.9f, true), new Lamp('N', 15f, 9.9f, false),
        new Lamp('E', 9f, 9.9f, true), new Lamp('S', 4f, 9.9f, false),

        new Lamp('S', 15f, 13.9f, true), new Lamp('N', 12f, 13.9f, false),
        new Lamp('W', 4f, 13.9f, false), new Lamp('E', 13f, 13.9f, true),

        new Lamp('W', 10f, 17.9f, false), new Lamp('E', 3f, 17.9f, true),
        new Lamp('E', 15f, 21.9f, false), new Lamp('W', 17f, 21.9f, false),
        new Lamp('S', 10f, 25.9f, false)
    };

    public static List<Vector4> PortraitZones(char wall)
    {
        var zones = new List<Vector4>();
        foreach (var l in Lamps)
            if (l.wall == wall) zones.Add(new Vector4(l.u - 0.4f, l.u + 0.4f, l.y - 0.2f, l.y + LampHeight + 0.2f));
        return zones;
    }

    [MenuItem("Tools/Stairway/Setup Wall Lamps")]
    public static void Setup()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath) == null)
        {
            Debug.LogError("Lamp model not found at " + ModelPath);
            return;
        }
        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/Materials", "WallLamp");

        ConfigureImport();
        var body = BodyMaterial();
        var glass = GlowMaterial("M_LampGlass", new Color(1f, 0.82f, 0.5f), 1.6f);
        var bulb = GlowMaterial("M_LampBulb", new Color(1f, 0.78f, 0.45f), 5f);
        var prefab = BuildPrefab(body, glass, bulb);

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Setup Wall Lamps");

        int i = 0;
        foreach (var l in Lamps)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, group.transform);
            go.name = $"Wall_Lamp_{l.wall}_{i++}";
            switch (l.wall)
            {
                case 'S': go.transform.SetPositionAndRotation(new Vector3(l.u, l.y, 0.2f), Quaternion.identity); break;
                case 'N': go.transform.SetPositionAndRotation(new Vector3(l.u, l.y, 19.8f), Quaternion.Euler(0f, 180f, 0f)); break;
                case 'W': go.transform.SetPositionAndRotation(new Vector3(0.2f, l.y, l.u), Quaternion.Euler(0f, 90f, 0f)); break;
                default: go.transform.SetPositionAndRotation(new Vector3(19.8f, l.y, l.u), Quaternion.Euler(0f, -90f, 0f)); break;
            }
            var light = go.GetComponentInChildren<Light>(true);
            if (light != null)
            {
                light.enabled = l.light;
                var flicker = light.GetComponent<FireFlicker>();
                if (flicker != null) flicker.enabled = l.light;
            }
        }

        DarkenScene();
        AssetDatabase.SaveAssets();
        PortraitWallBuilder.Build();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log($"Placed {Lamps.Length} wall lamps.");
    }

    static void ConfigureImport()
    {
        var imp = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
        if (imp.materialImportMode != ModelImporterMaterialImportMode.None || imp.globalScale != 1f)
        {
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            imp.globalScale = 1f;
            imp.SaveAndReimport();
        }
        SetTexture(ModelFolder + "/WallLamp_Normal.png", true, TextureImporterType.NormalMap);
        SetTexture(ModelFolder + "/WallLamp_MetallicSmoothness.png", false, TextureImporterType.Default);
        SetTexture(ModelFolder + "/WallLamp_Color.png", true, TextureImporterType.Default);
    }

    static void SetTexture(string path, bool srgb, TextureImporterType type)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp == null) return;
        imp.textureType = type;
        imp.sRGBTexture = srgb;
        imp.maxTextureSize = 512;
        imp.SaveAndReimport();
    }

    static Material LoadOrCreate(string name)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        return mat;
    }

    static Material BodyMaterial()
    {
        var mat = LoadOrCreate("M_WallLamp");
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ModelFolder + "/WallLamp_Color.png"));
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ModelFolder + "/WallLamp_Normal.png"));
        mat.EnableKeyword("_NORMALMAP");
        mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ModelFolder + "/WallLamp_MetallicSmoothness.png"));
        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
        mat.SetFloat("_Smoothness", 1f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material GlowMaterial(string name, Color color, float intensity)
    {
        var mat = LoadOrCreate(name);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.9f);
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        mat.SetColor("_EmissionColor", color * intensity);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static GameObject BuildPrefab(Material body, Material glass, Material bulb)
    {
        var root = new GameObject("Wall_Lamp");
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath));
        model.name = "Model";
        model.transform.SetParent(root.transform, false);
        model.transform.localScale = Vector3.one * Scale;

        Renderer glassRenderer = null, bulbRenderer = null;
        foreach (var r in model.GetComponentsInChildren<Renderer>())
        {
            string n = r.gameObject.name;
            if (n.Contains("Glass")) { r.sharedMaterial = glass; glassRenderer = r; }
            else if (n.Contains("Bulb")) { r.sharedMaterial = bulb; bulbRenderer = r; }
            else r.sharedMaterial = body;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        var b = TotalBounds(model);
        if (b.size.x > b.size.z) model.transform.Rotate(0f, 90f, 0f, Space.World);
        b = TotalBounds(model);
        var head = glassRenderer != null ? glassRenderer.bounds.center : b.center;
        if (head.z < b.center.z) model.transform.Rotate(0f, 180f, 0f, Space.World);
        b = TotalBounds(model);
        model.transform.position -= new Vector3(b.center.x, b.min.y, b.min.z);

        var lightGo = new GameObject("LampLight");
        lightGo.transform.SetParent(root.transform, false);
        var bulbCenter = bulbRenderer != null ? bulbRenderer.bounds.center : (glassRenderer != null ? glassRenderer.bounds.center : TotalBounds(model).center);
        lightGo.transform.position = bulbCenter;
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.72f, 0.42f);
        light.range = 9f;
        light.intensity = 2f;
        light.shadows = LightShadows.None;
        var flicker = lightGo.AddComponent<FireFlicker>();
        flicker.enabled = true;

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static Bounds TotalBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static void DarkenScene()
    {
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (l.type != LightType.Directional) continue;
            Undo.RecordObject(l.gameObject, "Setup Wall Lamps");
            l.gameObject.SetActive(false);
        }
        RenderSettings.sun = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.035f, 0.035f, 0.045f);
        RenderSettings.reflectionIntensity = 0.15f;

        var assets = new List<RenderPipelineAsset> { GraphicsSettings.defaultRenderPipeline };
        for (int i = 0; i < QualitySettings.names.Length; i++)
            assets.Add(QualitySettings.GetRenderPipelineAssetAt(i));
        foreach (var a in assets)
        {
            if (a is UniversalRenderPipelineAsset urp)
            {
                urp.maxAdditionalLightsCount = 8;
                EditorUtility.SetDirty(urp);
            }
        }
    }
}
