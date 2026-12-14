using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PortraitWallBuilder
{
    const string PortraitFolder = "Assets/Texture/Portraits";
    const string MaterialFolder = "Assets/Materials/Portraits";
    const string MeshFolder = "Assets/Models/Generated/Portraits";
    const string GroupName = "Tower_Portraits";
    const string SeedKey = "Stairway_PortraitSeed";

    const float TowerMin = 0.2f;
    const float TowerMax = 19.8f;
    const float WallTop = UpperTowerBuilder.PortraitTop;
    const float WallBottom = 0.4f;
    const float FromWall = 0.005f;
    const float Gap = 0.05f;
    const float CornerMargin = 0.1f;
    const float BigHeight = 1.9f;
    const float SmallHeight = 0.4f;
    const int AttemptsPerWall = 90000;
    const float BandHeight = 4f;

    struct Zone
    {
        public float u0, u1, y0, y1;
        public Zone(float u0, float u1, float y0, float y1) { this.u0 = u0; this.u1 = u1; this.y0 = y0; this.y1 = y1; }
        public bool Overlaps(Rect r) => r.xMin < u1 && r.xMax > u0 && r.yMin < y1 && r.yMax > y0;
    }

    struct FrameStyle
    {
        public float[] widths;
        public float[] depths;
        public int[] mats;
        public FrameStyle(float[] widths, float[] depths, int[] mats) { this.widths = widths; this.depths = depths; this.mats = mats; }
    }

    static readonly FrameStyle[] Styles =
    {
        new FrameStyle(new[] { 0.05f, 0.035f, 0.02f }, new[] { 0.06f, 0.09f, 0.05f }, new[] { 0, 1, 0 }),
        new FrameStyle(new[] { 0.08f, 0.015f }, new[] { 0.07f, 0.05f }, new[] { 2, 0 }),
        new FrameStyle(new[] { 0.05f, 0.02f, 0.012f }, new[] { 0.06f, 0.08f, 0.05f }, new[] { 3, 0, 3 }),
        new FrameStyle(new[] { 0.03f, 0.08f, 0.02f }, new[] { 0.05f, 0.1f, 0.07f }, new[] { 1, 0, 1 }),
        new FrameStyle(new[] { 0.045f, 0.02f }, new[] { 0.06f, 0.045f }, new[] { 4, 1 }),
        new FrameStyle(new[] { 0.02f, 0.06f, 0.025f, 0.01f }, new[] { 0.08f, 0.06f, 0.09f, 0.05f }, new[] { 0, 1, 0, 1 })
    };

    enum Wall { South, North, West, East }

    [MenuItem("Tools/Stairway/Build Portrait Wall")]
    public static void Build() => BuildWithSeed(EditorPrefs.GetInt(SeedKey, 1234));

    [MenuItem("Tools/Stairway/Shuffle Portrait Wall")]
    public static void Shuffle()
    {
        int seed = EditorPrefs.GetInt(SeedKey, 1234) + 1;
        EditorPrefs.SetInt(SeedKey, seed);
        BuildWithSeed(seed);
    }

    static void BuildWithSeed(int seed)
    {
        var textures = LoadTextures();
        if (textures.Count == 0)
        {
            Debug.LogError("No pictures found in " + PortraitFolder);
            return;
        }

        EnsureFolder("Assets/Materials", "Portraits");
        EnsureFolder("Assets/Models", "Generated");
        EnsureFolder("Assets/Models/Generated", "Portraits");

        foreach (var stale in AssetDatabase.FindAssets("t:Mesh", new[] { MeshFolder }))
            AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(stale));
        var atlasMat = AtlasMaterial(textures, out var rects);
        var frameMats = new[]
        {
            SimpleMaterial("M_Frame_Gold", new Color(0.62f, 0.46f, 0.18f), 0.85f, 0.45f),
            SimpleMaterial("M_Frame_DarkGold", new Color(0.36f, 0.26f, 0.1f), 0.8f, 0.35f),
            SimpleMaterial("M_Frame_DarkWood", new Color(0.16f, 0.09f, 0.05f), 0f, 0.3f),
            SimpleMaterial("M_Frame_Black", new Color(0.04f, 0.035f, 0.03f), 0f, 0.4f),
            SimpleMaterial("M_Frame_RedWood", new Color(0.3f, 0.12f, 0.07f), 0f, 0.35f)
        };

        var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var canvasGroups = new Dictionary<int, CanvasMesh>();
        var frameGroups = new Dictionary<int, List<CombineInstance>>();

        var rng = new System.Random(seed);
        int total = 0;
        foreach (Wall wall in System.Enum.GetValues(typeof(Wall)))
        {
            var placed = new List<Rect>();
            var zones = Exclusions(wall);
            for (int i = 0; i < AttemptsPerWall; i++)
            {
                float progress = (float)i / AttemptsPerWall;
                float maxH = Mathf.Lerp(BigHeight, SmallHeight, Mathf.Sqrt(progress));
                float h = Mathf.Lerp(SmallHeight, maxH, (float)rng.NextDouble());
                int t = rng.Next(textures.Count);
                float aspect = (float)textures[t].width / textures[t].height;
                float w = Mathf.Clamp(h * aspect, 0.3f, 2.8f);
                float x0, y0;
                if (placed.Count > 0 && rng.NextDouble() < 0.85)
                {
                    var a = placed[rng.Next(placed.Count)];
                    switch (rng.Next(4))
                    {
                        case 0: x0 = a.xMax + Gap; y0 = a.y + (a.height - h) * (float)rng.NextDouble(); break;
                        case 1: x0 = a.x - Gap - w; y0 = a.y + (a.height - h) * (float)rng.NextDouble(); break;
                        case 2: y0 = a.yMax + Gap; x0 = a.x + (a.width - w) * (float)rng.NextDouble(); break;
                        default: y0 = a.y - Gap - h; x0 = a.x + (a.width - w) * (float)rng.NextDouble(); break;
                    }
                }
                else
                {
                    x0 = Mathf.Lerp(TowerMin + CornerMargin, TowerMax - CornerMargin - w, (float)rng.NextDouble());
                    y0 = Mathf.Lerp(WallBottom, WallTop - h, (float)rng.NextDouble());
                }
                if (x0 < TowerMin + CornerMargin || x0 + w > TowerMax - CornerMargin || y0 < WallBottom || y0 + h > WallTop) continue;
                var rect = new Rect(x0, y0, w, h);
                float u = rect.center.x;
                float y = rect.center.y;
                if (zones.Any(z => z.Overlaps(rect))) continue;
                var padded = new Rect(rect.x - Gap + 0.001f, rect.y - Gap + 0.001f, rect.width + Gap * 2f - 0.002f, rect.height + Gap * 2f - 0.002f);
                bool hit = false;
                for (int p = 0; p < placed.Count; p++)
                {
                    if (placed[p].Overlaps(padded)) { hit = true; break; }
                }
                if (hit) continue;
                placed.Add(rect);
                int key = (int)wall * 100 + Mathf.FloorToInt(y / BandHeight);
                if (!canvasGroups.ContainsKey(key)) canvasGroups[key] = new CanvasMesh();
                AddPainting(RootMatrix(wall, u, y), w, h, Styles[rng.Next(Styles.Length)], cube, canvasGroups[key], rects[t], frameGroups, key);
                total++;
            }
        }

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Build Portrait Wall");
        group.isStatic = true;

        foreach (var kv in canvasGroups)
            CreateMesh(group.transform, $"Canvas_{(Wall)(kv.Key / 100)}_{kv.Key % 100}", kv.Value.ToMesh(), atlasMat);
        foreach (var kv in frameGroups)
        {
            int key = kv.Key / 10;
            var mat = frameMats[kv.Key % 10];
            CreateCombined(group.transform, $"Frames_{mat.name.Replace("M_Frame_", "")}_{(Wall)(key / 100)}_{key % 100}", kv.Value, mat);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log($"Placed {total} portraits (seed {seed}).");
    }

    static Matrix4x4 RootMatrix(Wall wall, float u, float y)
    {
        switch (wall)
        {
            case Wall.South: return Matrix4x4.TRS(new Vector3(u, y, TowerMin + FromWall), Quaternion.Euler(0f, 180f, 0f), Vector3.one);
            case Wall.North: return Matrix4x4.TRS(new Vector3(u, y, TowerMax - FromWall), Quaternion.identity, Vector3.one);
            case Wall.West: return Matrix4x4.TRS(new Vector3(TowerMin + FromWall, y, u), Quaternion.Euler(0f, -90f, 0f), Vector3.one);
            default: return Matrix4x4.TRS(new Vector3(TowerMax - FromWall, y, u), Quaternion.Euler(0f, 90f, 0f), Vector3.one);
        }
    }

    class CanvasMesh
    {
        public List<Vector3> v = new List<Vector3>();
        public List<Vector3> n = new List<Vector3>();
        public List<Vector2> uv = new List<Vector2>();
        public List<int> t = new List<int>();

        public void AddQuad(Matrix4x4 m, float w, float h, float z, Rect r)
        {
            int i = v.Count;
            v.Add(m.MultiplyPoint3x4(new Vector3(-w / 2f, -h / 2f, z)));
            v.Add(m.MultiplyPoint3x4(new Vector3(-w / 2f, h / 2f, z)));
            v.Add(m.MultiplyPoint3x4(new Vector3(w / 2f, h / 2f, z)));
            v.Add(m.MultiplyPoint3x4(new Vector3(w / 2f, -h / 2f, z)));
            var normal = m.MultiplyVector(Vector3.back).normalized;
            for (int k = 0; k < 4; k++) n.Add(normal);
            uv.Add(new Vector2(r.xMin, r.yMin));
            uv.Add(new Vector2(r.xMin, r.yMax));
            uv.Add(new Vector2(r.xMax, r.yMax));
            uv.Add(new Vector2(r.xMax, r.yMin));
            t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
        }

        public Mesh ToMesh()
        {
            var mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    static void AddPainting(Matrix4x4 m, float w, float h, FrameStyle style,
        Mesh cube, CanvasMesh canvas, Rect uvRect, Dictionary<int, List<CombineInstance>> frameGroups, int key)
    {
        float scale = Mathf.Clamp(Mathf.Min(w, h) / 1.2f, 0.6f, 1.3f);

        float ow = w, oh = h;
        for (int i = 0; i < style.widths.Length; i++)
        {
            float b = style.widths[i] * scale;
            float d = style.depths[i];
            float z = -d / 2f;
            int fk = key * 10 + style.mats[i];
            if (!frameGroups.TryGetValue(fk, out var list)) frameGroups[fk] = list = new List<CombineInstance>();
            Box(list, cube, m, new Vector3(0f, oh / 2f - b / 2f, z), new Vector3(ow, b, d));
            Box(list, cube, m, new Vector3(0f, -oh / 2f + b / 2f, z), new Vector3(ow, b, d));
            Box(list, cube, m, new Vector3(-ow / 2f + b / 2f, 0f, z), new Vector3(b, oh - b * 2f, d));
            Box(list, cube, m, new Vector3(ow / 2f - b / 2f, 0f, z), new Vector3(b, oh - b * 2f, d));
            ow -= b * 2f;
            oh -= b * 2f;
        }

        canvas.AddQuad(m, ow + 0.01f, oh + 0.01f, -0.02f, uvRect);
    }

    static void Box(List<CombineInstance> list, Mesh cube, Matrix4x4 m, Vector3 pos, Vector3 size)
    {
        list.Add(new CombineInstance { mesh = cube, transform = m * Matrix4x4.TRS(pos, Quaternion.identity, size) });
    }

    static void CreateCombined(Transform parent, string name, List<CombineInstance> parts, Material mat)
    {
        if (parts.Count == 0) return;
        var mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        mesh.RecalculateBounds();
        CreateMesh(parent, name, mesh, mat);
    }

    static void CreateMesh(Transform parent, string name, Mesh mesh, Material mat)
    {
        mesh.name = name;
        string path = $"{MeshFolder}/{name}.asset";
        AssetDatabase.CreateAsset(mesh, path);
        EditorUtility.SetDirty(mesh);

        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        go.isStatic = true;
    }

    static List<Zone> Exclusions(Wall wall)
    {
        var z = new List<Zone>();
        switch (wall)
        {
            case Wall.South:
                z.Add(new Zone(13.8f, 16.2f, 0f, 3.3f));
                z.Add(new Zone(0f, 20f, 3.4f, 4.5f));
                break;
            case Wall.North:
                z.Add(new Zone(7.6f, 12.4f, 7.5f, 8.4f));
                z.Add(new Zone(7.8f, 10.2f, 8f, 11f));
                z.Add(new Zone(15.6f, 20f, 11.5f, 12.4f));
                z.Add(new Zone(17.8f, 20f, 12f, 15f));
                break;
            case Wall.West:
                z.Add(new Zone(13.6f, 20f, 7.5f, 8.4f));
                break;
            case Wall.East:
                z.Add(new Zone(13.6f, 18.4f, 7.5f, 8.4f));
                z.Add(new Zone(5.6f, 10.4f, 11.5f, 12.4f));
                z.Add(new Zone(15.6f, 20f, 11.5f, 12.4f));
                break;
        }
        char key = wall == Wall.South ? 'S' : wall == Wall.North ? 'N' : wall == Wall.West ? 'W' : 'E';
        foreach (var v in UpperTowerBuilder.PortraitZones(key)) z.Add(new Zone(v.x, v.y, v.z, v.w));
        foreach (var v in WallLampSetup.PortraitZones(key)) z.Add(new Zone(v.x, v.y, v.z, v.w));
        foreach (var v in GroundFloorDecor.PortraitZones(key)) z.Add(new Zone(v.x, v.y, v.z, v.w));
        return z;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    static List<Texture2D> LoadTextures()
    {
        if (!AssetDatabase.IsValidFolder(PortraitFolder)) return new List<Texture2D>();
        var list = new List<Texture2D>();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { PortraitFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            if (imp != null && (imp.maxTextureSize != 512 || imp.npotScale != TextureImporterNPOTScale.None || !imp.isReadable || imp.textureCompression != TextureImporterCompression.Uncompressed))
            {
                imp.maxTextureSize = 512;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.isReadable = true;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null) list.Add(tex);
        }
        return list;
    }

    static Material AtlasMaterial(List<Texture2D> textures, out Rect[] rects)
    {
        EnsureFolder("Assets/Texture", "Generated");
        var atlas = new Texture2D(2048, 2048, TextureFormat.RGBA32, false);
        rects = atlas.PackTextures(textures.ToArray(), 4, 2048, false);
        string texPath = "Assets/Texture/Generated/T_PortraitAtlas.png";
        System.IO.File.WriteAllBytes(texPath, atlas.EncodeToPNG());
        Object.DestroyImmediate(atlas);
        AssetDatabase.ImportAsset(texPath);
        var imp = (TextureImporter)AssetImporter.GetAtPath(texPath);
        imp.maxTextureSize = 2048;
        imp.wrapMode = TextureWrapMode.Clamp;
        imp.mipmapEnabled = true;
        imp.SaveAndReimport();

        string path = $"{MaterialFolder}/M_PortraitAtlas.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
        mat.SetColor("_BaseColor", new Color(0.9f, 0.84f, 0.72f));
        mat.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material CanvasMaterial(Texture2D tex)
    {
        string path = $"{MaterialFolder}/M_Portrait_{tex.name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", new Color(0.9f, 0.84f, 0.72f));
        mat.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material SimpleMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
