using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Enemy_Random_Spawn : MonoBehaviour
{
    public float safeZoneRadius = 5f;
    public Tilemap tilemap;

    [SerializeField] private GameObject player;
    public GameObject bossUI;

    private void Awake()
    {
        bossUI.SetActive(false);
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void CallSpawner(GameObject enemyPrefab)
    {
        Vector2 spawnPosition = GetRandomSpawnPosition();
        GameObject enemy = (GameObject)Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.transform.localScale = enemyPrefab.transform.localScale;
        Enemy_Static enemyStt =  enemy.GetComponent<Enemy_Static>();
        enemyStt.LevelModify(Level_Spawner.currentLevel);
        if (enemyStt.isBoss)
        {
            Level_Spawner.isBossLevel = true;
            bossUI.SetActive(true);
            enemy.GetComponent<EnemyAI_Type_Boss>().OnSpawn();
        }
    }

    Vector2 GetRandomSpawnPosition()
    {
        if (player == null) { return new Vector2(10,10); }
        Vector2 playerPosition = player.transform.position;
        Vector3Int mapSize = tilemap.cellBounds.size;
        float angle = UnityEngine.Random.Range(0f, 2f * Mathf.PI);
        float distanceFromPlayer = UnityEngine.Random.Range(safeZoneRadius, 2f * safeZoneRadius);

        float spawnX = playerPosition.x + distanceFromPlayer * Mathf.Cos(angle);
        float spawnY = playerPosition.y + distanceFromPlayer * Mathf.Sin(angle);

        // Clamp spawn position to map borders
        spawnX = Mathf.Clamp(spawnX, tilemap.origin.x, tilemap.origin.x + mapSize.x);
        spawnY = Mathf.Clamp(spawnY, tilemap.origin.y, tilemap.origin.y + mapSize.y);

        return new Vector2(spawnX, spawnY);
    }
}
