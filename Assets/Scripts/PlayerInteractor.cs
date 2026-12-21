using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public Transform cameraTransform;
    public float reach = 2.5f;

    CharacterController controller;
    Transform ground;

    public Lever Target { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Target = null;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Collide))
            Target = hit.collider.GetComponentInParent<Lever>();

        if (!controller.isGrounded) ground = null;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        bool pressed = (keyboard != null && keyboard.eKey.wasPressedThisFrame)
                    || (mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (Target != null && pressed) Target.Activate(this);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f) ground = hit.collider.transform;
    }

    public bool IsStandingOn(Transform root)
    {
        return ground != null && ground.IsChildOf(root);
    }
}
