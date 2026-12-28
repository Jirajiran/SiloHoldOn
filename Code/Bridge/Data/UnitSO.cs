using UnityEngine;

[CreateAssetMenu(menuName = "SiloHoldOn/Unit SO", order = 1)]
public class UnitSO : ScriptableObject
{
    [Header("Prefab")]
    [SerializeField] private StageUnit unitPrefab;

    [Header("Stats / Config")]
    [SerializeField] private float maxHP = 100f;
    [SerializeField] private ArmorType armorType = ArmorType.None;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float scoreValue = 10f;
    [SerializeField] private bool isVip;
    [SerializeField] private bool failOnZeroHp;

    public StageUnit UnitPrefab => unitPrefab;
    public float MaxHP => maxHP;
    public ArmorType ArmorType => armorType;
    public float MoveSpeed => moveSpeed;
    public float ScoreValue => scoreValue;
    public bool IsVip => isVip;
    public bool FailOnZeroHp => failOnZeroHp;
}
