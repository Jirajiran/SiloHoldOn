using UnityEngine;

public enum MovementType
{
    Normal,
    Wheel,
    Dash,
}

public struct MoveResult
{
    public Vector2 direction;
    public float distance;
    public bool hitObstacle;

    public MoveResult(Vector2 direction, float distance, bool hitObstacle)
    {
        this.direction = direction;
        this.distance = distance;
        this.hitObstacle = hitObstacle;
    }
}

public abstract class MovementBase : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected LayerMask obstacleLayerMask;
    [SerializeField] protected int notThroughLayerMask = -1;
    [SerializeField] protected float rotationSpeed = 360f;
    [SerializeField] private StageUnit ownerUnit;
    [SerializeField] protected Transform pivot;
    private Quaternion targetRotation;
    public void SetOwnerUnit(StageUnit stageUnit)
    {
        ownerUnit = stageUnit;
        if (ownerUnit != null)
        {
            moveSpeed = ownerUnit.MoveSpeed;
        }
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void SetPivot(Transform pivotTransform)
    {
        pivot = pivotTransform;
    }

    public void RotateTowards(Vector2 aimDirection)
    {
        if (pivot == null) return;
        if (aimDirection.sqrMagnitude <= 0f) return;

        float targetAngle = -Mathf.Atan2(aimDirection.x, aimDirection.y) * Mathf.Rad2Deg;
        targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
    }

    public void UpdateRotation(float deltaTime)
    {
        if (pivot == null) return;
        pivot.rotation = Quaternion.RotateTowards(pivot.rotation, targetRotation, rotationSpeed * deltaTime);
    }

    public abstract MoveResult TickMove(Vector2 desiredDirection, float deltaTime);

    public virtual bool CanMoveTo(Vector2 targetPos)
    {
        return true;
    }

    public void UpdateMovement(float deltaTime)
    {
    }
}