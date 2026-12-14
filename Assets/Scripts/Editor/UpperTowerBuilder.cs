using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class UpperTowerBuilder
{
    public const float TowerTop = 40f;
    public const float PortraitTop = TowerTop - 0.3f;

    const string GroupName = "Tower_Upper";
    const string TemplateWalls = "Tower_Walls_L1";
    const string MeshFolder = "Assets/Models/Generated/UpperTower";
    const string MaterialFolder = "Assets/Materials/UpperTower";

    struct Ledge
    {
        public char wall;
        public float u0, u1, depth, y;
        public Ledge(char wall, float u0, float u1, float depth, float y) { this.wall = wall; this.u0 = u0; this.u1 = u1; this.depth = depth; this.y = y; }
    }

    struct Flight
    {
        public Vector2 p0, p1;
        public float y0, y1, width;
        public Flight(Vector2 p0, float y0, Vector2 p1, float y1, float width) { this.p0 = p0; this.y0 = y0; this.p1 = p1; this.y1 = y1; this.width = width; }
    }

    static readonly float[] ChainU = { 4.5f, 7.7f, 10.9f, 14.1f, 17.3f };
    static readonly float[] ChainY = { 16f, 20f, 24f, 28f, 32f };
    static readonly char[] ChainWall = { 'W', 'E', 'W', 'E', 'W' };

    static Vector2 Edge(char wall, float u)
    {
        switch (wall)
        {
            case 'W': return new Vector2(2.2f, u);
            case 'E': return new Vector2(17.8f, u);
            case 'S': return new Vector2(u, 2.3f);
            default: return new Vector2(u, 17.7f);
        }
    }

    static List<Ledge> Ledges()
    {
        var list = new List<Ledge>();
        for (int i = 0; i < ChainU.Length; i++)
            list.Add(new Ledge(ChainWall[i], ChainU[i] - 2.2f, ChainU[i] + 2.2f, 2f, ChainY[i]));
        list.Add(new Ledge('S', 0.2f, 3f, 2.1f, 18f));
        list.Add(new Ledge('S', 15f, 19.8f, 2.1f, 22f));
        list.Add(new Ledge('N', 17f, 19.8f, 2.1f, 24f));
        list.Add(new Ledge('N', 0.2f, 5f, 2.1f, 28f));
        list.Add(new Ledge('S', 0.2f, 3f, 2.1f, 30f));
        list.Add(new Ledge('S', 15f, 19.8f, 2.1f, 34f));
        list.Add(new Ledge('N', 17f, 19.8f, 2.1f, 35f));
        list.Add(new Ledge('N', 0.2f, 5f, 2.1f, 39f));
        list.Add(new Ledge('W', 7f, 9.5f, 1.6f, 10f));
        list.Add(new Ledge('S', 7f, 9.5f, 1.6f, 13f));
        list.Add(new Ledge('N', 11.5f, 14.2f, 1.6f, 5f));
        list.Add(new Ledge('S', 16.3f, 19.8f, 1.8f, 8.5f));
        list.Add(new Ledge('W', 12.8f, 15.2f, 1.6f, 13f));
        list.Add(new Ledge('N', 5f, 7.4f, 1.6f, 15.5f));
        return list;
    }

    static List<Flight> Flights()
    {
        var list = new List<Flight>();
        for (int i = 0; i < ChainU.Length - 1; i++)
            list.Add(new Flight(Edge(ChainWall[i], ChainU[i] + 1.1f), ChainY[i], Edge(ChainWall[i + 1], ChainU[i + 1] - 1.1f), ChainY[i + 1], 2f));
        list.Add(new Flight(new Vector2(3f, 1.25f), 18f, new Vector2(15f, 1.25f), 22f, 1.8f));
        list.Add(new Flight(new Vector2(17f, 18.75f), 24f, new Vector2(5f, 18.75f), 28f, 1.8f));
        list.Add(new Flight(new Vector2(3f, 1.25f), 30f, new Vector2(15f, 1.25f), 34f, 1.8f));
        list.Add(new Flight(new Vector2(17f, 18.75f), 35f, new Vector2(5f, 18.75f), 39f, 1.8f));
        list.Add(new Flight(new Vector2(1.8f, 8.2f), 10f, new Vector2(8.2f, 1.8f), 13f, 1.8f));
        list.Add(new Flight(new Vector2(14.2f, 18.95f), 5f, new Vector2(17.6f, 18.95f), 7f, 1.6f));
        list.Add(new Flight(new Vector2(16.3f, 1.1f), 8.5f, new Vector2(10.6f, 1.1f), 10.9f, 1.6f));
        list.Add(new Flight(new Vector2(1.8f, 14f), 13f, new Vector2(6.2f, 18.2f), 15.5f, 1.8f));
        return list;
    }

    public static List<Vector4> PortraitZones(char wall)
    {
        var zones = new List<Vector4>();
        foreach (var l in Ledges())
        {
            if (l.wall == wall) zones.Add(new Vector4(l.u0 - 0.1f, l.u1 + 0.1f, l.y - 1.4f, l.y + 0.5f));
            if (Touches(l, wall)) zones.Add(new Vector4(Near(wall, l) ? 0f : 19.8f - l.depth - 0.1f, Near(wall, l) ? 0.2f + l.depth + 0.1f : 20f, l.y - 1.4f, l.y + 0.5f));
        }
        foreach (var f in Flights())
        {
            bool south = f.p0.y < 2f && f.p1.y < 2f;
            bool north = f.p0.y > 18f && f.p1.y > 18f;
            if ((south && wall == 'S') || (north && wall == 'N'))
                zones.Add(new Vector4(Mathf.Min(f.p0.x, f.p1.x) - 0.2f, Mathf.Max(f.p0.x, f.p1.x) + 0.2f, f.y0 - 1f, f.y1 + 1.3f));
        }
        return zones;
    }

    static bool Touches(Ledge l, char wall)
    {
        if (l.wall == 'S' || l.wall == 'N')
            return (wall == 'W' && l.u0 <= 0.3f) || (wall == 'E' && l.u1 >= 19.7f);
        return (wall == 'S' && l.u0 <= 2.3f) || (wall == 'N' && l.u1 >= 17.7f);
    }

    static bool Near(char wall, Ledge l)
    {
        return l.wall == 'S' || l.wall == 'W';
    }

    [MenuItem("Tools/Stairway/Build Upper Tower")]
    public static void Build()
    {
        EnsureFolder("Assets/Models", "Generated");
        EnsureFolder("Assets/Models/Generated", "UpperTower");
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets/Materials", "UpperTower");

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Build Upper Tower");

        var template = GameObject.Find(TemplateWalls);
        if (template == null)
            Debug.LogError("Could not find " + TemplateWalls + " in the scene, upper walls were not created.");
        else
        {
            for (int level = 4; level * 4f < TowerTop; level++)
            {
                var copy = Object.Instantiate(template, group.transform);
                copy.name = "Tower_Walls_L" + level;
                var p = template.transform.position;
                copy.transform.position = new Vector3(p.x, level * 4f, p.z);
                copy.transform.rotation = template.transform.rotation;
            }
        }

        var stone = PrefabMaterial("Assets/Prefabs/Wall_Tower.prefab", new Color(0.45f, 0.42f, 0.4f));
        var darkStairs = AssetDatabase.LoadAssetAtPath<Material>(StairFixer.DarkPath);
        var floor = darkStairs != null ? darkStairs : PrefabMaterial("Assets/Prefabs/Floor_Stairhall.prefab", new Color(0.5f, 0.47f, 0.44f));
        var steps = darkStairs != null ? darkStairs : PrefabMaterial("Assets/Prefabs/Stair_fixed.prefab", new Color(0.5f, 0.47f, 0.44f));
        var iron = IronMaterial();

        var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
        var floorParts = new List<CombineInstance>();
        var stoneParts = new List<CombineInstance>();
        var stepParts = new List<CombineInstance>();
        var ironParts = new List<CombineInstance>();

        foreach (var l in Ledges()) AddLedge(l, cube, floorParts, stoneParts);
        foreach (var f in Flights()) AddFlight(f, cube, cylinder, stepParts, ironParts);

        Spawn(group.transform, "Upper_Ledges", Combine("Upper_Ledges", floorParts), floor);
        Spawn(group.transform, "Upper_Corbels", Combine("Upper_Corbels", stoneParts), stone);
        Spawn(group.transform, "Upper_Stairs", Combine("Upper_Stairs", stepParts), steps);
        Spawn(group.transform, "Upper_Railings", Combine("Upper_Railings", ironParts), iron);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.055f, 0.048f, 0.042f);
        RenderSettings.fogStartDistance = 18f;
        RenderSettings.fogEndDistance = 62f;

        AssetDatabase.SaveAssets();
        TowerVaultBuilder.Build();
        PortraitWallBuilder.Build();

        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Upper tower built.");
    }

    static void AddLedge(Ledge l, Mesh cube, List<CombineInstance> floor, List<CombineInstance> stone)
    {
        Vector3 Point(float u, float d, float y)
        {
            switch (l.wall)
            {
                case 'W': return new Vector3(0.2f + d, y, u);
                case 'E': return new Vector3(19.8f - d, y, u);
                case 'S': return new Vector3(u, y, 0.2f + d);
                default: return new Vector3(u, y, 19.8f - d);
            }
        }
        var rot = (l.wall == 'W' || l.wall == 'E') ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
        float len = l.u1 - l.u0;
        float um = (l.u0 + l.u1) / 2f;

        floor.Add(Inst(cube, Point(um, l.depth / 2f, l.y - 0.15f), rot, new Vector3(len, 0.3f, l.depth)));
        stone.Add(Inst(cube, Point(um, l.depth - 0.08f, l.y - 0.4f), rot, new Vector3(len, 0.2f, 0.16f)));

        int corbels = Mathf.Max(2, Mathf.RoundToInt(len / 1.6f));
        for (int i = 0; i < corbels; i++)
        {
            float u = Mathf.Lerp(l.u0 + 0.5f, l.u1 - 0.5f, corbels == 1 ? 0.5f : i / (corbels - 1f));
            stone.Add(Inst(cube, Point(u, l.depth * 0.45f, l.y - 0.55f), rot, new Vector3(0.45f, 0.5f, l.depth * 0.9f)));
            stone.Add(Inst(cube, Point(u, l.depth * 0.25f, l.y - 1.0f), rot, new Vector3(0.4f, 0.45f, l.depth * 0.5f)));
        }
    }

    static void AddFlight(Flight f, Mesh cube, Mesh cylinder, List<CombineInstance> steps, List<CombineInstance> iron)
    {
        var a = new Vector3(f.p0.x, f.y0, f.p0.y);
        var b = new Vector3(f.p1.x, f.y1, f.p1.y);
        var flat = new Vector3(b.x - a.x, 0f, b.z - a.z);
        float run = flat.magnitude;
        var dir = flat / run;
        var side = Vector3.Cross(Vector3.up, dir);
        float rise = f.y1 - f.y0;
        int n = Mathf.Max(4, Mathf.RoundToInt(rise / 0.18f));
        float stepH = rise / n;
        var flatRot = Quaternion.LookRotation(dir);

        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.5f) / n;
            float top = f.y0 + stepH * (i + 1);
            var p = a + flat * t;
            steps.Add(Inst(cube, new Vector3(p.x, top - (stepH + 0.2f) / 2f, p.z), flatRot, new Vector3(f.width, stepH + 0.2f, run / n + 0.02f)));
        }

        foreach (float s in new[] { -1f, 1f })
        {
            var off = side * s * (f.width / 2f + 0.08f);
            Beam(steps, cube, a + off + Vector3.down * 0.15f, b + off + Vector3.down * 0.15f, 0.16f, 0.5f);

            Beam(iron, cube, a + off + Vector3.up * 1f, b + off + Vector3.up * 1f, 0.06f, 0.06f);
            Beam(iron, cube, a + off + Vector3.up * 0.5f, b + off + Vector3.up * 0.5f, 0.03f, 0.03f);
            int posts = Mathf.Max(2, Mathf.RoundToInt(run / 1.5f));
            for (int k = 0; k <= posts; k++)
            {
                float t = k / (float)posts;
                var p = Vector3.Lerp(a, b, t) + off;
                iron.Add(Inst(cylinder, p + Vector3.up * 0.5f, Quaternion.identity, new Vector3(0.05f, 0.5f, 0.05f)));
            }
        }
    }

    static void Beam(List<CombineInstance> list, Mesh cube, Vector3 a, Vector3 b, float width, float height)
    {
        var d = b - a;
        list.Add(Inst(cube, (a + b) / 2f, Quaternion.LookRotation(d, Vector3.up), new Vector3(width, height, d.magnitude)));
    }

    static CombineInstance Inst(Mesh mesh, Vector3 pos, Quaternion rot, Vector3 scale)
    {
        return new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(pos, rot, scale) };
    }

    static Mesh Combine(string name, List<CombineInstance> parts)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        mesh.RecalculateBounds();
        string path = $"{MeshFolder}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing == null)
        {
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
        existing.Clear();
        existing.indexFormat = IndexFormat.UInt32;
        existing.SetVertices(mesh.vertices);
        existing.SetNormals(mesh.normals);
        existing.SetUVs(0, mesh.uv);
        existing.SetTangents(mesh.tangents);
        existing.SetTriangles(mesh.triangles, 0);
        existing.RecalculateBounds();
        EditorUtility.SetDirty(existing);
        return existing;
    }

    static void Spawn(Transform parent, string name, Mesh mesh, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        go.isStatic = true;
    }

    static Material PrefabMaterial(string prefabPath, Color fallback)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab != null)
        {
            var r = prefab.GetComponentInChildren<Renderer>();
            if (r != null && r.sharedMaterial != null) return r.sharedMaterial;
        }
        string path = $"{MaterialFolder}/M_Upper_{System.IO.Path.GetFileNameWithoutExtension(prefabPath)}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", fallback);
            AssetDatabase.CreateAsset(mat, path);
        }
        return mat;
    }

    static Material IronMaterial()
    {
        string path = $"{MaterialFolder}/M_UpperIron.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", new Color(0.09f, 0.085f, 0.08f));
        mat.SetFloat("_Metallic", 0.7f);
        mat.SetFloat("_Smoothness", 0.35f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }
}
