using UnityEngine;

public class MovementWheel : MovementBase
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private float radius = 2f;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float startAngle = 0f;

    private float currentAngle = 0f;
    private Vector2 lastValidPosition = Vector2.zero;

    public override MoveResult TickMove(Vector2 desiredDirection, float deltaTime)
    {
        currentAngle += rotationSpeed * deltaTime;

        float rad = Mathf.Deg2Rad * currentAngle;
        float xOffset = Mathf.Cos(rad) * radius;
        float yOffset = Mathf.Sin(rad) * radius;

        Vector2 newPosition;
        if (centerPoint != null)
        {
            newPosition = centerPoint.position + new Vector3(xOffset, yOffset, 0f);
        }
        else
        {
            newPosition = (Vector2)transform.position + new Vector2(xOffset, yOffset);
        }

        lastValidPosition = newPosition;

        Vector2 moveDirection = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        return new MoveResult(
            direction: moveDirection,
            distance: radius,
            hitObstacle: false
        );
    }

    public void SetCenterPoint(Transform newCenter)
    {
        centerPoint = newCenter;
    }

    public void SetRadius(float newRadius)
    {
        radius = newRadius;
    }

    public void SetRotationSpeed(float newSpeed)
    {
        rotationSpeed = newSpeed;
    }

    public override bool CanMoveTo(Vector2 targetPos)
    {
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || centerPoint == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(centerPoint.position, radius);

        float rad = Mathf.Deg2Rad * currentAngle;
        Vector2 pos = (Vector2)centerPoint.position + new Vector2(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius);
        Gizmos.DrawSphere(pos, 0.2f);
    }
}