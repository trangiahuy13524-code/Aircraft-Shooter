using System;
using UnityEngine;

public sealed class MissionSession
{
    public event Action<bool> Completed = delegate { };
    public event Action<int> WaveStarted = delegate { };

    public void StartWave(int wave)
    {
        WaveStarted(wave);
    }

    public ShipData Ship { get; private set; }
    public int Health { get; private set; }
    public bool IsRunning { get; private set; }
    public float NormalReadyTime { get; set; }
    public float SkillReadyTime { get; set; }
    public float UltimateReadyTime { get; set; }

    public void Initialize(ShipData ship)
    {
        Ship = ship;
        Health = ship.health;
        IsRunning = true;
    }

    public void SetHealth(int health)
    {
        Health = Mathf.Max(0, health);
    }

    public void Complete(bool succeeded)
    {
        if (!IsRunning)
            return;

        IsRunning = false;
        Completed(succeeded);
    }
}
