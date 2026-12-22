using UnityEngine;
using UnityEngine.UI;

public class HudMessage : MonoBehaviour
{
    public Text label;
    public CanvasGroup group;
    public float holdTime = 3f;
    public float fadeTime = 0.5f;

    float timer;
    bool important;

    void Start()
    {
        group.alpha = 0f;
    }

    public void Show(string text, bool priority = true)
    {
        if (important && !priority && timer > fadeTime) return;
        important = priority;
        label.text = text;
        timer = holdTime + fadeTime;
        group.alpha = 1f;
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        group.alpha = Mathf.Clamp01(timer / fadeTime);
    }
}
