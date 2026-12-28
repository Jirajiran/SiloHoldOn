using UnityEngine;

[CreateAssetMenu(menuName = "SiloHoldOn/Weapon SO", order = 0)]
public class WeaponSO : ScriptableObject
{
    [Header("Stats / Config")]
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] private float baseFireRate = 10f;
    [SerializeField] private float baseProjectileSpeed = 15f;
    [SerializeField] private float baseSpreadDegrees = 0f;
    [SerializeField] private int basePierceCount = 0;
    [SerializeField] private float baseRange = 20f;
    [SerializeField] private int baseTargetMask = -1;
    [SerializeField] private AttackType baseAttackType = AttackType.TrueDamage;

    public float BaseDamage => baseDamage;
    public float BaseFireRate => baseFireRate;
    public float BaseProjectileSpeed => baseProjectileSpeed;
    public float BaseSpreadDegrees => baseSpreadDegrees;
    public int BasePierceCount => basePierceCount;
    public float BaseRange => baseRange;
    public int BaseTargetMask => baseTargetMask;
    public AttackType BaseAttackType => baseAttackType;

    public WeaponSnapshot ToSnapshot()
    {
        return new WeaponSnapshot(
            baseDamage,
            baseFireRate,
            baseProjectileSpeed,
            baseSpreadDegrees,
            basePierceCount,
            baseRange,
            baseTargetMask,
            baseAttackType);
    }
}
