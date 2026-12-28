using UnityEngine;

public class MovementNormal : MovementBase
{
    [SerializeField] private float checkDistance = 0.5f;
    [SerializeField] private float checkHeight = 1f;
    [SerializeField] private float recoveryTime = 0.2f;

    private Vector2 lastValidDirection = Vector2.zero;
    private float lastRecoveryTimer = 0f;

    public override MoveResult TickMove(Vector2 desiredDirection, float deltaTime)

    {
        Vector2 dir = desiredDirection.normalized;
        Vector2 checkOrigin = (Vector2)transform.position + (dir * 0.1f);
        float checkRadius = 0.3f;

        
        Collider2D hitCollider = Physics2D.OverlapCircle(checkOrigin, checkRadius, obstacleLayerMask);

        float moveDistance = moveSpeed * deltaTime;
        bool canMove = hitCollider == null;

        if (!canMove)
        {
            moveDistance = 0f;
            lastRecoveryTimer = recoveryTime;
        }
        else if (lastRecoveryTimer > 0f)
        {
            lastRecoveryTimer -= deltaTime;
        }

        lastValidDirection = canMove ? dir : Vector2.zero;

        return new MoveResult(
            direction: lastValidDirection,
            distance: moveDistance,
            hitObstacle: !canMove
        );
    }

    public override bool CanMoveTo(Vector2 targetPos)
    {
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.yellow;
        Vector2 checkOrigin = (Vector2)transform.position + (lastValidDirection * 0.1f);
        Gizmos.DrawWireSphere(checkOrigin, 0.3f);
    }
}