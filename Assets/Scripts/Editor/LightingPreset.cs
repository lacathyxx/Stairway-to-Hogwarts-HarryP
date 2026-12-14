using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LightingPreset
{
    const float SunIntensity = 1.2f;
    static readonly Color Ambient = new Color(0.42f, 0.4f, 0.42f);
    const float Reflections = 1f;

    [MenuItem("Tools/Stairway/Lighting: Medium")]
    public static void Apply()
    {
        Light sun = null;
        foreach (var l in Resources.FindObjectsOfTypeAll<Light>())
        {
            if (l.type != LightType.Directional || EditorUtility.IsPersistent(l) || !l.gameObject.scene.IsValid()) continue;
            sun = l;
            break;
        }

        if (sun == null)
        {
            var go = new GameObject("Directional Light");
            Undo.RegisterCreatedObjectUndo(go, "Lighting Medium");
            sun = go.AddComponent<Light>();
            sun.type = LightType.Directional;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        Undo.RecordObject(sun, "Lighting Medium");
        Undo.RecordObject(sun.gameObject, "Lighting Medium");
        sun.gameObject.SetActive(true);
        sun.enabled = true;
        sun.intensity = SunIntensity;
        sun.color = new Color(1f, 0.93f, 0.82f);

        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Ambient;
        RenderSettings.reflectionIntensity = Reflections;

        EditorSceneManager.MarkSceneDirty(sun.gameObject.scene);
        Debug.Log("Lighting set to medium.");
    }
}
