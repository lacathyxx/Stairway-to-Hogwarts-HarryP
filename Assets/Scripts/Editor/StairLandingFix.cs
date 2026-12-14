using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class StairLandingFix
{
    const float DiscRadius = 1.5f;

    [MenuItem("Tools/Stairway/Fix Stair Landings")]
    public static void Fix()
    {
        int count = 0;
        foreach (var b in Object.FindObjectsByType<StairBuilder>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (PrefabUtility.IsPartOfPrefabInstance(b)) continue;
            bool rotating = b.name.StartsWith("M1") || b.name.StartsWith("M2");
            Undo.RecordObject(b, "Fix Stair Landings");
            b.bottomFlat = rotating ? DiscRadius - 0.1f : 0f;
            b.topFlat = rotating ? DiscRadius - 0.1f : 0f;
            b.BuildStairs();
            count++;
        }
        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log($"Stair landings fixed on {count} stairs.");
    }
}
