using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform leaf;
    public float openAngle = 100f;
    public float openDuration = 1.2f;
    public bool locked;
    [TextArea] public string message;
    public AudioSource sound;
    public HudMessage hud;

    bool open;
    bool busy;

    public bool IsOpen => open;

    public void Open()
    {
        if (open || busy) return;

        if (sound) sound.Play();
        if (hud && message.Length > 0) hud.Show(message);

        if (locked)
        {
            StartCoroutine(Rattle());
            return;
        }

        open = true;
        StartCoroutine(Swing());
    }

    IEnumerator Swing()
    {
        busy = true;
        Quaternion from = leaf.localRotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            leaf.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        busy = false;
    }

    IEnumerator Rattle()
    {
        busy = true;
        Quaternion rest = leaf.localRotation;
        float t = 0f;
        while (t < 0.4f)
        {
            t += Time.deltaTime;
            leaf.localRotation = rest * Quaternion.Euler(0f, Mathf.Sin(t * 70f) * 1.5f, 0f);
            yield return null;
        }
        leaf.localRotation = rest;
        busy = false;
    }
}
