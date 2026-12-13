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

    public bool addRailing = true;
    public Material railingMaterial;
    public float railingHeight = 1f;
    public int barEveryNSteps = 1;
    public int railingSkipBottom = 2;
    public int railingSkipTop = 2;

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
            var step = CreatePart($"Step_{i}", material);
            step.transform.localScale = new Vector3(width, h, d);
            step.transform.localPosition = new Vector3(width / 2f, h * i + h / 2f, d * i + d / 2f);
        }

        float length = Mathf.Sqrt(totalRise * totalRise + totalRun * totalRun);
        float angle = Mathf.Atan2(totalRise, totalRun) * Mathf.Rad2Deg;
        float surfaceY = totalRise / 2f + h / 2f;

        var ramp = new GameObject("RampCollider");
        Undo.RegisterCreatedObjectUndo(ramp, "Build Stairs");
        ramp.transform.SetParent(transform, false);
        ramp.transform.localPosition = new Vector3(width / 2f, surfaceY, totalRun / 2f);
        ramp.transform.localRotation = Quaternion.Euler(-angle, 0, 0);
        ramp.AddComponent<BoxCollider>().size = new Vector3(width, 0.05f, length);

        if (addRailing)
        {
            Material rm = railingMaterial ? railingMaterial : material;
            int first = Mathf.Clamp(railingSkipBottom, 0, stepCount - 1);
            int last = Mathf.Clamp(stepCount - railingSkipTop, first + 1, stepCount);
            float z0 = d * first;
            float z1 = d * last;
            float zMid = (z0 + z1) / 2f;
            float segLength = (z1 - z0) / Mathf.Cos(angle * Mathf.Deg2Rad);
            float yMid = h / 2f + totalRise / totalRun * zMid;

            foreach (float x in new[] { 0.05f, width - 0.05f })
            {
                var rail = CreatePart("Rail", rm);
                rail.transform.localPosition = new Vector3(x, yMid + railingHeight, zMid);
                rail.transform.localRotation = Quaternion.Euler(-angle, 0, 0);
                rail.transform.localScale = new Vector3(0.08f, 0.08f, segLength);

                for (int i = first; i < last; i += Mathf.Max(1, barEveryNSteps))
                {
                    var bar = CreatePart("Bar", rm);
                    bar.transform.localPosition = new Vector3(x, h * (i + 1) + railingHeight / 2f, d * i + d / 2f);
                    bar.transform.localScale = new Vector3(0.05f, railingHeight, 0.05f);
                }

                var guard = new GameObject("RailingCollider");
                Undo.RegisterCreatedObjectUndo(guard, "Build Stairs");
                guard.transform.SetParent(transform, false);
                guard.transform.localPosition = new Vector3(x, yMid + railingHeight / 2f, zMid);
                guard.transform.localRotation = Quaternion.Euler(-angle, 0, 0);
                guard.AddComponent<BoxCollider>().size = new Vector3(0.1f, railingHeight, segLength);
            }
        }
#endif
    }

#if UNITY_EDITOR
    GameObject CreatePart(string partName, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Undo.RegisterCreatedObjectUndo(go, "Build Stairs");
        go.name = partName;
        go.transform.SetParent(transform, false);
        Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }
#endif
}