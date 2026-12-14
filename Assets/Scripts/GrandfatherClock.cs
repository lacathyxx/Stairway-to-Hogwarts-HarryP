using UnityEngine;

public class GrandfatherClock : MonoBehaviour
{
    public Transform pendulum;
    public Transform hourHand;
    public Transform minuteHand;
    public float swingAngle = 7f;
    public float period = 2f;

    void Update()
    {
        if (pendulum != null)
            pendulum.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * Mathf.PI * 2f / period) * swingAngle);

        var now = System.DateTime.Now;
        if (minuteHand != null)
            minuteHand.localRotation = Quaternion.Euler(0f, 0f, -(now.Minute + now.Second / 60f) * 6f);
        if (hourHand != null)
            hourHand.localRotation = Quaternion.Euler(0f, 0f, -((now.Hour % 12) + now.Minute / 60f) * 30f);
    }
}
