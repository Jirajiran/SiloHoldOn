using UnityEngine;
using UnityEngine.InputSystem;

public enum InputCommandType
{
    Fire,
    Move,
    Aim,
    Interact,
    SwapWeapon,
    Other,
}

public struct InputCommand
{
    public InputCommandType commandType;
    public Vector2 moveDirection;
    public Vector2 aimWorldPos;
    public WeaponFireMode fireMode;
    public int weaponIndex;
    public string commandPayload;
}

public abstract class InputDriven : MonoBehaviour
{
    [SerializeField] protected StageUnit unit;
    [SerializeField] protected Weapon weapon;
    [SerializeField] protected MovementBase movement;


    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string aimActionName = "Aim";
    [SerializeField] private string fireActionName = "Fire";
    [SerializeField] private string interactActionName = "Interact";

    // Cooldown ถูกควบคุมโดย Weapon ตัวเดียว ไม่ต้องมีชั้น input ซ้อนอีก

    protected virtual string UnitName => unit?.name ?? "Unknown";

    protected virtual void Awake()
    {
        if (unit == null)
        {
            unit = GetComponent<StageUnit>();
            if (unit == null)
            {
                Debug.LogError($"{name}: No StageUnit component found on InputDriven!");
                enabled = false;
                return;
            }
        }

        if (weapon == null)
        {
            weapon = GetComponent<Weapon>();
            if (weapon == null)
            {
                var weapons = unit.GetComponentInChildren<Weapon>();
                if (weapons != null)
                {
                    weapon = weapons;
                }
                else
                {
                    Debug.LogError($"{name}: No Weapon component found on Unit!");
                    enabled = false;
                    return;
                }
            }
        }

        if (movement == null)
        {
            movement = GetComponent<MovementBase>();
        }

    }

    protected virtual void Update()
    {
    }

    protected virtual void ProcessInput()
    {
    }

    protected bool CanFire()
    {
        if (weapon != null && weapon.IsOnCooldown())
        {
            return false;
        }

        return true;
    }

    protected virtual void TryFire(WeaponFireMode fireMode)
    {
        if (!CanFire()) return;

        weapon.OnFirePressed(fireMode, null);
    }

    public void SetUnit(StageUnit stageUnit)
    {
        unit = stageUnit;
        if (stageUnit != null)
        {
            weapon = stageUnit.weaponEquip;
        }
    }

    public virtual void OnFireInput(InputValue value)
    {
        if (value.isPressed)
        {
            TryFire(WeaponFireMode.Straight);
        }
    }

    public virtual void OnMoveInput(InputValue value)
    {
    }

    public virtual void OnAimInput(InputValue value)
    {
    }

    public virtual void OnInteractInput(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log($"{UnitName}: Interact input");
        }
    }
}
