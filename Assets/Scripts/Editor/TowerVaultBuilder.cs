using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class TowerVaultBuilder
{
    const string GroupName = "Tower_Vault";
    const string MeshFolder = "Assets/Models/Generated/TowerRoof";
    const string MaterialFolder = "Assets/Materials/TowerRoof";
    const string TextureFolder = "Assets/Texture/Generated";

    const float A = 9.8f;
    const float WallTop = UpperTowerBuilder.TowerTop;
    const float Eave = WallTop + 0.4f;
    const float Height = 10f;
    const float TieY = WallTop + 0.75f;
    const float ChandelierY = WallTop - 1.8f;
    static readonly Vector3 C = new Vector3(10f, 0f, 10f);
    static readonly Vector3 Apex = new Vector3(10f, Eave + Height, 10f);
    static readonly Vector3 Mid = new Vector3(10f, WallTop - 4f, 10f);

    static readonly Vector3[] N = { new Vector3(0, 0, 1), new Vector3(1, 0, 0), new Vector3(0, 0, -1), new Vector3(-1, 0, 0) };
    static readonly Vector3[] E = { new Vector3(1, 0, 0), new Vector3(0, 0, -1), new Vector3(-1, 0, 0), new Vector3(0, 0, 1) };

    [MenuItem("Tools/Stairway/Build Tower Vault")]
    public static void Build()
    {
        EnsureFolder("Assets/Models", "Generated");
        EnsureFolder("Assets/Models/Generated", "TowerRoof");
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets/Materials", "TowerRoof");
        EnsureFolder("Assets/Texture", "Generated");

        var boards = TexturedMaterial("M_RoofBoards", BoardTexture(), new Color(0.75f, 0.7f, 0.65f), 0.15f);
        var beams = TexturedMaterial("M_RoofBeam", BeamTexture(), new Color(0.8f, 0.75f, 0.7f), 0.2f);
        var iron = LitMaterial("M_RoofIron", new Color(0.09f, 0.085f, 0.08f), 0.7f, 0.35f);
        var wax = LitMaterial("M_CandleWax", new Color(0.88f, 0.82f, 0.66f), 0f, 0.25f);
        var flame = EmissiveMaterial("M_CandleFlame", new Color(1f, 0.55f, 0.15f), 4f);

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Build Tower Roof");

        Spawn(group.transform, "Roof_Boards", BoardMesh(), boards, true);

        var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var sphere = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        var cylinder = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");

        var wood = new List<CombineInstance>();
        var ironParts = new List<CombineInstance>();
        BuildTimber(wood, ironParts, cube, cylinder);
        Spawn(group.transform, "Roof_Timber", Combine("Roof_Timber", wood), beams, true);
        Spawn(group.transform, "Roof_IronFittings", Combine("Roof_IronFittings", ironParts), iron, true);

        BuildChandelier(group.transform, cube, sphere, cylinder, iron, wax, flame);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Tower roof built.");
    }

    static Vector3 RoofPoint(int s, float u, float d)
    {
        return C - N[s] * (A - d) + E[s] * u + Vector3.up * (Eave + Height * d / A);
    }

    static Vector3 FaceNormal(int s)
    {
        var a = RoofPoint(s, -5f, 0f);
        var b = RoofPoint(s, 5f, 0f);
        var t = RoofPoint(s, 0f, 5f);
        var n = Vector3.Cross(b - a, t - a).normalized;
        if (Vector3.Dot(n, Mid - t) < 0f) n = -n;
        return n;
    }

    static Mesh BoardMesh()
    {
        var v = new List<Vector3>();
        var uv = new List<Vector2>();
        var tr = new List<int>();
        float slope = Mathf.Sqrt(A * A + Height * Height);
        for (int s = 0; s < 4; s++)
        {
            int i = v.Count;
            v.Add(RoofPoint(s, -A, 0f));
            v.Add(RoofPoint(s, A, 0f));
            v.Add(Apex);
            uv.Add(new Vector2(-A / 2f, 0f));
            uv.Add(new Vector2(A / 2f, 0f));
            uv.Add(new Vector2(0f, slope / 2f));
            tr.AddRange(new[] { i, i + 2, i + 1 });
        }
        int count = v.Count;
        var v2 = new List<Vector3>(v);
        var uv2 = new List<Vector2>(uv);
        var tr2 = new List<int>(tr);
        v2.AddRange(v);
        uv2.AddRange(uv);
        for (int k = 0; k < tr.Count; k += 3)
        {
            tr2.Add(tr[k] + count);
            tr2.Add(tr[k + 2] + count);
            tr2.Add(tr[k + 1] + count);
        }
        var mesh = new Mesh { name = "Roof_Boards" };
        mesh.SetVertices(v2);
        mesh.SetUVs(0, uv2);
        mesh.SetTriangles(tr2, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return Save(mesh);
    }

    static void BuildTimber(List<CombineInstance> wood, List<CombineInstance> iron, Mesh cube, Mesh cylinder)
    {
        float lo = 0.2f, hi = 19.8f;
        var up = Vector3.up;

        Beam(wood, cube, new Vector3(lo - 0.1f, WallTop + 0.2f, lo + 0.1f), new Vector3(hi + 0.1f, WallTop + 0.2f, lo + 0.1f), 0.5f, 0.4f, up);
        Beam(wood, cube, new Vector3(lo - 0.1f, WallTop + 0.2f, hi - 0.1f), new Vector3(hi + 0.1f, WallTop + 0.2f, hi - 0.1f), 0.5f, 0.4f, up);
        Beam(wood, cube, new Vector3(lo + 0.1f, WallTop + 0.2f, lo), new Vector3(lo + 0.1f, WallTop + 0.2f, hi), 0.5f, 0.4f, up);
        Beam(wood, cube, new Vector3(hi - 0.1f, WallTop + 0.2f, lo), new Vector3(hi - 0.1f, WallTop + 0.2f, hi), 0.5f, 0.4f, up);

        foreach (float p in new[] { 5f, 10f, 15f })
        {
            Beam(wood, cube, new Vector3(p, TieY, lo), new Vector3(p, TieY, hi), 0.45f, 0.55f, up);
            Beam(wood, cube, new Vector3(lo, TieY + 0.55f, p), new Vector3(hi, TieY + 0.55f, p), 0.45f, 0.55f, up);
        }

        Beam(wood, cube, new Vector3(10f, TieY + 0.8f, 10f), new Vector3(10f, Apex.y - 0.3f, 10f), 0.5f, 0.5f, Vector3.forward);

        for (int s = 0; s < 4; s++)
        {
            var n = FaceNormal(s);

            Beam(wood, cube, RoofPoint(s, A, 0f) + n * 0.3f, Apex + n * 0.3f + Vector3.down * 0.2f, 0.45f, 0.5f, n);

            for (float u = -A + 1.4f; u < A - 0.6f; u += 1.4f)
            {
                float dEnd = A - Mathf.Abs(u);
                if (dEnd < 0.6f) continue;
                Beam(wood, cube, RoofPoint(s, u, 0f) + n * 0.22f, RoofPoint(s, u, dEnd - 0.2f) + n * 0.22f, 0.22f, 0.28f, n);
            }

            foreach (float d in new[] { A * 0.33f, A * 0.66f })
            {
                float half = A - d;
                Beam(wood, cube, RoofPoint(s, -half, d) + n * 0.5f, RoofPoint(s, half, d) + n * 0.5f, 0.3f, 0.3f, n);
            }

            Beam(wood, cube, new Vector3(10f, TieY + 1.6f, 10f), RoofPoint(s, A * 0.5f, A * 0.5f) + n * 0.5f, 0.28f, 0.28f, Vector3.up);
            Beam(wood, cube, new Vector3(10f, TieY + 3.5f, 10f), RoofPoint(s, 0f, A * 0.66f) + n * 0.6f, 0.25f, 0.25f, Vector3.up);
        }

        foreach (var q in new[] { new Vector2(5f, 5f), new Vector2(5f, 15f), new Vector2(15f, 5f), new Vector2(15f, 15f) })
        {
            float d = A - Mathf.Max(Mathf.Abs(q.x - 10f), Mathf.Abs(q.y - 10f));
            float yTop = Eave + Height * d / A - 0.3f;
            Beam(wood, cube, new Vector3(q.x, TieY + 0.8f, q.y), new Vector3(q.x, yTop, q.y), 0.35f, 0.35f, Vector3.forward);
        }

        foreach (float p in new[] { 5f, 10f, 15f })
            foreach (float q in new[] { 5f, 10f, 15f })
            {
                iron.Add(Inst(cube, new Vector3(p, TieY + 0.28f, q), Quaternion.identity, new Vector3(0.51f, 1.14f, 0.51f)));
                iron.Add(Inst(cylinder, new Vector3(p, TieY + 0.28f, q), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.08f, 0.3f, 0.08f)));
            }
    }

    static void BuildChandelier(Transform parent, Mesh cube, Mesh sphere, Mesh cylinder, Material iron, Material wax, Material flame)
    {
        float outer = 1.6f;
        var center = new Vector3(C.x, ChandelierY, C.z);
        var ironParts = new List<CombineInstance>();
        var waxParts = new List<CombineInstance>();
        var flameParts = new List<CombineInstance>();

        float hookY = TieY - 0.28f;
        var hub = new Vector3(C.x, hookY - 0.6f, C.z);
        for (int i = 0; i < 3; i++)
            ironParts.Add(Inst(cube, new Vector3(C.x, hookY - 0.1f - i * 0.2f, C.z), Quaternion.Euler(0f, i % 2 == 0 ? 0f : 90f, 0f), new Vector3(0.14f, 0.18f, 0.03f)));
        ironParts.Add(Inst(sphere, hub, Quaternion.identity, Vector3.one * 0.15f));
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI / 2f + Mathf.PI / 4f;
            Bar(ironParts, cube, center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * outer, hub, 0.03f);
        }

        AddRing(ironParts, cube, center, outer, 28, 0.1f);
        AddRing(ironParts, cube, center + Vector3.down * 0.12f, outer, 28, 0.05f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI * 2f / 6f;
            Bar(ironParts, cube, center, center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * outer, 0.07f);
        }
        ironParts.Add(Inst(cylinder, center, Quaternion.identity, new Vector3(0.35f, 0.08f, 0.35f)));

        int candles = 10;
        for (int i = 0; i < candles; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2f / candles;
            var p = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * outer;
            ironParts.Add(Inst(cylinder, p + Vector3.up * 0.06f, Quaternion.identity, new Vector3(0.16f, 0.02f, 0.16f)));
            float h = 0.1f + 0.06f * Mathf.PerlinNoise(i * 1.7f, 0.3f);
            waxParts.Add(Inst(cylinder, p + Vector3.up * (0.08f + h), Quaternion.identity, new Vector3(0.1f, h, 0.1f)));
            flameParts.Add(Inst(sphere, p + Vector3.up * (0.16f + h * 2f), Quaternion.identity, new Vector3(0.07f, 0.15f, 0.07f)));
        }

        var root = new GameObject("Chandelier");
        root.transform.SetParent(parent, false);
        Spawn(root.transform, "Chandelier_Iron", Combine("Chandelier_Iron", ironParts), iron, false);
        Spawn(root.transform, "Chandelier_Candles", Combine("Chandelier_Candles", waxParts), wax, false);
        Spawn(root.transform, "Chandelier_Flames", Combine("Chandelier_Flames", flameParts), flame, false);

        var lightGo = new GameObject("ChandelierLight");
        lightGo.transform.SetParent(root.transform, false);
        lightGo.transform.position = center + Vector3.up * 0.3f;
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.6f, 0.28f);
        light.range = 16f;
        light.intensity = 2.5f;
        light.shadows = LightShadows.None;
        lightGo.AddComponent<FireFlicker>();
    }

    static void Beam(List<CombineInstance> list, Mesh cube, Vector3 a, Vector3 b, float width, float height, Vector3 upHint)
    {
        var dir = b - a;
        list.Add(Inst(cube, (a + b) / 2f, Quaternion.LookRotation(dir, upHint), new Vector3(width, height, dir.magnitude)));
    }

    static void AddRing(List<CombineInstance> list, Mesh cube, Vector3 center, float radius, int segments, float thickness)
    {
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * Mathf.PI * 2f / segments;
            float a1 = (i + 1) * Mathf.PI * 2f / segments;
            Bar(list, cube, center + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * radius,
                center + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radius, thickness);
        }
    }

    static void Bar(List<CombineInstance> list, Mesh cube, Vector3 a, Vector3 b, float thickness)
    {
        var dir = b - a;
        list.Add(Inst(cube, (a + b) / 2f, Quaternion.LookRotation(dir), new Vector3(thickness, thickness, dir.magnitude + thickness)));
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
        return Save(mesh);
    }

    static Mesh Save(Mesh mesh)
    {
        string path = $"{MeshFolder}/{mesh.name}.asset";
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
        if (mesh.tangents.Length == mesh.vertexCount) existing.SetTangents(mesh.tangents);
        existing.SetTriangles(mesh.triangles, 0);
        existing.RecalculateBounds();
        EditorUtility.SetDirty(existing);
        return existing;
    }

    static void Spawn(Transform parent, string name, Mesh mesh, Material mat, bool isStatic)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        go.isStatic = isStatic;
    }

    static Material LitMaterial(string name, Color color, float metallic, float smoothness)
    {
        var mat = LoadOrCreate(name);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material TexturedMaterial(string name, Texture2D tex, Color tint, float smoothness)
    {
        var mat = LoadOrCreate(name);
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", tint);
        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material EmissiveMaterial(string name, Color color, float intensity)
    {
        var mat = LoadOrCreate(name);
        mat.SetColor("_BaseColor", color);
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        mat.SetColor("_EmissionColor", color * intensity);
        EditorUtility.SetDirty(mat);
        return mat;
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

    static Texture2D BoardTexture()
    {
        int w = 512, h = 512;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        int planks = 6;
        for (int x = 0; x < w; x++)
        {
            int plank = x * planks / w;
            float px = (x * planks / (float)w) - plank;
            float tone = 0.75f + 0.35f * Mathf.PerlinNoise(plank * 3.1f, 7.7f);
            for (int y = 0; y < h; y++)
            {
                float grain = Mathf.PerlinNoise(x * 0.08f + plank * 13f, y * 0.006f) * 0.6f + Mathf.PerlinNoise(x * 0.3f, y * 0.02f + plank) * 0.4f;
                var c = Color.Lerp(new Color(0.16f, 0.09f, 0.05f), new Color(0.34f, 0.2f, 0.11f), grain) * tone;
                float seam = Mathf.Min(px, 1f - px);
                if (seam < 0.025f) c *= 0.25f;
                int joint = (int)((y / (float)h * 2f + plank * 0.37f) % 1f * 1000f);
                if (joint < 8) c *= 0.35f;
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        }
        return SaveTexture(tex, "T_RoofBoards");
    }

    static Texture2D BeamTexture()
    {
        int w = 256, h = 512;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                float grain = Mathf.PerlinNoise(x * 0.05f, y * 0.004f) * 0.5f + Mathf.PerlinNoise(x * 0.25f, y * 0.015f) * 0.35f + Mathf.PerlinNoise(x * 0.9f, y * 0.05f) * 0.15f;
                var c = Color.Lerp(new Color(0.1f, 0.06f, 0.035f), new Color(0.27f, 0.16f, 0.09f), grain);
                if (Mathf.PerlinNoise(x * 0.6f, y * 0.01f) > 0.78f) c *= 0.4f;
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        return SaveTexture(tex, "T_RoofBeam");
    }

    static Texture2D SaveTexture(Texture2D tex, string name)
    {
        tex.Apply();
        string path = $"{TextureFolder}/{name}.png";
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.maxTextureSize = 512;
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }
}
