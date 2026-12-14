using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class StatueSetup
{
    const string Folder = "Assets/Models/MonkStatue";
    const string FbxPath = Folder + "/MonkStatue.fbx";
    const string ColorPath = Folder + "/MonkStatue_Color.png";
    const string MaterialPath = Folder + "/M_MonkStatue.mat";
    const string PrefabPath = "Assets/Prefabs/Statue_Monk.prefab";
    const string GroupName = "EntranceHall_Statues";

    const float LeftX = 12.7f;
    const float RightX = 17.3f;
    const float FirstZ = -21f;
    const float Spacing = 3f;
    const int CountPerSide = 7;
    const float FacingOffset = 0f;

    [MenuItem("Tools/Stairway/Setup Statues")]
    public static void Setup()
    {
        var model = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.globalScale = 1f;
        model.useFileScale = true;
        model.SaveAndReimport();

        var tex = (TextureImporter)AssetImporter.GetAtPath(ColorPath);
        tex.maxTextureSize = 1024;
        tex.SaveAndReimport();

        var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, MaterialPath);
        }
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ColorPath));
        mat.SetFloat("_Smoothness", 0.15f);
        EditorUtility.SetDirty(mat);

        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        var root = new GameObject("Statue_Monk");
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
        inst.name = "MonkStatue";
        foreach (var r in inst.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = mat;

        var b = new Bounds(inst.transform.position, Vector3.zero);
        bool first = true;
        foreach (var r in inst.GetComponentsInChildren<MeshRenderer>())
        {
            if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds);
        }
        inst.transform.localPosition += new Vector3(-b.center.x, -b.min.y, -b.center.z);

        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, b.size.y / 2f, 0f);
        box.size = new Vector3(b.size.x, b.size.y, b.size.z);

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);
        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Setup Statues");

        for (int i = 0; i < CountPerSide; i++)
        {
            float z = FirstZ + i * Spacing;
            Place(prefab, group.transform, $"Statue_L{i + 1}", new Vector3(LeftX, 0f, z), 90f + FacingOffset);
            Place(prefab, group.transform, $"Statue_R{i + 1}", new Vector3(RightX, 0f, z), -90f + FacingOffset);
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Placed " + CountPerSide * 2 + " statues.");
    }

    static void Place(GameObject prefab, Transform parent, string name, Vector3 pos, float yaw)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        Undo.RegisterCreatedObjectUndo(go, "Setup Statues");
        go.name = name;
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
