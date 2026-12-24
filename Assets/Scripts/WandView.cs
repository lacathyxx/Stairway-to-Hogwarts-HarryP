using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class WandView : MonoBehaviour
{
    public const float ImpactTime = 0.30f;
    public float CastAge => Time.time - lastCast;
    public bool Ready => CastAge > 0.55f;
    public Vector3 Impact { get; private set; }
    public Vector3 Tip => transform.TransformPoint(Vector3.forward);
    public Camera View { get; private set; }

    CharacterController controller;
    PlayerInteractor player;
    MeshRenderer model;
    Mesh mesh;
    Material material;
    float lastCast = float.NegativeInfinity;
    float draw, stride;
    Vector2 sway;

    public void Initialize(Camera view, CharacterController owner)
    {
        View = view;
        controller = owner;
        player = owner.GetComponent<PlayerInteractor>();
        transform.SetParent(view.transform, false);
        mesh = BuildWand();
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        material = new Material(Resources.Load<Shader>("Wand"));
        model = gameObject.AddComponent<MeshRenderer>();
        model.sharedMaterial = material;
        model.shadowCastingMode = ShadowCastingMode.Off;
        model.receiveShadows = false;
        model.enabled = false;
    }

    public void Cast(Vector3 point)
    {
        Impact = point;
        lastCast = Time.time;
    }

    void LateUpdate()
    {
        model.enabled = player.Equipped;
        if (!player.Equipped)
        {
            draw = 0f;
            lastCast = float.NegativeInfinity;
            return;
        }
        draw = Mathf.MoveTowards(draw, 1f, Time.deltaTime * 5f);

        float speed = controller.isGrounded ? Mathf.Clamp01(controller.velocity.magnitude / 4f) : 0f;
        stride += speed * 9f * Time.deltaTime;
        var mouse = Mouse.current;
        Vector2 look = mouse != null && Cursor.lockState == CursorLockMode.Locked ? mouse.delta.ReadValue() : Vector2.zero;
        sway = Vector2.Lerp(sway, Vector2.ClampMagnitude(look * -0.001f, 0.035f), 12f * Time.deltaTime);
        float rise = Mathf.SmoothStep(-0.65f, 0f, draw) + Mathf.Sin(Time.time * 2f) * 0.005f;
        rise += Mathf.Sin(stride * 2f) * 0.009f * speed;
        float flick = Mathf.Sin(Mathf.Clamp01(CastAge / 0.36f) * Mathf.PI);

        // Work in viewport units so the grip remains on screen at different aspect ratios.
        Vector3 grip = LocalPoint(0.86f + speed * Mathf.Sin(stride) * 0.01f, -0.075f + rise, 0.50f);
        Vector3 tip = LocalPoint(0.64f + sway.x - flick * 0.07f, 0.46f + rise + sway.y + flick * 0.09f, 0.97f);
        transform.localPosition = grip;
        transform.localRotation = Quaternion.LookRotation(tip - grip);
        transform.localScale = Vector3.one * Vector3.Distance(grip, tip);
    }

    Vector3 LocalPoint(float x, float y, float depth)
    {
        float height = 2f * depth * Mathf.Tan(View.fieldOfView * Mathf.Deg2Rad * 0.5f);
        return new Vector3((x - 0.5f) * View.aspect * height, (y - 0.5f) * height, depth);
    }

    // Revolve a carved grip, ferrules and tapered shaft about the local Z axis.
    static Mesh BuildWand()
    {
        const int sides = 16;
        var points = new List<Vector3>();
        var colors = new List<Color>();
        var indices = new List<int>();
        void Ring(float z, float radius, bool brass = false)
        {
            int start = points.Count;
            for (int i = 0; i < sides; i++)
            {
                float angle = 2f * Mathf.PI * i / sides;
                points.Add(new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, z));
                colors.Add(brass ? Color.white : Color.black);
                if (start == 0) continue;
                int a = start + i, b = start + (i + 1) % sides;
                indices.Add(a - sides); indices.Add(b - sides); indices.Add(a);
                indices.Add(a); indices.Add(b - sides); indices.Add(b);
            }
        }
        Ring(0, 0.04f);
        for (int i = 1; i <= 9; i++)
        {
            Ring(i * 0.03f, 0.035f);
            Ring(i * 0.03f + 0.009f, 0.039f);
        }
        Ring(0.29f, 0.041f, true);
        Ring(0.315f, 0.041f, true);
        Ring(0.33f, 0.029f);
        Ring(0.36f, 0.026f);
        Ring(0.37f, 0.03f, true);
        Ring(0.38f, 0.03f, true);
        Ring(0.395f, 0.024f);
        Ring(0.53f, 0.018f);
        Ring(0.91f, 0.009f);
        Ring(0.92f, 0.01f, true);
        Ring(0.932f, 0.01f, true);
        Ring(0.94f, 0.009f);
        Ring(0.995f, 0.007f);
        Ring(1, 0);
        var result = new Mesh { name = "Walnut wand" };
        result.SetVertices(points);
        result.SetColors(colors);
        result.SetTriangles(indices, 0);
        result.RecalculateNormals();
        return result;
    }

    void OnDestroy()
    {
        Destroy(mesh);
        Destroy(material);
    }
}
