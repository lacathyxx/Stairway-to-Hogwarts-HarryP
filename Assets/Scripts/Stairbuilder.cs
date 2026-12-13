using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class StairBuilder : MonoBehaviour
{
    public Material material;
    public float width = 2f;
    public float totalRise = 4f;
    public float totalRun = 12f;
    public int stepCount = 20;

    [ContextMenu("Build Stairs")]
    void BuildStairs()
    {
#if UNITY_EDITOR
        for (int i = transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);

        float h = totalRise / stepCount;
        float d = totalRun / stepCount;

        for (int i = 0; i < stepCount; i++)
        {
            var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(step, "Build Stairs");
            step.name = $"Step_{i}";
            step.transform.SetParent(transform, false);
            step.transform.localScale = new Vector3(width, h, d);
            step.transform.localPosition = new Vector3(width / 2f, h * i + h / 2f, d * i + d / 2f);
            Object.DestroyImmediate(step.GetComponent<BoxCollider>());
            if (material) step.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        var ramp = new GameObject("RampCollider");
        Undo.RegisterCreatedObjectUndo(ramp, "Build Stairs");
        ramp.transform.SetParent(transform, false);
        float length = Mathf.Sqrt(totalRise * totalRise + totalRun * totalRun);
        float angle = Mathf.Atan2(totalRise, totalRun) * Mathf.Rad2Deg;
        ramp.transform.localPosition = new Vector3(width / 2f, totalRise / 2f + h / 2f, totalRun / 2f);
        ramp.transform.localRotation = Quaternion.Euler(-angle, 0, 0);
        ramp.AddComponent<BoxCollider>().size = new Vector3(width, 0.05f, length);
#endif
    }
}