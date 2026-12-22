using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AreaZone : MonoBehaviour
{
    public string areaName;
    public bool isGoal;
    public HudInterface hud;

    void OnTriggerEnter(Collider other)
    {
        if (hud && other.GetComponent<PlayerInteractor>()) hud.Enter(this);
    }

    void OnTriggerExit(Collider other)
    {
        if (hud && other.GetComponent<PlayerInteractor>()) hud.Exit(this);
    }
}
