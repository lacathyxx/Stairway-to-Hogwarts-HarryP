using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fallHeight = -10f;
    public HudMessage hud;
    [TextArea] public string message = "You fell. The castle put you back on solid ground.";

    CharacterController controller;
    PlayerController mover;
    Vector3 lastGround;
    Vector3 startPosition;
    Quaternion startRotation;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mover = GetComponent<PlayerController>();
        startPosition = lastGround = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        if (controller.isGrounded) lastGround = transform.position;
        if (transform.position.y > fallHeight) return;

        Vector3 position = startPosition;
        Quaternion rotation = startRotation;
        float best = float.MaxValue;
        foreach (var point in GameObject.FindGameObjectsWithTag("Respawn"))
        {
            float distance = (point.transform.position - lastGround).sqrMagnitude;
            if (distance < best)
            {
                best = distance;
                position = point.transform.position;
                rotation = Quaternion.Euler(0f, point.transform.eulerAngles.y, 0f);
            }
        }

        transform.SetPositionAndRotation(position, rotation);
        Physics.SyncTransforms();
        lastGround = position;
        if (mover) mover.ResetMotion();
        if (hud) hud.Show(message);
    }
}
