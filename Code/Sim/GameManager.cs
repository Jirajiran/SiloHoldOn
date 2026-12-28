using System;
using System.Collections.Generic;
using UnityEngine;

public enum MatchState
{
    Waiting,
    Playing,
    GameOver,
}

public class GameManager : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private Transform playerSpawnPivot;
    [SerializeField] private Transform[] enemySpawnPivots;

    [Header("Waves")]
    [SerializeField] private WaveSO[] waves;

    [Header("Runtime State")]
    [SerializeField] private int currentWaveIndex;
    [SerializeField] private float matchTime;
    [SerializeField] private int totalScore;
    [SerializeField] private MatchState matchState;

    private StageUnit playerUnit;
    private readonly List<StageUnit> activeEnemies = new List<StageUnit>();
    private readonly List<SpawnEntry> spawnEntries = new();
    private bool wavesInitialized;
    private bool matchEnded;

    public event Action<MatchResultRecord> OnMatchEnded;
    public event Action<int, float> OnWaveChanged;
    public event Action<float> OnTimeChanged;
    public event Action<int> OnScoreChanged;
    public event Action<MatchState> OnStateChanged;

    public int CurrentWave => currentWaveIndex;
    public float MatchTime => matchTime;
    public int TotalScore => totalScore;
    public MatchState State => matchState;

    private sealed class SpawnEntry
    {
        public WaveEntry Source;
        public int Remaining;
        public float Timer;
    }

    private void Awake()
    {
        if (waves != null)
        {
            for (int i = 0; i < waves.Length; i++)
            {
                if (waves[i] != null) waves[i].Validate();
            }
        }

        ResetMatch();
    }

    private void Start()
    {
        if (playerSpawnPivot != null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerUnit = playerObj.GetComponent<StageUnit>();
                if (playerUnit != null && playerSpawnPivot != null)
                {
                    playerUnit.transform.position = playerSpawnPivot.position;
                }
            }
        }

        if (waves != null && waves.Length > 0)
        {
            BeginWave(0);
        }
        else
        {
            SetMatchState(MatchState.GameOver);
            EndMatch(won: false);
        }
    }

    private void Update()
    {
        if (matchState != MatchState.Playing || matchEnded) return;

        matchTime += Time.deltaTime;
        OnTimeChanged?.Invoke(matchTime);

        TickSpawnQueue(Time.deltaTime);
        CheckWinLoss();
    }

    private void TickSpawnQueue(float deltaTime)
    {
        if (currentWaveIndex >= waves.Length) return;

        var wave = waves[currentWaveIndex];
        var entries = wave.Entries;
        if (entries == null || entries.Count == 0) return;

        if (!wavesInitialized)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                spawnEntries.Add(new SpawnEntry
                {
                    Source = entry,
                    Remaining = entry.Count,
                    Timer = entry.DelayBeforeStart,
                });
            }
            wavesInitialized = true;
        }

        bool anyRemaining = false;
        for (int i = 0; i < spawnEntries.Count; i++)
        {
            var se = spawnEntries[i];
            if (se.Remaining <= 0) continue;

            anyRemaining = true;

            se.Timer -= deltaTime;
            if (se.Timer <= 0f)
            {
                SpawnEnemy(se.Source.UnitPrefab);
                se.Remaining--;
                se.Timer = se.Source.SpawnInterval;
            }
            spawnEntries[i] = se;
        }

        // Wave finished when every entry has exhausted its spawns.
        if (!anyRemaining)
        {
            AdvanceWave();
        }
    }

    private void SpawnEnemy(UnitSO unitSO)
    {
        if (unitSO == null || unitSO.UnitPrefab == null) return;

        Transform spawnPoint = PickSpawnPoint();
        Vector2 pos = spawnPoint != null ? spawnPoint.position : Vector2.zero;

        var unit = PoolingUnit.Instance.Rent(unitSO.UnitPrefab, pos);
        if (unit == null) return;

        unit.Configure(
            hp: unitSO.MaxHP,
            maxHp: unitSO.MaxHP,
            armorType: unitSO.ArmorType,
            moveSpeed: unitSO.MoveSpeed,
            scoreValue: unitSO.ScoreValue,
            isVip: unitSO.IsVip,
            failOnZeroHp: unitSO.FailOnZeroHp);

        unit.OnUnitDied += OnEnemyDied;
        activeEnemies.Add(unit);
    }

    private Transform PickSpawnPoint()
    {
        if (enemySpawnPivots == null || enemySpawnPivots.Length == 0) return null;

        Transform firstValid = null;
        int validCount = 0;
        for (int i = 0; i < enemySpawnPivots.Length; i++)
        {
            var p = enemySpawnPivots[i];
            if (p != null && p.gameObject.activeInHierarchy)
            {
                if (firstValid == null) firstValid = p;
                validCount++;
            }
        }

        if (validCount == 0) return null;

        // Round-robin selection without LINQ.
        int index = currentWaveIndex % validCount;
        int picked = 0;
        for (int i = 0; i < enemySpawnPivots.Length; i++)
        {
            var p = enemySpawnPivots[i];
            if (p != null && p.gameObject.activeInHierarchy)
            {
                if (picked == index) return p;
                picked++;
            }
        }

        return firstValid;
    }

    private void OnEnemyDied(object sender, EventArgs args)
    {
        if (sender is not StageUnit unit) return;

        activeEnemies.Remove(unit);

        if (!unit.HasScored)
        {
            unit.MarkScored((int)unit.ScoreValue);
            AddScore((int)unit.ScoreValue);
        }

        // VIP units flagged fail_on_zero_hp end the match in defeat when they die.
        if (unit.IsVip && unit.FailOnZeroHp && !matchEnded)
        {
            SetMatchState(MatchState.GameOver);
            EndMatch(won: false);
            PoolingUnit.Instance.Return(unit);
            unit.OnUnitDied -= OnEnemyDied;
            return;
        }

        PoolingUnit.Instance.Return(unit);
        unit.OnUnitDied -= OnEnemyDied;
    }

    private void AddScore(int amount)
    {
        totalScore += amount;
        OnScoreChanged?.Invoke(totalScore);
    }

    private void CheckWinLoss()
    {
        if (matchEnded) return;

        bool playerDead = playerUnit == null || playerUnit.IsDead;
        if (playerDead)
        {
            SetMatchState(MatchState.GameOver);
            EndMatch(won: false);
            return;
        }

        bool allWavesDone = currentWaveIndex >= waves.Length;
        bool noSpawnsPending = true;
        for (int i = 0; i < spawnEntries.Count; i++)
        {
            if (spawnEntries[i].Remaining > 0)
            {
                noSpawnsPending = false;
                break;
            }
        }
        bool allEnemiesDead = activeEnemies.Count == 0;

        if (allWavesDone && noSpawnsPending && allEnemiesDead)
        {
            SetMatchState(MatchState.GameOver);
            EndMatch(won: true);
        }
    }

    private void AdvanceWave()
    {
        currentWaveIndex++;
        wavesInitialized = false;
        spawnEntries.Clear();

        if (currentWaveIndex < waves.Length)
        {
            BeginWave(currentWaveIndex);
        }
    }

    private void BeginWave(int index)
    {
        currentWaveIndex = index;
        wavesInitialized = false;
        spawnEntries.Clear();
        OnWaveChanged?.Invoke(currentWaveIndex + 1, matchTime);
    }

    private void SetMatchState(MatchState state)
    {
        if (matchState == state) return;
        matchState = state;
        OnStateChanged?.Invoke(state);
    }

    private void EndMatch(bool won)
    {
        if (matchEnded) return;
        matchEnded = true;
        matchState = MatchState.GameOver;

        var record = new MatchResultRecord(won, currentWaveIndex + 1, matchTime, totalScore);
        OnMatchEnded?.Invoke(record);
        Debug.Log($"Match ended: won={won}, wave={record.waveReached}, time={record.timeElapsed:F2}, score={record.totalScore}");
    }

    private void ResetMatch()
    {
        currentWaveIndex = 0;
        matchTime = 0f;
        totalScore = 0;
        matchEnded = false;
        matchState = MatchState.Waiting;
        activeEnemies.Clear();
        spawnEntries.Clear();
        wavesInitialized = false;
    }
}
