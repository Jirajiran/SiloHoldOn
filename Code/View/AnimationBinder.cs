using UnityEngine;

public class AnimationBinder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StageUnit unit;
    [SerializeField] private MovementBase movement;
    [SerializeField] private Weapon weapon;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Animator parameter names")]
    [SerializeField] private string moveXParam = "moveX";
    [SerializeField] private string moveYParam = "moveY";
    [SerializeField] private string lastMoveXParam = "lastMoveX";
    [SerializeField] private string lastMoveYParam = "lastMoveY";
    [SerializeField] private string spawnTrigger = "Spawn";
    [SerializeField] private string fireTrigger = "Fire";
    [SerializeField] private string deadBool = "Dead";

    private Vector2 lastMove = Vector2.up;
    private bool hasSpawned;

    private void Awake()
    {
        if (unit == null) unit = GetComponent<StageUnit>();
        if (movement == null) movement = GetComponent<MovementBase>();
        if (weapon == null) weapon = GetComponentInChildren<Weapon>();
        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        if (unit != null) unit.OnUnitDied += OnUnitDied;
        if (weapon != null) weapon.OnShotFired += OnWeaponShotFired;
        ApplySpawnTrigger();
    }

    private void Update()
    {
        if (animator == null || unit == null || unit.IsDead) return;

        animator.SetFloat(moveXParam, lastMove.x);
        animator.SetFloat(moveYParam, lastMove.y);
        animator.SetFloat(lastMoveXParam, lastMove.x);
        animator.SetFloat(lastMoveYParam, lastMove.y);
    }

    public void SetMoveDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            lastMove = direction.normalized;
        }
    }

    public void TriggerFire()
    {
        if (animator == null) return;
        animator.SetTrigger(fireTrigger);
    }

    public void ApplySpriteAndAnimator(Sprite sprite, RuntimeAnimatorController controller)
    {
        if (spriteRenderer != null && sprite != null) spriteRenderer.sprite = sprite;
        if (animator != null && controller != null) animator.runtimeAnimatorController = controller;
    }

    private void OnWeaponShotFired(ShotSnapshot snapshot)
    {
        TriggerFire();
    }

    private void ApplySpawnTrigger()
    {
        if (animator == null) return;
        if (!hasSpawned)
        {
            hasSpawned = true;
            animator.SetTrigger(spawnTrigger);
        }
    }

    private void OnUnitDied()
    {
        if (animator != null) animator.SetBool(deadBool, true);
    }

    private void OnDestroy()
    {
        if (unit != null) unit.OnUnitDied -= OnUnitDied;
    }
}
