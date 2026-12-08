using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private PlayerController player;
    [SerializeField] private ScreenManager screenManager;
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private Checkpoint lastCheckpoint;

    [Header("Enemy Buses")]
    [SerializeField] private List<GameObject> activeEnemies = new List<GameObject>();
    [SerializeField] private List<GameObject> pendingEnemies = new List<GameObject>();
    [SerializeField] private List<GameObject> confirmedEnemies = new List<GameObject>();


    private ScreenBounds respawnScreen;

    private bool respawning;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        respawnScreen = screenManager.CurrentScreen;
    }

    public void PlayerDied()
    {
        if (respawning || screenManager.IsTransitioning)
        {
            return;
        }

        respawning = true;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return null;

        RestoreEnemies();

        Vector2 position = respawnPoint.position;

        player.Respawn(position);

        screenManager.ResetScreen(respawnScreen, position);

        Debug.Log("Player respawn");

        respawning = false;
    }

    public void RegisterEnemy(GameObject enemy)
    {
        activeEnemies.Add(enemy);
    }

    public void EnemyDefeated(GameObject enemy)
    {
        if (activeEnemies.Remove(enemy))
        {
            pendingEnemies.Add(enemy);
            enemy.SetActive(false);
        }
    }

    private void RestoreEnemies()
    {
        foreach (GameObject enemy in pendingEnemies)
        {
            enemy.SetActive(true);
        }

        activeEnemies.AddRange(pendingEnemies);
        pendingEnemies.Clear();
    }

    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == lastCheckpoint)
        {
            return;
        }

        lastCheckpoint = checkpoint;

        Debug.Log("Checkpoint was reached: " + checkpoint);

        respawnPoint = checkpoint.transform;
        respawnScreen = screenManager.CurrentScreen;

        confirmedEnemies.AddRange(pendingEnemies);
        pendingEnemies.Clear();
    }
}
