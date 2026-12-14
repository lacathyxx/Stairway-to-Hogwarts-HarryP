using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class EntranceVaultBuilder
{
    const string GroupName = "EntranceHall_Vault";
    const string MeshFolder = "Assets/Models/Generated";
    const string WallPrefabPath = "Assets/Prefabs/Wall_EntranceHall.prefab";
    const string PedestalPrefabPath = "Assets/Prefabs/Fire_Pedestal.prefab";

    const float CenterX = 15f;
    const float SpringY = 4f;
    const float StartZ = -24f;
    const float EndZ = 0f;
    const float InnerHalfWidth = 2.8f;
    const float ShellThickness = 0.2f;
    const float RibDepth = 0.25f;
    const float RibWidth = 0.4f;
    const float FirstRibZ = -22.5f;
    const float RibSpacing = 3f;
    const int RibCount = 8;
    const int Segments = 32;

    [MenuItem("Tools/Stairway/Build Entrance Vault")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Models")) AssetDatabase.CreateFolder("Assets", "Models");
        if (!AssetDatabase.IsValidFolder(MeshFolder)) AssetDatabase.CreateFolder("Assets/Models", "Generated");

        Material wallMat = FirstMaterial(WallPrefabPath, null);
        Material stoneMat = FirstMaterial(PedestalPrefabPath, "Pillar");

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Build Entrance Vault");

        float length = EndZ - StartZ;
        var vaultMesh = SaveMesh(ArchSolid(InnerHalfWidth, InnerHalfWidth + ShellThickness, length, Segments, 2f), "Vault");
        AddMeshObject(group.transform, "Vault", vaultMesh, wallMat, new Vector3(CenterX, SpringY, (StartZ + EndZ) / 2f));

        var capMesh = SaveMesh(ArchSolid(0.01f, InnerHalfWidth, 0.2f, Segments, 2f), "VaultEndCap");
        AddMeshObject(group.transform, "VaultEndCap", capMesh, wallMat, new Vector3(CenterX, SpringY, StartZ + 0.1f));

        var ribMesh = SaveMesh(ArchSolid(InnerHalfWidth - RibDepth, InnerHalfWidth, RibWidth, Segments, 1f), "VaultRib");

        for (int i = 0; i < RibCount; i++)
        {
            float z = FirstRibZ + i * RibSpacing;
            AddMeshObject(group.transform, $"Rib_{i + 1}", ribMesh, stoneMat, new Vector3(CenterX, SpringY, z));
            AddPilaster(group.transform, $"Pilaster_L{i + 1}", new Vector3(CenterX - InnerHalfWidth + RibDepth / 2f, SpringY / 2f, z), stoneMat);
            AddPilaster(group.transform, $"Pilaster_R{i + 1}", new Vector3(CenterX + InnerHalfWidth - RibDepth / 2f, SpringY / 2f, z), stoneMat);
        }

        AddCladding(group.transform, "NorthCladding_L", new Vector3(13.1f, 2f, EndZ - 0.01f), new Vector3(1.8f, 4f, 0.02f), wallMat);
        AddCladding(group.transform, "NorthCladding_R", new Vector3(16.9f, 2f, EndZ - 0.01f), new Vector3(1.8f, 4f, 0.02f), wallMat);
        AddCladding(group.transform, "NorthCladding_OverDoor", new Vector3(15f, 3.475f, EndZ - 0.01f), new Vector3(2f, 1.05f, 0.02f), wallMat);
        var northArch = SaveMesh(ArchSolid(0.01f, InnerHalfWidth, 0.02f, Segments, 2f), "VaultNorthCladding");
        AddMeshObject(group.transform, "NorthCladding_Arch", northArch, wallMat, new Vector3(CenterX, SpringY, EndZ - 0.01f));

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Entrance vault built.");
    }

    static Material FirstMaterial(string prefabPath, string childName)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) return null;
        foreach (var r in prefab.GetComponentsInChildren<MeshRenderer>(true))
            if (childName == null || r.name == childName) return r.sharedMaterial;
        return null;
    }

    static Mesh SaveMesh(Mesh mesh, string name)
    {
        string path = $"{MeshFolder}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            existing.name = name;
            EditorUtility.SetDirty(existing);
            return existing;
        }
        mesh.name = name;
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static void AddMeshObject(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos)
    {
        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Build Entrance Vault");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        if (mat) r.sharedMaterial = mat;
    }

    static void AddPilaster(Transform parent, string name, Vector3 pos, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Undo.RegisterCreatedObjectUndo(go, "Build Entrance Vault");
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(RibDepth, SpringY, RibWidth);
        if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    static void AddCladding(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Undo.RegisterCreatedObjectUndo(go, "Build Entrance Vault");
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    static Mesh ArchSolid(float rIn, float rOut, float length, int segs, float uvScale)
    {
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var t = new List<int>();
        float z0 = -length / 2f, z1 = length / 2f;

        void Tri(int a, int b, int c, Vector3 want)
        {
            var cr = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (Vector3.Dot(cr, want) < 0f) { int tmp = b; b = c; c = tmp; }
            t.Add(a); t.Add(b); t.Add(c);
        }

        int Add(Vector3 p, Vector3 normal, Vector2 tex)
        {
            v.Add(p); n.Add(normal); uv.Add(tex);
            return v.Count - 1;
        }

        void Surface(float r, float sign)
        {
            int start = v.Count;
            for (int i = 0; i <= segs; i++)
            {
                float a = Mathf.PI * i / segs;
                var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                var normal = dir * sign;
                float u = r * a / uvScale;
                Add(new Vector3(dir.x * r, dir.y * r, z0), normal, new Vector2(u, 0f));
                Add(new Vector3(dir.x * r, dir.y * r, z1), normal, new Vector2(u, length / uvScale));
            }
            for (int i = 0; i < segs; i++)
            {
                int a = start + i * 2, b = a + 1, c = a + 2, d = a + 3;
                var want = n[a] + n[c];
                Tri(a, b, c, want);
                Tri(b, d, c, want);
            }
        }

        void Face(float z, Vector3 normal)
        {
            int start = v.Count;
            for (int i = 0; i <= segs; i++)
            {
                float a = Mathf.PI * i / segs;
                var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                var pIn = new Vector3(dir.x * rIn, dir.y * rIn, z);
                var pOut = new Vector3(dir.x * rOut, dir.y * rOut, z);
                Add(pIn, normal, new Vector2(pIn.x / uvScale, pIn.y / uvScale));
                Add(pOut, normal, new Vector2(pOut.x / uvScale, pOut.y / uvScale));
            }
            for (int i = 0; i < segs; i++)
            {
                int a = start + i * 2, b = a + 1, c = a + 2, d = a + 3;
                Tri(a, b, c, normal);
                Tri(b, d, c, normal);
            }
        }

        void Foot(float side)
        {
            var normal = Vector3.down;
            int a = Add(new Vector3(side * rIn, 0f, z0), normal, new Vector2(0f, 0f));
            int b = Add(new Vector3(side * rOut, 0f, z0), normal, new Vector2(1f, 0f));
            int c = Add(new Vector3(side * rIn, 0f, z1), normal, new Vector2(0f, 1f));
            int d = Add(new Vector3(side * rOut, 0f, z1), normal, new Vector2(1f, 1f));
            Tri(a, b, c, normal);
            Tri(b, d, c, normal);
        }

        Surface(rIn, -1f);
        Surface(rOut, 1f);
        Face(z0, Vector3.back);
        Face(z1, Vector3.forward);
        Foot(1f);
        Foot(-1f);

        var mesh = new Mesh();
        mesh.SetVertices(v);
        mesh.SetNormals(n);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(t, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        return mesh;
    }
}
