using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Space : MonoBehaviour
{
    private const float PLAYER_START_Y = -3.5f;

    public ShipData tempEnemyShipData;
    public List<ShipData> enemyShipDatas;

    public ShipPlayer shipPlayerPrefab;
    public ShipEnemy shipEnemyPrefab;
    public Transform Ships;
    [SerializeField] private ObjectPool objectPool;
    [SerializeField] private Transform level;
    [SerializeField] private ShipSelection shipSelection;
    [SerializeField] private LevelStartCountdown startCountdown;

    public List<ShipEnemy> activeEnemies = new List<ShipEnemy>();
    private ShipPlayer playerShip;

    public MissionSession Session { get; } = new MissionSession();

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Session.Initialize(shipSelection.SelectedShip);
    }

    private void Start()
    {
        CreatePlayer(new Vector2(0f, PLAYER_START_Y));
        StartCoroutine(PlayLevel());
    }

    private void CreatePlayer(Vector2 position)
    {
        playerShip = Instantiate(shipPlayerPrefab, position, Quaternion.Euler(0, 0, 0));
        playerShip.transform.SetParent(Ships);
        playerShip.LoadShipData(shipSelection.SelectedShip);
        playerShip.space = this;
        playerShip.Initialize(Session);
        playerShip.HealthChanged += Session.SetHealth;
        playerShip.Died += OnPlayerDied;
    }

    public void CreateEnemy(ShipData enemyShipData, Vector2 position)
    {
        ShipEnemy enemyShip = Instantiate(shipEnemyPrefab, position, Quaternion.Euler(0, 0, 180));
        enemyShip.transform.SetParent(Ships);
        enemyShip.LoadShipData(enemyShipData);
        enemyShip.space = this;
        enemyShip.SetTarget(playerShip.transform);
        activeEnemies.Add(enemyShip);
    }

    private IEnumerator PlayLevel()
    {
        Session.StartWave(0);
        yield return startCountdown.Play();

        for (int waveIndex = 0; waveIndex < level.childCount; waveIndex++)
        {
            Session.StartWave(waveIndex + 1);
            Transform wave = level.GetChild(waveIndex);

            for (int spawnIndex = 0; spawnIndex < wave.childCount; spawnIndex++)
            {
                Transform child = wave.GetChild(spawnIndex);
                CreateEnemy(GetEnemyShipData(child.name), child.position);
            }

            yield return new WaitUntil(AreAllEnemiesDestroyed);
        }

        EndMission(true);
    }

    ShipData GetEnemyShipData(string name)
    {
        foreach (var data in enemyShipDatas)
        {
            if (data.name == name)
            {
                return data;
            }
        }
        return tempEnemyShipData;
    }

    private void OnPlayerDied()
    {
        EndMission(false);
    }

    private void EndMission(bool succeeded)
    {
        if (!Session.IsRunning)
            return;

        StopAllCoroutines();
        startCountdown.Hide();
        AreAllEnemiesDestroyed();
        foreach (ShipEnemy enemy in activeEnemies)
            enemy.enabled = false;

        playerShip.enabled = false;
        Session.Complete(succeeded);
    }

    private bool AreAllEnemiesDestroyed()
    {
        for (int enemyIndex = activeEnemies.Count - 1; enemyIndex >= 0; enemyIndex--)
        {
            if (activeEnemies[enemyIndex] == null)
            {
                activeEnemies.RemoveAt(enemyIndex);
            }
        }

        return activeEnemies.Count == 0;
    }
}
