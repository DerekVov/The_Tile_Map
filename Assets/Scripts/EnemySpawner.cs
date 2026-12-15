using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    private bool isWaitingToSpawn = false;
    public Tilemap GrassTilemap;
    public GameObject enemyPrefab;
    void Update()
    {
        // if we can spawn baddie
        if (AreaAllEnemiesGone() && !isWaitingToSpawn)
        {
            StartCoroutine(SpawnAfterDelay());
        }    
    }

    private IEnumerator SpawnAfterDelay()
    {
        isWaitingToSpawn = true;
        float delay = Random.Range(GameParameters.EnemyMinimumSpawnDelay, GameParameters.EnemyMaximumSpawnDelay);
        yield return new WaitForSeconds(delay);
        Spawn();
        isWaitingToSpawn = false;
    }

    private void Spawn()
    {
        Vector3 spawnPosition = GetRandomGrassPosition();
        Instantiate(enemyPrefab,spawnPosition, Quaternion.identity);
    }

    private Vector3 GetRandomGrassPosition()
    {
        while (true)
        {
            Vector3 randomWorldPosition = SpawnTools.RandomLocationWorldSpace();
            
            Vector3Int cell = GrassTilemap.WorldToCell(randomWorldPosition);

            if (GrassTilemap.HasTile(cell))
            {
                return GrassTilemap.GetCellCenterWorld(cell);
            }
        }
    }

    private bool AreaAllEnemiesGone()
    {
        List<GameObject> enemies = GameObject.FindGameObjectsWithTag("Enemy").ToList();
        if (enemies.Count == 0)
        {
            return true;
        }

        return false;
    }
    
    
        
}
