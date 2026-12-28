using UnityEngine;
using System;
using System.Collections.Generic;

public class StageUnit : MonoBehaviour
{
    [SerializeField] private float currentHP = 100f;
    [SerializeField] private float maxHP = 100f;
    [SerializeField] private ArmorType armorType = ArmorType.None;
    [SerializeField] private float armorPenetration = 0f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private string teamId = "Neutral";

    [SerializeField] private Weapon[] weaponObjects;
    public Weapon weaponEquip { get; private set; }

    [SerializeField] private float priorityScore = 1f;
    [SerializeField] public BotPriorityLayer priorityLayer;

    [Header("Score / VIP (Phase 2)")]
    [SerializeField] private float scoreValue = 10f;
    [SerializeField] private bool isVip;
    [SerializeField] private bool failOnZeroHp;

    public BotPriorityLayer PriorityLayer
    {
        get => priorityLayer;
        set => priorityLayer = value;
    }

    public string TeamId => teamId;
    public float ScoreValue => scoreValue;
    public bool IsVip => isVip;
    public bool FailOnZeroHp => failOnZeroHp;

    [SerializeField] private List<PowerUpEntry> activePowerUps = new List<PowerUpEntry>();

    private UnitState currentState = UnitState.Alive;
    private Weapon subscribedWeapon;
    private bool hasScored;

    public event Action<StageUnit, float> OnDamageTaken;
    public event EventHandler OnUnitDied;
    public event Action<string> OnPowerAdded;
    public event Action<string> OnPowerRemoved;
    public event Action<StageUnit, float> OnScored;

    public float MoveSpeed => moveSpeed;
    public float MaxHP => maxHP;
    public float CurrentHP => currentHP;
    public bool IsDead => currentState == UnitState.Dead;
    public ArmorType ArmorType => armorType;

    public void ResetForPool()
    {
        currentHP = maxHP;
        currentState = UnitState.Alive;
        activePowerUps.Clear();
        hasScored = false;
        if (weaponEquip != null)
        {
            weaponEquip.ResetCooldown();
        }
    }

    public void Configure(float hp, float maxHp, ArmorType armorType, float moveSpeed, float scoreValue, bool isVip, bool failOnZeroHp)
    {
        this.currentHP = hp;
        this.maxHP = maxHp;
        this.armorType = armorType;
        this.moveSpeed = moveSpeed;
        this.scoreValue = scoreValue;
        this.isVip = isVip;
        this.failOnZeroHp = failOnZeroHp;
        this.currentState = UnitState.Alive;
        this.hasScored = false;
        this.activePowerUps.Clear();
        UpdateEquippedWeapon();
    }

    public void MarkScored(float score)
    {
        if (hasScored) return;
        hasScored = true;
        OnScored?.Invoke(this, score);
        Debug.Log($"{name}: Scored {score} points.");
    }

    public bool HasScored => hasScored;

    public void Initialize(float hp, float maxHp, ArmorType armorType, float moveSpeed)
    {
        this.currentHP = hp;
        this.maxHP = maxHp;
        this.armorType = armorType;
        this.moveSpeed = moveSpeed;
        this.currentState = UnitState.Alive;
        this.activePowerUps.Clear();
        UpdateEquippedWeapon();
    }

    public void EquipWeapon(int weaponIndex)
    {
        if (weaponObjects == null || weaponIndex < 0 || weaponIndex >= weaponObjects.Length)
        {
            Debug.LogWarning($"{name}: Invalid weapon index {weaponIndex}");
            return;
        }

        weaponEquip = weaponObjects[weaponIndex];
        Debug.Log($"{name}: Equipped weapon at index {weaponIndex}: {weaponEquip?.name}");
        UpdateWeaponEvents();
    }

    public void UnequipWeapon()
    {
        if (weaponEquip != null && weaponEquip == subscribedWeapon)
        {
            weaponEquip.OnShotFired -= OnWeaponShotFired;
            subscribedWeapon = null;
        }

        weaponEquip = null;
        Debug.Log($"{name}: Unequipped weapon");
    }

    private void UpdateEquippedWeapon()
    {
        if (weaponObjects != null && weaponObjects.Length > 0)
        {
            weaponEquip = weaponObjects[0];
        }
    }

    private void UpdateWeaponEvents()
    {
        if (weaponEquip == null) return;

        if (weaponEquip == subscribedWeapon) return;

        if (subscribedWeapon != null)
        {
            subscribedWeapon.OnShotFired -= OnWeaponShotFired;
        }

        weaponEquip.OnShotFired += OnWeaponShotFired;
        subscribedWeapon = weaponEquip;
    }

    public float ApplyFinalDamage(in DamagePacket packet)
    {
        if (currentState != UnitState.Alive)
        {
            return 0f;
        }

        float damage = packet.damage;
        ArmorType targetArmorType = packet.targetArmorType;
        AttackType attackType = packet.attackType;

        float matrixReduction = DamageModifierMatrix.GetModification(attackType, targetArmorType);
        damage = damage * matrixReduction;

        if (armorPenetration > 0f && armorPenetration <= 1f)
        {
            float penetrationEffect = matrixReduction * armorPenetration;
            float effectiveReduction = Mathf.Max(0f, matrixReduction - penetrationEffect);
            damage = packet.damage * effectiveReduction;
        }

        if (armorType != ArmorType.None)
        {
            float selfArmorReduction = 1f;
            switch (armorType)
            {
                case ArmorType.Light:
                    selfArmorReduction = 0.9f;
                    break;
                case ArmorType.Medium:
                    selfArmorReduction = 0.75f;
                    break;
                case ArmorType.Heavy:
                    selfArmorReduction = 0.5f;
                    break;
                case ArmorType.Divine:
                    selfArmorReduction = 0.1f;
                    break;
            }
            damage = damage * selfArmorReduction;
        }

        float reductionMultiplier = 1f;
        foreach (var power in activePowerUps)
        {
            if (power.powerId == "damage_reduction")
            {
                reductionMultiplier *= (1f - power.magnitude);
            }
            else if (power.powerId == "healing_pct")
            {
                currentHP = Mathf.Min(currentHP + power.magnitude, maxHP);
            }
        }

        damage = damage * reductionMultiplier;

        currentHP -= damage;
        if (currentHP <= 0f)
        {
            float hpBeforeDeath = currentHP + damage;
            currentHP = 0f;
            currentState = UnitState.Dead;
            OnUnitDied?.Invoke(this, EventArgs.Empty);
            Debug.Log($"{name}: Unit died! HP was {hpBeforeDeath} before damage.");
        }

        OnDamageTaken?.Invoke(this, damage);

        return damage;
    }

    public void AddPowerUp(string powerId, float duration = 0f, float magnitude = 0f)
    {
        activePowerUps.Add(new PowerUpEntry(powerId, duration, magnitude));
        Debug.Log($"{name}: Added power-up {powerId}. Total: {activePowerUps.Count}");
        OnPowerAdded?.Invoke(powerId);
    }

    public void RemovePowerUp(string powerId)
    {
        for (int i = activePowerUps.Count - 1; i >= 0; i--)
        {
            if (activePowerUps[i].powerId == powerId)
            {
                activePowerUps.RemoveAt(i);
                Debug.Log($"{name}: Removed power-up {powerId}. Total: {activePowerUps.Count}");
                OnPowerRemoved?.Invoke(powerId);
                return;
            }
        }
    }

    public void TickUnit(float deltaTime)
    {
        if (currentState == UnitState.Dead) return;

        for (int i = activePowerUps.Count - 1; i >= 0; i--)
        {
            var powerUp = activePowerUps[i];
            if (powerUp.durationRemaining <= 0f) continue;

            powerUp.durationRemaining -= deltaTime;

            if (powerUp.durationRemaining <= 0f)
            {
                string powerId = powerUp.powerId;
                activePowerUps.RemoveAt(i);
                Debug.Log($"{name}: Power-up {powerId} expired.");
                OnPowerRemoved?.Invoke(powerId);
            }
            else
            {
                activePowerUps[i] = powerUp;
            }
        }
    }

    private void OnWeaponShotFired(ShotSnapshot snapshot)
    {
        Debug.Log($"StageUnit {name}: Weapon fired! Damage: {snapshot.finalDamage}");
    }

    private void Awake()
    {
        if (maxHP <= 0) maxHP = 100f;
        if (moveSpeed <= 0) moveSpeed = 3f;
        if (currentHP > maxHP) currentHP = maxHP;
        if (currentHP < 0) currentHP = 0f;

        UpdateEquippedWeapon();
    }

    private void Update()
    {
        TickUnit(Time.deltaTime);
    }
}
