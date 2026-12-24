using System.Collections;
using UnityEngine;

public class RotatingStair : MonoBehaviour
{
    [System.Serializable]
    public class Stop
    {
        public string destination;
        public float yaw;
    }

    public string title = "The staircase";
    public Stop[] stops;
    public int startStop = 0;
    public bool automatic;
    public float startDelay = 4f;
    public float waitTime = 7f;
    public float warningTime = 1f;
    public float turnDuration = 2.5f;
    public float shakeAngle = 0.6f;
    public float noticeDistance = 3f;
    public AudioSource turnSound;
    public PlayerInteractor rider;
    public HudMessage hud;

    int current;
    float yaw;
    Collider[] parts;
    MeshRenderer[] rails;

    public bool IsTurning { get; private set; }
    public string Destination => stops[current].destination;

    void Start()
    {
        parts = GetComponentsInChildren<Collider>();
        rails = System.Array.FindAll(GetComponentsInChildren<MeshRenderer>(), r => r.name == "Rail");
        current = startStop;
        SetYaw(stops[current].yaw);
        if (automatic) StartCoroutine(Cycle());
    }

    IEnumerator Cycle()
    {
        yield return new WaitForSeconds(startDelay);
        while (true)
        {
            yield return new WaitForSeconds(waitTime);
            yield return Advance(0f);
        }
    }

    public void Highlight(bool on)
    {
        MaterialPropertyBlock tint = null;
        if (on)
        {
            tint = new MaterialPropertyBlock();
            tint.SetColor("_BaseColor", new Color(0.5f, 1.65f, 2.4f));
        }
        foreach (var rail in rails) rail.SetPropertyBlock(tint);
    }

    public bool TryCast(float impactDelay)
    {
        if (automatic || IsTurning || !isActiveAndEnabled) return false;
        StartCoroutine(Advance(impactDelay));
        return true;
    }

    IEnumerator Advance(float impactDelay)
    {
        IsTurning = true;
        if (impactDelay > 0f) yield return new WaitForSeconds(impactDelay);
        yield return Shake();
        current = (current + 1) % stops.Length;
        yield return Turn(stops[current].yaw);
        IsTurning = false;
    }

    IEnumerator Shake()
    {
        if (Riding()) Show("Hold on, the staircase is moving!");
        if (turnSound) turnSound.Play();
        float baseYaw = yaw;
        float t = 0f;
        while (t < warningTime)
        {
            t += Time.deltaTime;
            SetYaw(baseYaw + Mathf.Sin(t * 60f) * shakeAngle);
            yield return null;
        }
        SetYaw(baseYaw);
    }

    IEnumerator Turn(float targetYaw)
    {
        float startYaw = yaw;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / turnDuration;
            SetYaw(Mathf.LerpAngle(startYaw, targetYaw, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }

        SetYaw(targetYaw);
        if (Riding()) Show("The staircase now leads to " + Destination + ".");
        else if (Waiting()) Show(title + " now leads to " + Destination + ".");
    }

    void SetYaw(float newYaw)
    {
        float delta = Mathf.DeltaAngle(yaw, newYaw);
        yaw = newYaw;
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        if (rider && delta != 0f && rider.IsStandingOn(transform))
            rider.Carry(transform.position, Quaternion.Euler(0f, delta, 0f));
    }

    bool Riding()
    {
        return rider && rider.Ride == this;
    }

    bool Waiting()
    {
        if (!rider || rider.Ride != null) return false;
        Vector3 feet = rider.transform.position + Vector3.down;
        foreach (var part in parts)
        {
            if (!part.enabled) continue;
            var mesh = part as MeshCollider;
            Vector3 closest = mesh && !mesh.convex ? part.bounds.ClosestPoint(feet) : part.ClosestPoint(feet);
            Vector3 offset = closest - feet;
            if (Mathf.Abs(offset.y) < 1.5f && new Vector2(offset.x, offset.z).magnitude < noticeDistance) return true;
        }
        return false;
    }

    void Show(string text)
    {
        if (hud) hud.Show(text, false);
    }
}
