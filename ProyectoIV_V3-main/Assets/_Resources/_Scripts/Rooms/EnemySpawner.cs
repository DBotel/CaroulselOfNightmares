using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] BoxCollider[] enemySpawnPoints;
    public DungeonRoom parentRoom;
    public DungeonManager dungeonManager;
    GameObject[] spawnedEnemies;
    private List<Vector3> spawnedPositions = new List<Vector3>();

    public void SpawnEnemies()
    {
        spawnedPositions.Clear();
        int numberOfEnemies = Random.Range(2, 6);
        spawnedEnemies = new GameObject[numberOfEnemies];
        int enemiesSpawned = 0;

        float minX = -8.43801f, maxX = 8.43801f;
        float minZ = -4.985f,     maxZ = 4.985f;
        float raycastHeight = 20f, safeDistance = 2f;

        int maxAttempts = 200, attempts = 0;
        int groundMask   = dungeonManager.groundLayer.value;
        int obstacleMask = ~groundMask;

        while (enemiesSpawned < numberOfEnemies && attempts < maxAttempts)
        {
            attempts++;

            Vector3 rayOrigin = transform.TransformPoint(
                new Vector3(
                    Random.Range(minX, maxX),
                    raycastHeight,
                    Random.Range(minZ, maxZ)
                )
            );

            if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundMask))
                continue;

            Vector3 spawnPos = new Vector3(hit.point.x, dungeonManager.fixedEnemyHeight, hit.point.z);

            if (Physics.CheckSphere(spawnPos, safeDistance, obstacleMask))
                continue;
            
            bool tooClose = false;
            foreach (var other in spawnedPositions)
            {
                if (Vector3.Distance(other, spawnPos) < safeDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose)
                continue;

            GameObject prefab = dungeonManager.GetRandomEnemy();
            if (prefab == dungeonManager.morteroPrefab)
                spawnPos.y = hit.point.y;
            Debug.Log($"Spawned {enemiesSpawned} enemies after {attempts} attempts");
        
            GameObject go = Instantiate(prefab, spawnPos, prefab.transform.rotation, transform);
            go.SetActive(false);

            spawnedPositions.Add(spawnPos);
            spawnedEnemies[enemiesSpawned++] = go;
            attempts = 0;
        }

        parentRoom.enemiesSpawned = enemiesSpawned;
        if (enemiesSpawned < spawnedEnemies.Length)
            System.Array.Resize(ref spawnedEnemies, enemiesSpawned);


    }

    public Vector3 GetRandomPointInCollider(Collider collider, float fixedHeight)
    {
        Vector3 randomPoint = Vector3.zero;
        Bounds bounds = collider.bounds;

        randomPoint.x = Random.Range(bounds.min.x, bounds.max.x);
        randomPoint.z = Random.Range(bounds.min.z, bounds.max.z);
        randomPoint.y = fixedHeight;

        if (collider is BoxCollider boxCollider)
        {
            if (boxCollider.bounds.Contains(randomPoint))
            {
                return randomPoint;
            }
        }
        else if (collider is SphereCollider sphereCollider)
        {
            Vector3 center = sphereCollider.bounds.center;
            if (Vector3.Distance(new Vector3(randomPoint.x, center.y, randomPoint.z), center) <= sphereCollider.radius)
            {
                return randomPoint;
            }
        }
        else if (collider is CapsuleCollider capsuleCollider)
        {
            Vector3 center = capsuleCollider.bounds.center;
            if (Vector3.Distance(new Vector3(randomPoint.x, center.y, randomPoint.z), center) <= capsuleCollider.radius)
            {
                return randomPoint;
            }
        }

        return GetRandomPointInCollider(collider, fixedHeight);
    }

    public void EnableEnemies()
    {
        if(spawnedEnemies.Length <= 0) return;

        foreach(GameObject enemy in spawnedEnemies)
        {
            enemy.SetActive(true);
        }
    }

    public GameObject[] GetSpawnedEnemies() { return spawnedEnemies; }
}
