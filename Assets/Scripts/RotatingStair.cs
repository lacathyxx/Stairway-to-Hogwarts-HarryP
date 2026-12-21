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

    public Stop[] stops;
    public Transform steps;
    public int startStop = 0;
    public float turnDuration = 2f;
    public AudioSource turnSound;

    int current;

    public bool IsTurning { get; private set; }
    public string Destination => stops[current].destination;

    void Start()
    {
        current = startStop;
        transform.localRotation = Quaternion.Euler(0f, stops[current].yaw, 0f);
    }

    public void TurnToNext(System.Action<string> onArrived)
    {
        if (IsTurning || stops.Length < 2) return;
        current = (current + 1) % stops.Length;
        StartCoroutine(Turn(stops[current].yaw, onArrived));
    }

    IEnumerator Turn(float targetYaw, System.Action<string> onArrived)
    {
        IsTurning = true;
        if (turnSound) turnSound.Play();

        float startYaw = transform.localEulerAngles.y;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / turnDuration;
            float eased = Mathf.SmoothStep(0f, 1f, t);
            transform.localRotation = Quaternion.Euler(0f, Mathf.LerpAngle(startYaw, targetYaw, eased), 0f);
            yield return null;
        }

        transform.localRotation = Quaternion.Euler(0f, targetYaw, 0f);
        if (turnSound) turnSound.Stop();
        IsTurning = false;
        onArrived?.Invoke(Destination);
    }
}
