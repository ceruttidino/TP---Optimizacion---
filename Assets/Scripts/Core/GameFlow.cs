using System;
using UnityEngine;

public enum GamePhase
{
    Preparation, 
    Combat, 
    Victory, 
    Defeat
}

public class GameFlow
{
    public GamePhase Phase { get; private set; }
    public int CurrentWave { get; private set; }
    public int TotalWaves { get; private set; }

    public event Action<GamePhase> PhaseChanged;

    public GameFlow(int totalWaves)
    {
        TotalWaves = totalWaves;
    }

    public void StartWave()
    {
        if (Phase == GamePhase.Preparation)
            SetPhase(GamePhase.Combat);
    }

    public void WaveCleared()
    {
        if (Phase != GamePhase.Combat)
            return;

        if (CurrentWave + 1 >= TotalWaves)
        {
            SetPhase(GamePhase.Victory);
            return;
        }

        CurrentWave++;
        SetPhase(GamePhase.Preparation);
    }

    public void NexusDestroyed()
    {
        if (Phase == GamePhase.Combat)
            SetPhase(GamePhase.Defeat);
    }

    public void Retry()
    {
        if (Phase == GamePhase.Defeat)
            SetPhase(GamePhase.Preparation);
    }

    private void SetPhase(GamePhase newPhase)
    {
        Phase = newPhase;
        Debug.Log("Fase: " + newPhase + " | Wave " + (CurrentWave + 1) + "/" + TotalWaves);
        PhaseChanged?.Invoke(newPhase);
    }
}
