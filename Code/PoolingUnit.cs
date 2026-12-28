using UnityEngine;
using System.Collections.Generic;

public class PoolingUnit : MonoBehaviour
{
    public static PoolingUnit Instance { get; private set; }

    [System.Serializable]
    public class PoolEntry
    {
        public StageUnit prefab;
        public int prewarmCount = 2;
    }

    [SerializeField] private PoolEntry[] entries;

    private readonly Dictionary<EntityId, Queue<StageUnit>> pools = new Dictionary<EntityId, Queue<StageUnit>>();
    private readonly Dictionary<StageUnit, EntityId> unitToPrefabKey = new Dictionary<StageUnit, EntityId>();
    private readonly List<StageUnit> activeUnits = new List<StageUnit>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (entries == null) return;

        for (int i = 0; i < entries.Length; i++)
        {
            var entry = entries[i];
            if (entry.prefab == null) continue;

            EntityId key = entry.prefab.GetEntityId();
            if (!pools.ContainsKey(key))
            {
                pools[key] = new Queue<StageUnit>();
            }

            var queue = pools[key];
            for (int j = 0; j < entry.prewarmCount; j++)
            {
                var unit = Object.Instantiate(entry.prefab, transform);
                unit.gameObject.SetActive(false);
                queue.Enqueue(unit);
            }
        }
    }

    public StageUnit Rent(StageUnit prefab, Vector2 pos)
    {
        if (prefab == null) return null;

        EntityId key = prefab.GetEntityId();
        if (!pools.ContainsKey(key))
        {
            pools[key] = new Queue<StageUnit>();
        }

        var queue = pools[key];
        StageUnit unit = null;

        while (queue.Count > 0)
        {
            unit = queue.Dequeue();
            if (unit != null) break;
            unit = null;
        }

        if (unit == null)
        {
            unit = Object.Instantiate(prefab, pos, Quaternion.identity);
        }
        else
        {
            unit.transform.position = pos;
            unit.gameObject.SetActive(true);
        }

        unit.ResetForPool();
        unitToPrefabKey[unit] = key;
        activeUnits.Add(unit);
        return unit;
    }

    public void Return(StageUnit unit)
    {
        if (unit == null) return;

        activeUnits.Remove(unit);
        unit.gameObject.SetActive(false);

        unit.ResetForPool();

        if (unitToPrefabKey.TryGetValue(unit, out EntityId key))
        {
            unitToPrefabKey.Remove(unit);
            if (pools.ContainsKey(key))
            {
                pools[key].Enqueue(unit);
            }
        }
    }

    public void ReturnAll()
    {
        for (int i = activeUnits.Count - 1; i >= 0; i--)
        {
            Return(activeUnits[i]);
        }
    }

    public int ActiveCount => activeUnits.Count;
}
