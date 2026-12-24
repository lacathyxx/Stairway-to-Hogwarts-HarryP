using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudInterface : MonoBehaviour
{
    public PlayerInteractor player;
    public HudMessage messages;
    public Image crosshair;
    public Text prompt;
    public Text area;
    public Text goal;
    public string goalText = "Goal: find the trophy room on the top floor";
    public Color highlight = new Color(1.7f, 1.45f, 1.1f, 1f);

    readonly List<AreaZone> zones = new List<AreaZone>();
    MaterialPropertyBlock block;
    Door highlighted;
    RotatingStair highlightedStair;
    bool goalReached;

    void Start()
    {
        block = new MaterialPropertyBlock();
        goal.text = goalText;
        area.text = "";
        var hotbar = new GameObject("Hotbar", typeof(RectTransform)).AddComponent<WandHud>();
        hotbar.transform.SetParent(transform, false);
        hotbar.Initialize(player, prompt.font);
    }

    void LateUpdate()
    {
        Door target = player.Target != null && !player.Target.IsOpen ? player.Target : null;
        SetHighlight(target);

        var stair = player.Stair;
        var aimed = stair && player.Equipped && !stair.IsTurning ? stair : null;
        if (highlightedStair != aimed)
        {
            if (highlightedStair) highlightedStair.Highlight(false);
            highlightedStair = aimed;
            if (aimed) aimed.Highlight(true);
        }
        crosshair.rectTransform.localScale = Vector3.one * (target || aimed ? 1.4f : 0.8f);
        crosshair.color = target ? new Color(1f, 0.85f, 0.5f) : aimed ? WandHud.Magic : new Color(1f, 1f, 1f, 0.8f);

        if (Cursor.lockState != CursorLockMode.Locked) prompt.text = "Click to continue";
        else if (target) prompt.text = "[E] Open door";
        else if (!stair || !player.Equipped) prompt.text = "";
        else prompt.text = stair.IsTurning ? "Staircase moving..." : "[LMB] Rotate staircase";

        RotatingStair ride = player.Ride;
        if (ride) area.text = ride.title;
        else if (zones.Count > 0) area.text = zones[zones.Count - 1].areaName;
    }

    public void Enter(AreaZone zone)
    {
        zones.Remove(zone);
        zones.Add(zone);
        if (!zone.isGoal || goalReached) return;

        goalReached = true;
        int seconds = Mathf.FloorToInt(Time.timeSinceLevelLoad);
        string time = seconds / 60 + ":" + (seconds % 60).ToString("00");
        goal.text = "Goal reached in " + time;
        if (messages) messages.Show("You reached the trophy room in " + time + ". Well done!");
    }

    public void Exit(AreaZone zone)
    {
        zones.Remove(zone);
    }

    void SetHighlight(Door door)
    {
        if (door == highlighted) return;
        Paint(highlighted, false);
        highlighted = door;
        Paint(highlighted, true);
    }

    void Paint(Door door, bool on)
    {
        if (!door) return;
        foreach (Transform leaf in new[] { door.leaf, door.secondLeaf })
        {
            if (!leaf) continue;
            foreach (Renderer r in leaf.GetComponentsInChildren<Renderer>())
            {
                if (!on)
                {
                    r.SetPropertyBlock(null);
                    continue;
                }
                block.Clear();
                block.SetColor("_BaseColor", r.sharedMaterial.GetColor("_BaseColor") * highlight);
                r.SetPropertyBlock(block);
            }
        }
    }
}
