using UnityEngine;
using UnityEngine.InputSystem;

public class DrivenInputPlayer : InputDriven
{
    [SerializeField] private bool useMouseAim = true;
    [SerializeField] private float moveSpeedFactor = 1f;

    private Vector2 moveInput = Vector2.zero;
    private Vector2 aimInput = Vector2.zero;
    private bool fireInput = false;
    private bool interactInput = false;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        ReadInput();
        ProcessInput();
    }

    private void ReadInput()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;

        if (useMouseAim && Camera.main != null)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = -Camera.main.transform.position.z;
            Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);

            Vector2 toMouse = (Vector2)worldMousePos - (Vector2)transform.position;
            aimInput = toMouse.sqrMagnitude > 0.0001f ? toMouse.normalized : Vector2.up;
        }
        else
        {
            aimInput = Vector2.up;
        }

        fireInput = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
        interactInput = Input.GetKeyDown(KeyCode.E);
    }

    private void ProcessInput()
    {
        if (movement != null)
        {
            var moveResult = movement.TickMove(moveInput, Time.deltaTime);
            if (moveResult.distance > 0f)
            {
                transform.position += (Vector3)(moveResult.direction * moveResult.distance);
            }
        }

        if (movement != null)
        {
            movement.RotateTowards(aimInput);
            movement.UpdateRotation(Time.deltaTime);
        }
        else if (weapon != null)
        {
            weapon.SetAimDirection(aimInput);
        }

        if (fireInput && weapon != null)
        {
            weapon.OnFirePressed(WeaponFireMode.Straight, null);
        }

        if (interactInput && unit != null)
        {
            Debug.Log("DrivenInputPlayer: Interact with environment");
        }
    }

    private void OnMoveInput(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnAimInput(InputValue value)
    {
        if (!useMouseAim)
        {
            aimInput = value.Get<Vector2>().normalized;
        }
    }

    private void OnFireInput(InputValue value)
    {
        fireInput = value.isPressed;
    }

    private void OnInteractInput(InputValue value)
    {
        interactInput = value.isPressed;
    }
}
