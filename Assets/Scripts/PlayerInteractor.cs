using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public Transform cameraTransform;
    public float reach = 2.5f;

    CharacterController controller;
    Transform ground;
    bool lockedLastFrame;

    public Door Target { get; private set; }
    public RotatingStair Ride => ground ? ground.GetComponentInParent<RotatingStair>() : null;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Target = null;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore))
            Target = hit.collider.GetComponentInParent<Door>();

        if (!controller.isGrounded) ground = null;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        bool pressed = (keyboard != null && keyboard.eKey.wasPressedThisFrame)
                    || (mouse != null && mouse.leftButton.wasPressedThisFrame && lockedLastFrame);

        if (Target != null && pressed) Target.Open();
        lockedLastFrame = Cursor.lockState == CursorLockMode.Locked;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f) ground = hit.collider.transform;
    }

    public bool IsStandingOn(Transform root)
    {
        return ground != null && ground.IsChildOf(root);
    }

    public void Carry(Vector3 pivot, Quaternion turn)
    {
        transform.SetPositionAndRotation(pivot + turn * (transform.position - pivot), turn * transform.rotation);
        Physics.SyncTransforms();
    }
}
