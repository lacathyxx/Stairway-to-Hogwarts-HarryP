using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform leaf;
    public Transform secondLeaf;
    public float openAngle = 100f;
    public float openDuration = 1.2f;
    public bool locked;
    [TextArea] public string message;
    public AudioSource sound;
    public AudioClip hingeCreak;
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
        if (sound && hingeCreak) sound.PlayOneShot(hingeCreak, 0.65f);
        StartCoroutine(Swing());
    }

    IEnumerator Swing()
    {
        busy = true;
        Quaternion from = leaf.localRotation;
        Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
        Quaternion from2 = secondLeaf ? secondLeaf.localRotation : Quaternion.identity;
        Quaternion to2 = from2 * Quaternion.Euler(0f, -openAngle, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            float k = Mathf.SmoothStep(0f, 1f, t);
            leaf.localRotation = Quaternion.Slerp(from, to, k);
            if (secondLeaf) secondLeaf.localRotation = Quaternion.Slerp(from2, to2, k);
            yield return null;
        }
        busy = false;
    }

    IEnumerator Rattle()
    {
        busy = true;
        Quaternion rest = leaf.localRotation;
        Quaternion rest2 = secondLeaf ? secondLeaf.localRotation : Quaternion.identity;
        float t = 0f;
        while (t < 0.4f)
        {
            t += Time.deltaTime;
            float a = Mathf.Sin(t * 70f) * 1.5f;
            leaf.localRotation = rest * Quaternion.Euler(0f, a, 0f);
            if (secondLeaf) secondLeaf.localRotation = rest2 * Quaternion.Euler(0f, -a, 0f);
            yield return null;
        }
        leaf.localRotation = rest;
        if (secondLeaf) secondLeaf.localRotation = rest2;
        busy = false;
    }
}
