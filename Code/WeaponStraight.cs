using UnityEngine;

public class WeaponStraight : MonoBehaviour
{
    [SerializeField] private float bulletSpeed = 15f;
    [SerializeField] private float range = 20f;
    [SerializeField] private int pierceCount = 0;
    [SerializeField] private int targetMask = -1;

    public float BulletSpeed => bulletSpeed;
    public float Range => range;
    public int PierceCount => pierceCount;
    public int TargetMask => targetMask;
}
