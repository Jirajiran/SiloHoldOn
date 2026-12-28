using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WaveEntry
{
    [SerializeField] private UnitSO unitPrefab;
    [SerializeField] private int count;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float delayBeforeStart = 0f;

    public UnitSO UnitPrefab => unitPrefab;
    public int Count => count;
    public float SpawnInterval => spawnInterval;
    public float DelayBeforeStart => delayBeforeStart;
}

public enum SpawnPointMode
{
    Locked,
    RoundRobin,
    SeededRandom,
}

[CreateAssetMenu(menuName = "SiloHoldOn/Wave SO", order = 2)]
public class WaveSO : ScriptableObject
{
    [Header("Entries")]
    [SerializeField] private WaveEntry[] entries = Array.Empty<WaveEntry>();

    [Header("Spawn")]
    [SerializeField] private SpawnPointMode spawnMode = SpawnPointMode.RoundRobin;
    [SerializeField] private int seed = 0;

    public IReadOnlyList<WaveEntry> Entries => entries;
    public SpawnPointMode SpawnMode => spawnMode;
    public int Seed => seed;

    public void Validate()
    {
        if (entries == null)
        {
            entries = Array.Empty<WaveEntry>();
            return;
        }

        for (int i = 0; i < entries.Length; i++)
        {
            var entry = entries[i];
            if (entry.UnitPrefab == null)
            {
                Debug.LogWarning($"WaveSO {name}: entry {i} has no UnitSO assigned.");
            }
            if (entry.Count < 0) entry.Count = 0;
            if (entry.SpawnInterval < 0f) entry.SpawnInterval = 0f;
            if (entry.DelayBeforeStart < 0f) entry.DelayBeforeStart = 0f;
        }
    }
}
