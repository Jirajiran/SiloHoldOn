using UnityEngine;
using System;

public enum UnitState
{
    Alive,
    Dead,
    Stunned,
}

public enum ArmorType
{
    None,
    Light,
    Medium,
    Heavy,
    Divine,
}

public enum AttackType
{
    Pierce,
    Crush,
    Magical,
    TrueDamage,
}

public enum BotPriorityLayer
{
    Normal,
    VIP,
    Boss,
    Player,
}

public enum StatTarget
{
    Self,
    Target,
}

public enum StatModifierOp
{
    Add,
    Multiply,
}

public struct PowerUpEntry
{
    public string powerId;
    public float durationRemaining;
    public float magnitude;

    public PowerUpEntry(string powerId, float durationRemaining = 0f, float magnitude = 0f)
    {
        this.powerId = powerId;
        this.durationRemaining = durationRemaining;
        this.magnitude = magnitude;
    }
}

public readonly struct ShotSnapshot
{
    public readonly float finalDamage;
    public readonly float projectileSpeed;
    public readonly float spreadAngle;
    public readonly int pierceCount;
    public readonly int targetMask;
    public readonly Vector2 origin;
    public readonly Vector2 direction;
    public readonly float range;
    public readonly uint seed;
    public readonly bool occluded;
    public readonly string reason;
    public readonly Vector2? hitPoint;
    public readonly ArmorType targetArmorType;
    public readonly AttackType attackType;

    public ShotSnapshot(
        float finalDamage,
        float projectileSpeed,
        float spreadAngle,
        int pierceCount,
        int targetMask,
        Vector2 origin,
        Vector2 direction,
        float range,
        uint seed,
        bool occluded,
        string reason,
        Vector2? hitPoint = null,
        ArmorType targetArmorType = ArmorType.None,
        AttackType attackType = AttackType.TrueDamage)
    {
        this.finalDamage = finalDamage;
        this.projectileSpeed = projectileSpeed;
        this.spreadAngle = spreadAngle;
        this.pierceCount = pierceCount;
        this.targetMask = targetMask;
        this.origin = origin;
        this.direction = direction;
        this.range = range;
        this.seed = seed;
        this.occluded = occluded;
        this.reason = reason;
        this.hitPoint = hitPoint;
        this.targetArmorType = targetArmorType;
        this.attackType = attackType;
    }
}

public readonly struct DamagePacket
{
    public readonly float damage;
    public readonly int attackerId;
    public readonly int targetId;
    public readonly string weaponId;
    public readonly ArmorType targetArmorType;
    public readonly AttackType attackType;

    public DamagePacket(
        float damage,
        int attackerId,
        int targetId,
        string weaponId,
        ArmorType targetArmorType = ArmorType.None,
        AttackType attackType = AttackType.TrueDamage)
    {
        this.damage = damage;
        this.attackerId = attackerId;
        this.targetId = targetId;
        this.weaponId = weaponId;
        this.targetArmorType = targetArmorType;
        this.attackType = attackType;
    }
}

public readonly struct StatModifier
{
    public readonly string stat;
    public readonly float additive;
    public readonly float multiplicative;
    public readonly StatTarget target;
    public readonly StatModifierOp op;

    public StatModifier(
        string stat,
        float additive = 0f,
        float multiplicative = 1f,
        StatTarget target = StatTarget.Self,
        StatModifierOp op = StatModifierOp.Add)
    {
        this.stat = stat;
        this.additive = additive;
        this.multiplicative = multiplicative;
        this.target = target;
        this.op = op;
    }

    public StatModifier WithAdditive(float value) => new StatModifier(stat, additive + value, multiplicative, target, op);
    public StatModifier WithMultiplicative(float value) => new StatModifier(stat, additive, multiplicative * value, target, op);
}

public struct RaycastPlan
{
    public readonly Vector2 origin;
    public readonly Vector2 direction;
    public readonly float maxDistance;
    public readonly int layerMask;

    public RaycastPlan(Vector2 origin, Vector2 direction, float maxDistance, int layerMask)
    {
        this.origin = origin;
        this.direction = direction;
        this.maxDistance = maxDistance;
        this.layerMask = layerMask;
    }
}

public readonly struct WeaponSnapshot
{
    public readonly float baseDamage;
    public readonly float baseFireRate;
    public readonly float baseProjectileSpeed;
    public readonly float baseSpreadDegrees;
    public readonly int basePierceCount;
    public readonly float baseRange;
    public readonly int baseTargetMask;
    public readonly AttackType baseAttackType;

    public WeaponSnapshot(
        float baseDamage,
        float baseFireRate,
        float baseProjectileSpeed,
        float baseSpreadDegrees,
        int basePierceCount,
        float baseRange,
        int baseTargetMask,
        AttackType baseAttackType)
    {
        this.baseDamage = baseDamage;
        this.baseFireRate = baseFireRate;
        this.baseProjectileSpeed = baseProjectileSpeed;
        this.baseSpreadDegrees = baseSpreadDegrees;
        this.basePierceCount = basePierceCount;
        this.baseRange = baseRange;
        this.baseTargetMask = baseTargetMask;
        this.baseAttackType = baseAttackType;
    }
}

public static class DamageModifierMatrix
{
    private static readonly float[,] Modifiers = BuildMatrix();

    private static float[,] BuildMatrix()
    {
        float[,] modifiers = new float[4, 5];
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                modifiers[i, j] = 1f;
            }
        }
        modifiers[(int)AttackType.Pierce, (int)ArmorType.Light] = 0.9f;
        modifiers[(int)AttackType.Pierce, (int)ArmorType.Medium] = 0.75f;
        modifiers[(int)AttackType.Pierce, (int)ArmorType.Heavy] = 0.5f;
        modifiers[(int)AttackType.Pierce, (int)ArmorType.Divine] = 0.9f;
        modifiers[(int)AttackType.Crush, (int)ArmorType.Light] = 0.85f;
        modifiers[(int)AttackType.Crush, (int)ArmorType.Medium] = 0.6f;
        modifiers[(int)AttackType.Crush, (int)ArmorType.Heavy] = 0.4f;
        modifiers[(int)AttackType.Magical, (int)ArmorType.Light] = 0.95f;
        modifiers[(int)AttackType.Magical, (int)ArmorType.Medium] = 0.9f;
        modifiers[(int)AttackType.Magical, (int)ArmorType.Heavy] = 0.7f;
        return modifiers;
    }

    public static float GetModification(AttackType type, ArmorType armor)
    {
        int typeIndex = (int)type;
        int armorIndex = (int)armor;
        if (typeIndex >= 0 && typeIndex < Modifiers.GetLength(0) &&
            armorIndex >= 0 && armorIndex < Modifiers.GetLength(1))
        {
            return Modifiers[typeIndex, armorIndex];
        }
        return 1f;
    }
}
