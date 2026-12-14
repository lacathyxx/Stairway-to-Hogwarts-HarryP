using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class StairFixer
{
    public const string DarkPath = "Assets/Materials/M_StairDark.mat";
    const string SourceGuid = "57bf37c39475ae34e83e8e6f8cc94baa";
    const float Darkness = 0.75f;
    static readonly string[] Prefabs = { "Assets/Prefabs/Stair_fixed.prefab", "Assets/Prefabs/Landing_Disc.prefab", "Assets/Prefabs/Railing.prefab" };
    static readonly string[] KeepOriginal = { "Tower_Floor", "EntranceHall_Floor" };

    [MenuItem("Tools/Stairway/Fix Stairs (darker + smoother)")]
    public static void Fix()
    {
        var source = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(SourceGuid));
        if (source == null)
        {
            Debug.LogError("Original stair material not found.");
            return;
        }

        var dark = AssetDatabase.LoadAssetAtPath<Material>(DarkPath);
        if (dark == null)
        {
            dark = new Material(source);
            AssetDatabase.CreateAsset(dark, DarkPath);
        }
        dark.CopyPropertiesFromMaterial(source);
        var c = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : Color.white;
        dark.SetColor("_BaseColor", new Color(c.r * Darkness, c.g * Darkness, c.b * Darkness, c.a));
        EditorUtility.SetDirty(dark);

        int rebuilt = 0;
        foreach (var b in Object.FindObjectsByType<StairBuilder>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (PrefabUtility.IsPartOfPrefabInstance(b)) continue;
            Undo.RecordObject(b, "Fix Stairs");
            b.material = dark;
            b.BuildStairs();
            rebuilt++;
        }

        foreach (var path in Prefabs)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root == null) continue;
            foreach (var b in root.GetComponentsInChildren<StairBuilder>(true))
            {
                b.material = dark;
                b.BuildStairs();
                rebuilt++;
            }
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                if (r.sharedMaterial == source) r.sharedMaterial = dark;
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        int swapped = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (r.sharedMaterial != source || IsKept(r.transform)) continue;
            Undo.RecordObject(r, "Fix Stairs");
            r.sharedMaterial = dark;
            swapped++;
        }

        foreach (var name in new[] { "Upper_Stairs", "Upper_Ledges" })
        {
            var go = GameObject.Find(name);
            if (go != null) go.GetComponent<MeshRenderer>().sharedMaterial = dark;
        }

        foreach (var cc in Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None))
        {
            Undo.RecordObject(cc, "Fix Stairs");
            cc.stepOffset = 0.45f;
            cc.slopeLimit = 50f;
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"Stairs fixed: {rebuilt} stairs rebuilt, {swapped} objects made darker.");
    }

    static bool IsKept(Transform t)
    {
        for (var p = t; p != null; p = p.parent)
            foreach (var k in KeepOriginal)
                if (p.name == k) return true;
        return false;
    }
}
