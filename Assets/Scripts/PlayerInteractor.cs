using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(10)]
public class PlayerInteractor : MonoBehaviour
{
    public Transform cameraTransform;
    public float reach = 2.5f;
    public float spellRange = 20f;

    public bool Equipped { get; private set; }
    public RotatingStair Stair { get; private set; }
    public WandView Wand { get; private set; }
    float scrollReady;

    CharacterController controller;
    Transform ground;
    bool lockedLastFrame;

    public Door Target { get; private set; }
    public RotatingStair Ride => ground ? ground.GetComponentInParent<RotatingStair>() : null;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Wand = new GameObject("Wand").AddComponent<WandView>();
        Wand.Initialize(cameraTransform.GetComponent<Camera>(), controller);
    }

    void Update()
    {
        if (!controller.isGrounded) ground = null;
        Target = null;
        Stair = null;
        bool active = lockedLastFrame && Cursor.lockState == CursorLockMode.Locked;
        lockedLastFrame = Cursor.lockState == CursorLockMode.Locked;
        if (!active) return; // A click that recaptures the cursor is not a cast.

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        bool scroll = mouse != null && mouse.scroll.ReadValue().y != 0f;
        if (keyboard != null && keyboard.digit2Key.wasPressedThisFrame) Equipped = false;
        else if (keyboard != null && keyboard.digit1Key.wasPressedThisFrame) Equipped = true;
        else if (scroll && Time.time >= scrollReady) Equipped = !Equipped;
        if (scroll) scrollReady = Time.time + 0.15f;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Max(reach, spellRange), ~0, QueryTriggerInteraction.Ignore)) return;

        bool click = mouse != null && mouse.leftButton.wasPressedThisFrame;
        if (hit.distance <= reach) Target = hit.collider.GetComponentInParent<Door>();
        if (Target)
        {
            if ((keyboard != null && keyboard.eKey.wasPressedThisFrame) || (click && !Equipped)) Target.Open();
            return;
        }

        if (hit.distance > spellRange) return;
        var stair = hit.collider.GetComponentInParent<RotatingStair>();
        if (!stair || stair.automatic) return;
        Stair = stair;
        if (Equipped && click && Wand.Ready && Stair.TryCast(WandView.ImpactTime))
            Wand.Cast(hit.point);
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
