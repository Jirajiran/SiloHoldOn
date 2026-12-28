using UnityEngine;

public class DrivenInputBot : InputDriven
{
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float priorityScore = 1f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private WeaponFireMode defaultFireMode = WeaponFireMode.Straight;
    [SerializeField] private bool useUnitPriorityLayer = true;
    
    private bool shouldFire = false;
    private bool shouldMove = false;

    private Vector2 desiredDirection = Vector2.zero;
    private Vector2 aimDirection = Vector2.up;
    private Transform targetTransform;
    private Vector2 currentPosition;

    protected override void Awake()
    {
        base.Awake();

        currentPosition = transform.position;

        if (unit != null)
        {
            moveSpeed = unit.MoveSpeed;
        }
    }

    protected override void Update()
    {
        currentPosition = transform.position;
        TickDecision();
    }

    private void TickDecision()
    {
        currentPosition = transform.position;

        EvaluateIntent();

        if (unit != null)
        {
            desiredDirection = aimDirection;
        }

        if (movement != null)
        {
            movement.RotateTowards(aimDirection.normalized);
            movement.UpdateRotation(Time.deltaTime);
        }
        else if (weapon != null)
        {
            weapon.SetAimDirection(aimDirection.normalized);
        }

        if (shouldFire && weapon != null)
        {
            weapon.OnFirePressed(defaultFireMode, null);
        }

        shouldFire = false;
        shouldMove = false;
    }

    protected virtual void EvaluateIntent()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, aggroRange);
        Transform closestTarget = null;
        float closestDistance = Mathf.Infinity;

        foreach (var collider in colliders)
        {
            if (collider.transform == transform) continue;

            float distance = Vector2.Distance(transform.position, collider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = collider.transform;
            }
        }

        targetTransform = closestTarget;

        if (closestTarget != null)
        {
            Vector2 toTarget = (Vector2)closestTarget.position - currentPosition;
            if (toTarget.sqrMagnitude > Mathf.Epsilon)
            {
                aimDirection = toTarget.normalized;
            }
            else
            {
                aimDirection = Vector2.zero;
            }

            if (closestDistance <= attackRange)
            {
                shouldFire = true;
            }
        }
        else
        {
            aimDirection = Vector2.zero;
            shouldFire = false;
        }
    }

    public void SetMoveDirection(Vector2 direction)
    {
        desiredDirection = direction.normalized;
    }

    public void SetAimPosition(Vector2 aimWorldPos)
    {
        Vector2 toAim = (Vector2)aimWorldPos - currentPosition;
        if (toAim.sqrMagnitude > Mathf.Epsilon)
        {
            aimDirection = toAim.normalized;
        }
    }

    public void ReceiveDamage(in DamagePacket packet)
    {
        if (unit != null)
        {
            unit.ApplyFinalDamage(in packet);
        }
    }

    public void OnShotFired()
    {
        Debug.Log($"{name}: Bot received shot fired event");
    }

    public void SetTargetPriorityScore(float score)
    {
        priorityScore = score;
    }

    public void SetTargetPriorityLayer(BotPriorityLayer layer)
    {
        if (useUnitPriorityLayer && unit != null)
        {
            unit.priorityLayer = layer;
        }
    }
}