using UnityEngine;
using System.Collections.Generic;

public class LinqBullet : MonoBehaviour
{
    public static LinqBullet Instance { get; private set; }

    [Header("Pool")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int prewarmCount = 10;

    private readonly List<LinqBulletVisual> pool = new List<LinqBulletVisual>();
    private readonly List<LinqBulletVisual> active = new List<LinqBulletVisual>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bulletPrefab != null)
        {
            for (int i = 0; i < prewarmCount; i++)
            {
                var go = Object.Instantiate(bulletPrefab, transform);
                go.SetActive(false);
                var visual = go.GetComponent<LinqBulletVisual>();
                if (visual == null)
                {
                    visual = go.AddComponent<LinqBulletVisual>();
                }
                pool.Add(visual);
            }
        }
    }

    public static LinqBulletVisual Rent(
        Vector2 pos,
        Vector2 dir,
        float spd,
        float dmg,
        int mask,
        string shooterTeamId,
        int shooterId,
        AttackType attackType,
        ArmorType targetArmorType,
        float life = 5f)
    {
        if (Instance == null)
        {
            Debug.LogError("LinqBullet: Instance not found in scene. Add LinqBullet to an empty GameObject.");
            return null;
        }

        return Instance.RentInternal(pos, dir, spd, dmg, mask, shooterTeamId, shooterId, attackType, targetArmorType, life);
    }

    public static void ReturnAll()
    {
        if (Instance == null) return;
        Instance.ReturnAllInternal();
    }

    private LinqBulletVisual RentInternal(
        Vector2 pos,
        Vector2 dir,
        float spd,
        float dmg,
        int mask,
        string shooterTeamId,
        int shooterId,
        AttackType attackType,
        ArmorType targetArmorType,
        float life)
    {
        LinqBulletVisual visual = null;

        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].IsActive)
            {
                visual = pool[i];
                break;
            }
        }

        if (visual == null)
        {
            if (bulletPrefab == null)
            {
                Debug.LogError("LinqBullet: bulletPrefab is not assigned.");
                return null;
            }

            var go = Object.Instantiate(bulletPrefab, transform);
            visual = go.GetComponent<LinqBulletVisual>();
            if (visual == null)
            {
                visual = go.AddComponent<LinqBulletVisual>();
            }
            pool.Add(visual);
        }

        visual.transform.position = pos;
        visual.gameObject.SetActive(true);
        visual.IsActive = true;
        active.Add(visual);
        visual.Init(dir, spd, dmg, mask, shooterTeamId, shooterId, attackType, targetArmorType, life);
        return visual;
    }

    private void ReturnAllInternal()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            active[i].Return();
        }
    }

    internal void ReturnVisual(LinqBulletVisual visual)
    {
        if (visual == null) return;
        visual.IsActive = false;
        visual.gameObject.SetActive(false);
        active.Remove(visual);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
