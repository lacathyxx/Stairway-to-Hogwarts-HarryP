using System.Collections;
using UnityEngine;

public class Lever : MonoBehaviour
{
    public RotatingStair stair;
    public Transform handle;
    public float handleAngle = 35f;
    public float pullDuration = 0.3f;
    public AudioSource pullSound;
    public HudMessage hud;

    bool pulled;

    public void Activate(PlayerInteractor player)
    {
        if (stair.IsTurning)
        {
            hud.Show("The staircase is still moving.");
            return;
        }
        if (player.IsStandingOn(stair.steps))
        {
            hud.Show("Step off the staircase first.");
            return;
        }

        pulled = !pulled;
        StartCoroutine(MoveHandle(pulled ? handleAngle : -handleAngle));
        if (pullSound) pullSound.Play();

        hud.Show("The staircase begins to turn...");
        stair.TurnToNext(destination => hud.Show("The staircase now leads to " + destination + "."));
    }

    IEnumerator MoveHandle(float targetAngle)
    {
        Quaternion from = handle.localRotation;
        Quaternion to = Quaternion.Euler(targetAngle, 0f, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / pullDuration;
            handle.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
}
