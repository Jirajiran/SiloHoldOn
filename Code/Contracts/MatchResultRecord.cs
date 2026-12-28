using System;

public readonly struct MatchResultRecord
{
    public readonly bool won;
    public readonly int waveReached;
    public readonly float timeElapsed;
    public readonly int totalScore;

    public MatchResultRecord(bool won, int waveReached, float timeElapsed, int totalScore)
    {
        this.won = won;
        this.waveReached = waveReached;
        this.timeElapsed = timeElapsed;
        this.totalScore = totalScore;
    }
}
