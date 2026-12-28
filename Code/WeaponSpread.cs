using UnityEngine;

public class WeaponSpread : MonoBehaviour
{
    [SerializeField] private int bulletCount = 3;
    [SerializeField] private float spreadDegrees = 15f;
    [SerializeField] private float bulletSpeed = 15f;
    [SerializeField] private float range = 20f;
    [SerializeField] private int targetMask = -1;

    public int BulletCount => bulletCount;
    public float SpreadDegrees => spreadDegrees;
    public float BulletSpeed => bulletSpeed;
    public float Range => range;
    public int TargetMask => targetMask;
}
