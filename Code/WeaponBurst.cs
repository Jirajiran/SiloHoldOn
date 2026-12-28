using UnityEngine;

public class WeaponBurst : MonoBehaviour
{
    [SerializeField] private int burstCount = 3;
    [SerializeField] private float spreadDegrees = 15f;
    [SerializeField] private float bulletSpeed = 15f;
    [SerializeField] private float range = 20f;
    [SerializeField] private int targetMask = -1;

    public int BurstCount => burstCount;
    public float SpreadDegrees => spreadDegrees;
    public float BulletSpeed => bulletSpeed;
    public float Range => range;
    public int TargetMask => targetMask;
}
