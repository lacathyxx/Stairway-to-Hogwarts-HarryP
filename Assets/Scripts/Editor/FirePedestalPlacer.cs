using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class FirePedestalPlacer
{
    const string PrefabPath = "Assets/Prefabs/Fire_Pedestal.prefab";
    const string GroupName = "EntranceHall_FirePedestals";

    const float LeftX = 12.8f;
    const float RightX = 17.2f;
    const float FirstZ = -22.5f;
    const float Spacing = 3f;
    const int CountPerSide = 8;

    [MenuItem("Tools/Stairway/Place Fire Pedestals")]
    public static void Place()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogError("Fire_Pedestal prefab not found at " + PrefabPath);
            return;
        }

        var old = GameObject.Find(GroupName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        var group = new GameObject(GroupName);
        Undo.RegisterCreatedObjectUndo(group, "Place Fire Pedestals");

        for (int i = 0; i < CountPerSide; i++)
        {
            float z = FirstZ + i * Spacing;
            Create(prefab, group.transform, $"Fire_Pedestal_L{i + 1}", new Vector3(LeftX, 0f, z), i % 2 == 0);
            Create(prefab, group.transform, $"Fire_Pedestal_R{i + 1}", new Vector3(RightX, 0f, z), i % 2 == 1);
        }

        EditorSceneManager.MarkSceneDirty(group.scene);
        Selection.activeGameObject = group;
        Debug.Log("Placed " + CountPerSide * 2 + " fire pedestals.");
    }

    static void Create(GameObject prefab, Transform parent, string name, Vector3 pos, bool withLight)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        Undo.RegisterCreatedObjectUndo(go, "Place Fire Pedestals");
        go.name = name;
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.identity;

        var light = go.GetComponentInChildren<Light>(true);
        if (light != null) light.enabled = withLight;
        var flicker = go.GetComponentInChildren<FireFlicker>(true);
        if (flicker != null) flicker.enabled = withLight;
    }
}
