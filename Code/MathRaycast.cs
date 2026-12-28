using UnityEngine;

public static class MathRaycast
{
    public static Vector2 CalculateDirectionFromYPlus(Vector2 aimWorldPos)
    {
        return (aimWorldPos - Vector2.zero).normalized;
    }

    public static Vector2 AimDirection(Vector2 muzzlePos, Vector2 aimWorldPos)
    {
        Vector2 toTarget = aimWorldPos - muzzlePos;
        if (toTarget.sqrMagnitude < Mathf.Epsilon)
        {
            return Vector2.up;
        }
        return toTarget.normalized;
    }

    public static Vector2 ApplySpread(Vector2 baseDir, float spreadDegrees, uint seed = 0)
    {
        if (spreadDegrees <= 0f || Mathf.Approximately(spreadDegrees, 0f))
        {
            return baseDir;
        }
        float angleRad = Mathf.Deg2Rad * spreadDegrees;
        float randomAngle = Random.Range(-angleRad, angleRad);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomAngle);
        return rotation * baseDir;
    }

    public static Vector2 YPlusDirection()
    {
        return Vector2.up;
    }

    public static bool IsYPlusAligned(Vector2 dir, float threshold = 0.8f)
    {
        return Mathf.Abs(dir.y) > threshold && Mathf.Abs(dir.x) < 0.3f;
    }

    public static Vector2 CalculateHitPoint(Vector2 origin, Vector2 direction, float maxDistance)
    {
        return origin + direction * maxDistance;
    }

    public static Vector2 CalculateBurstDirection(Vector2 baseDir, float spreadDegrees, int bulletCount, int index)
    {
        if (bulletCount <= 1) return baseDir;
        float step = spreadDegrees / (bulletCount - 1);
        float angle = (index - (bulletCount - 1) / 2f) * step;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        return rotation * baseDir;
    }
}

public struct RaycastResult
{
    public readonly bool hit;
    public readonly Vector2 hitPoint;
    public readonly float distance;
    public readonly Collider2D collider;
    public readonly Vector2 direction;
    public readonly string reason;

    public RaycastResult(bool hit, Vector2 hitPoint, float distance, Collider2D collider,
        Vector2 direction, string reason)
    {
        this.hit = hit;
        this.hitPoint = hitPoint;
        this.distance = distance;
        this.collider = collider;
        this.direction = direction;
        this.reason = reason;
    }
}

public struct ShotPlan
{
    public readonly float finalDamage;
    public readonly float projectileSpeed;
    public readonly Vector2 direction;
    public readonly float range;
    public readonly int pierceCount;
    public readonly int targetMask;
    public readonly Vector2 origin;

    public ShotPlan(float finalDamage, float projectileSpeed, Vector2 direction, float range,
        int pierceCount, int targetMask, Vector2 origin)
    {
        this.finalDamage = finalDamage;
        this.projectileSpeed = projectileSpeed;
        this.direction = direction;
        this.range = range;
        this.pierceCount = pierceCount;
        this.targetMask = targetMask;
        this.origin = origin;
    }
}
