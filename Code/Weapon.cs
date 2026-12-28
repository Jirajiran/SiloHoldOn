using System.Collections.Generic;
using UnityEngine;

public enum WeaponState
{
    Ready,
    Cooldown,
    Firing,
}

public enum WeaponFireMode
{
    Straight,
    Spread,
    Burst,
}

public class Weapon : MonoBehaviour
{
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseFireRate = 10f;
    [SerializeField] private AttackType baseAttackType = AttackType.TrueDamage;

    [SerializeField] private Transform muzzlePivot;
    [SerializeField] private WeaponStraight weaponStraightMode;
    [SerializeField] private WeaponSpread weaponSpreadMode;
    [SerializeField] private WeaponBurst weaponBurstMode;

    private WeaponState currentState = WeaponState.Ready;
    private float cooldownTimer = 0f;
    private ShotSnapshot lastSnapshot;
    private StageUnit ownerUnit;

    public event System.Action<ShotSnapshot> OnShotFired;
    public event System.Action OnCooldownFinished;

    public AttackType CurrentAttackType => baseAttackType;

    private void Awake()
    {
        if (muzzlePivot == null)
        {
            muzzlePivot = transform.Find("Muzzle");
            if (muzzlePivot == null)
            {
                muzzlePivot = transform;
            }
        }

        if (weaponStraightMode == null) weaponStraightMode = GetComponent<WeaponStraight>();
        if (weaponSpreadMode == null) weaponSpreadMode = GetComponent<WeaponSpread>();
        if (weaponBurstMode == null) weaponBurstMode = GetComponent<WeaponBurst>();

        cooldownTimer = 0f;
        currentState = WeaponState.Ready;

        ownerUnit = GetComponentInParent<StageUnit>();
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                currentState = WeaponState.Ready;
                OnCooldownFinished?.Invoke();
            }
        }
    }

    public bool TryFire(WeaponFireMode fireMode, IReadOnlyList<StatModifier> modifiers, ArmorType targetArmorType = ArmorType.None)
    {
        if (currentState != WeaponState.Ready)
        {
            return false;
        }

        var snapshot = BuildSnapshot(modifiers, targetArmorType, baseAttackType);
        lastSnapshot = snapshot;

        bool fired = false;
        switch (fireMode)
        {
            case WeaponFireMode.Straight:
                fired = FireStraight(snapshot);
                break;
            case WeaponFireMode.Spread:
                fired = FireSpread(snapshot);
                break;
            case WeaponFireMode.Burst:
                fired = FireBurst(snapshot);
                break;
        }

        if (!fired) return false;

        cooldownTimer = Mathf.Max(0.05f, 1f / baseFireRate);
        currentState = WeaponState.Cooldown;

        Debug.Log($"Weapon {name}: Fired! Next shot in {cooldownTimer:F2}s");
        return true;
    }

    private ShotSnapshot BuildSnapshot(IReadOnlyList<StatModifier> modifiers, ArmorType targetArmorType, AttackType attackType)
    {
        float damage = baseDamage;
        float projectileSpeed = GetDefaultProjectileSpeed();
        float spreadDegrees = 0f;
        int pierceCount = GetDefaultPierceCount();
        float range = GetDefaultRange();
        int targetMask = GetDefaultTargetMask();

        if (modifiers != null)
        {
            foreach (var mod in modifiers)
            {
                switch (mod.stat.ToLower())
                {
                    case "damage":
                        damage = damage + mod.additive;
                        break;
                    case "damage_pct":
                    case "%damage":
                        damage = damage * (1f + mod.multiplicative);
                        break;
                    case "projectile_speed":
                        projectileSpeed = projectileSpeed + mod.additive;
                        break;
                    case "spread":
                    case "spread_degrees":
                        spreadDegrees = spreadDegrees + mod.additive;
                        break;
                    case "pierce":
                        pierceCount = Mathf.Max(0, pierceCount + (int)mod.additive);
                        break;
                    case "range":
                        range = range + mod.additive;
                        break;
                }
            }
        }

        damage = damage * DamageModifierMatrix.GetModification(attackType, targetArmorType);

        Vector2 defaultDirection = transform.up;

        return new ShotSnapshot(
            finalDamage: damage,
            projectileSpeed: projectileSpeed,
            spreadAngle: spreadDegrees,
            pierceCount: pierceCount,
            targetMask: targetMask,
            origin: muzzlePivot.position,
            direction: defaultDirection,
            range: range,
            seed: 0,
            occluded: false,
            reason: "ready",
            targetArmorType: targetArmorType,
            attackType: attackType
        );
    }

    private float GetDefaultProjectileSpeed()
    {
        if (weaponStraightMode != null) return weaponStraightMode.BulletSpeed;
        return 15f;
    }

    private float GetDefaultRange()
    {
        if (weaponStraightMode != null) return weaponStraightMode.Range;
        return 20f;
    }

    private int GetDefaultPierceCount()
    {
        if (weaponStraightMode != null) return weaponStraightMode.PierceCount;
        return 0;
    }

    private int GetDefaultTargetMask()
    {
        if (weaponStraightMode != null) return weaponStraightMode.TargetMask;
        return -1;
    }

    private bool FireStraight(ShotSnapshot snapshot)
    {
        Vector2 direction = snapshot.direction;
        if (snapshot.spreadAngle > 0f)
        {
            direction = MathRaycast.ApplySpread(direction, snapshot.spreadAngle, snapshot.seed);
        }

        SpawnBullet(snapshot.origin, direction, snapshot.projectileSpeed, snapshot.finalDamage, snapshot.range, snapshot.targetMask, snapshot.attackType, snapshot.targetArmorType);

        OnShotFired?.Invoke(snapshot);
        Debug.Log($"Weapon straight fired toward {direction} (range: {snapshot.range})");
        return true;
    }

    private bool FireSpread(ShotSnapshot snapshot)
    {
        int bulletCount = weaponSpreadMode != null ? weaponSpreadMode.BulletCount : 3;
        float spread = weaponSpreadMode != null ? weaponSpreadMode.SpreadDegrees : snapshot.spreadAngle;
        float speed = weaponSpreadMode != null ? weaponSpreadMode.BulletSpeed : snapshot.projectileSpeed;
        float range = weaponSpreadMode != null ? weaponSpreadMode.Range : snapshot.range;
        int mask = weaponSpreadMode != null ? weaponSpreadMode.TargetMask : snapshot.targetMask;

        for (int i = 0; i < bulletCount; i++)
        {
            Vector2 burstDir = MathRaycast.CalculateBurstDirection(
                snapshot.direction,
                spread,
                bulletCount,
                i);

            SpawnBullet(snapshot.origin, burstDir, speed, snapshot.finalDamage, range, mask, snapshot.attackType, snapshot.targetArmorType);
        }

        OnShotFired?.Invoke(snapshot);
        Debug.Log($"Weapon spread fired {bulletCount} bullets");
        return true;
    }

    private bool FireBurst(ShotSnapshot snapshot)
    {
        int burstCount = weaponBurstMode != null ? weaponBurstMode.BurstCount : 3;
        float spread = weaponBurstMode != null ? weaponBurstMode.SpreadDegrees : snapshot.spreadAngle;
        float speed = weaponBurstMode != null ? weaponBurstMode.BulletSpeed : snapshot.projectileSpeed;
        float range = weaponBurstMode != null ? weaponBurstMode.Range : snapshot.range;
        int mask = weaponBurstMode != null ? weaponBurstMode.TargetMask : snapshot.targetMask;

        for (int i = 0; i < burstCount; i++)
        {
            Vector2 dir = snapshot.direction;
            if (spread > 0f)
            {
                dir = MathRaycast.ApplySpread(dir, spread, snapshot.seed);
            }

            SpawnBullet(snapshot.origin, dir, speed, snapshot.finalDamage, range, mask, snapshot.attackType, snapshot.targetArmorType);
        }

        OnShotFired?.Invoke(snapshot);
        Debug.Log($"Weapon burst fired {burstCount} bullets");
        return true;
    }

    private void SpawnBullet(
        Vector2 origin,
        Vector2 dir,
        float speed,
        float dmg,
        float range,
        int mask,
        AttackType attackType,
        ArmorType targetArmorType)
    {
        if (LinqBullet.Instance == null)
        {
            Debug.LogWarning($"Weapon {name}: LinqBullet.Instance not found in scene.");
            return;
        }

        float lifeTime = range / speed;
        int shooterId = ownerUnit != null ? ownerUnit.GetEntityId().value : 0;
        string teamId = ownerUnit != null ? ownerUnit.TeamId : "none";

        LinqBullet.Rent(
            origin,
            dir,
            speed,
            dmg,
            mask,
            teamId,
            shooterId,
            attackType,
            targetArmorType,
            lifeTime);
    }

    public void ReceiveAimInput(Vector2 aimWorldPos)
    {
        Vector2 direction = MathRaycast.AimDirection(muzzlePivot.position, aimWorldPos);
        // Rotation is handled by Movement.RotateTowards, not by Weapon.
    }

    public void SetAimDirection(Vector2 aimDirection)
    {
        if (aimDirection.sqrMagnitude > 0 && !Mathf.Approximately(aimDirection.sqrMagnitude, 1f))
        {
            aimDirection = aimDirection.normalized;
        }

        float targetAngle = Mathf.Atan2(aimDirection.x, aimDirection.y) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
    }

    public void OnFirePressed(WeaponFireMode fireMode, IReadOnlyList<StatModifier> modifiers, ArmorType targetArmorType = ArmorType.None)
    {
        bool success = TryFire(fireMode, modifiers, targetArmorType);

        if (!success)
        {
            Debug.Log($"Weapon {name}: Fire denied - on cooldown ({cooldownTimer:F2}s remaining)");
        }
    }

    public bool IsOnCooldown()
    {
        return cooldownTimer > 0f;
    }

    public void ResetCooldown()
    {
        cooldownTimer = 0f;
        currentState = WeaponState.Ready;
    }

    private void OnDrawGizmosSelected()
    {
        if (muzzlePivot == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(muzzlePivot.position, 0.2f);

        Vector3 muzzlePos = muzzlePivot.position;
        Vector3 dir = transform.up;
        float range = weaponStraightMode != null ? weaponStraightMode.Range : 20f;
        Vector3 end = muzzlePos + new Vector3(dir.x, dir.y, 0) * range;
        Gizmos.DrawLine(muzzlePos, end);
    }
}
