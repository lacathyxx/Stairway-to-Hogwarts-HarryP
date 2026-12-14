using UnityEngine;

public class FloatingCandles : MonoBehaviour
{
    public float amplitude = 0.07f;
    public float speed = 0.7f;
    public float flameFlicker = 0.25f;

    Transform[] candles;
    Transform[] flames;
    Vector3[] basePositions;
    Vector3[] flameScales;
    float[] phases;

    void Start()
    {
        int n = transform.childCount;
        candles = new Transform[n];
        flames = new Transform[n];
        basePositions = new Vector3[n];
        flameScales = new Vector3[n];
        phases = new float[n];
        for (int i = 0; i < n; i++)
        {
            candles[i] = transform.GetChild(i);
            basePositions[i] = candles[i].localPosition;
            flames[i] = candles[i].Find("Flame");
            if (flames[i] != null) flameScales[i] = flames[i].localScale;
            phases[i] = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < candles.Length; i++)
        {
            float s = Mathf.Sin(t * speed + phases[i]);
            candles[i].localPosition = basePositions[i] + Vector3.up * s * amplitude;
            if (flames[i] != null)
            {
                float f = 1f + (Mathf.PerlinNoise(t * 6f, phases[i]) - 0.5f) * flameFlicker * 2f;
                flames[i].localScale = new Vector3(flameScales[i].x, flameScales[i].y * f, flameScales[i].z);
            }
        }
    }
}
