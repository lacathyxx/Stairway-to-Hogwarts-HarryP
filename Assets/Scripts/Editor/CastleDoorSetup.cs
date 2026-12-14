using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class CastleDoorSetup
{
    const string Folder = "Assets/Models/CastleDoor";
    const string FbxPath = Folder + "/CastleDoor.fbx";
    const string ColorPath = Folder + "/CastleDoor_Color.jpg";
    const string NormalPath = Folder + "/CastleDoor_Normal.png";
    const string MetalPath = Folder + "/CastleDoor_MetallicSmoothness.png";
    const string MaterialPath = Folder + "/M_CastleDoor.mat";
    const string WallPrefabPath = "Assets/Prefabs/Wall_Tower.prefab";
    const string OldDoorPrefabPath = "Assets/Prefabs/Wall_Tower_Door.prefab";
    const string NewPrefabPath = "Assets/Prefabs/Wall_Tower_CastleDoor.prefab";
    const float DoorHeight = 2.965f;

    [MenuItem("Tools/Stairway/Setup Castle Door")]
    public static void Setup()
    {
        ConfigureImporters();
        var mat = CreateMaterial();
        var prefab = BuildPrefab(mat);
        if (prefab == null) return;
        int replaced = ReplaceInScene(prefab);
        Debug.Log($"Castle door prefab created. Replaced {replaced} door(s) in the scene.");
    }

    static void ConfigureImporters()
    {
        var model = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.globalScale = 1f;
        model.useFileScale = true;
        model.SaveAndReimport();

        var normal = (TextureImporter)AssetImporter.GetAtPath(NormalPath);
        normal.textureType = TextureImporterType.NormalMap;
        normal.maxTextureSize = 1024;
        normal.SaveAndReimport();

        var metal = (TextureImporter)AssetImporter.GetAtPath(MetalPath);
        metal.sRGBTexture = false;
        metal.alphaSource = TextureImporterAlphaSource.FromInput;
        metal.maxTextureSize = 1024;
        metal.SaveAndReimport();

        var color = (TextureImporter)AssetImporter.GetAtPath(ColorPath);
        color.maxTextureSize = 1024;
        color.SaveAndReimport();
    }

    static Material CreateMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, MaterialPath);
        }
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ColorPath));
        mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath));
        mat.EnableKeyword("_NORMALMAP");
        mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(MetalPath));
        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
        mat.SetFloat("_Smoothness", 1f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static GameObject BuildPrefab(Material doorMat)
    {
        var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if (fbx == null) { Debug.LogError("CastleDoor.fbx not found."); return null; }

        Material wallMat = null;
        var wallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WallPrefabPath);
        if (wallPrefab != null) wallMat = wallPrefab.GetComponentInChildren<MeshRenderer>().sharedMaterial;

        var root = new GameObject("Wall_Tower_CastleDoor");

        var lintel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lintel.name = "Lintel";
        lintel.transform.SetParent(root.transform, false);
        lintel.transform.localPosition = new Vector3(1f, 3.45f, 0.1f);
        lintel.transform.localScale = new Vector3(2f, 1.1f, 0.2f);
        if (wallMat) lintel.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

        var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
        model.name = "CastleDoor";
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
            r.sharedMaterial = doorMat;

        var frame = model.GetComponentsInChildren<MeshRenderer>().FirstOrDefault(r => r.name.ToLower().Contains("frame"));
        if (frame == null) frame = model.GetComponentInChildren<MeshRenderer>();

        float h = frame.bounds.size.y;
        if (h > 0.01f && Mathf.Abs(h - DoorHeight) > 0.1f)
            model.transform.localScale = Vector3.one * (DoorHeight / h);

        var leaves = model.GetComponentsInChildren<MeshRenderer>().Where(r => r != frame).ToArray();
        if (leaves.Length > 0)
        {
            float leafZ = leaves.Average(r => r.bounds.center.z);
            if (leafZ < frame.bounds.center.z)
                model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

        var b = frame.bounds;
        model.transform.localPosition += new Vector3(1f - b.center.x, -b.min.y, 0.1f - b.center.z);

        foreach (var mf in model.GetComponentsInChildren<MeshFilter>())
        {
            var mc = mf.gameObject.GetComponent<MeshCollider>();
            if (mc == null) mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
        }

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, NewPrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static int ReplaceInScene(GameObject newPrefab)
    {
        var oldPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OldDoorPrefabPath);
        if (oldPrefab == null) return 0;

        var targets = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)
                        && PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject) == oldPrefab
                        && Vector3.Distance(t.position, new Vector3(14f, 0f, 0f)) < 0.6f)
            .ToList();

        foreach (var old in targets)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(newPrefab, old.parent);
            Undo.RegisterCreatedObjectUndo(go, "Setup Castle Door");
            go.transform.localPosition = old.localPosition;
            go.transform.localRotation = old.localRotation;
            go.transform.SetSiblingIndex(old.GetSiblingIndex());
            Undo.DestroyObjectImmediate(old.gameObject);
            EditorSceneManager.MarkSceneDirty(go.scene);
        }
        return targets.Count;
    }
}
