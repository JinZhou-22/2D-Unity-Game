using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefab")]
    public GameObject enemyPrefab;

    [Header("Enemy Count Settings")]
    public int totalEnemyCount = 10;
    public bool spawnHalfAtStart = true;

    [Header("Respawn Settings")]
    public bool enableRespawn = true;
    public float respawnDelay = 2f;

    [Header("Penalty When Respawn Is Disabled")]
    public bool applyPenaltyWhenNoRespawn = true;
    public int noRespawnPenalty = 1;
    public GameObject gameManagerObject;

    [Header("Map Reference")]
    public MapGenerator mapGenerator;

    [Header("Spawn Margins")]
    public float edgePadding = 0.5f;
    public float minDistanceFromPlayer = 3f;
    public float minDistanceBetweenEnemies = 1.2f;

    [Header("Obstacle Check")]
    public LayerMask obstacleLayer;
    public float obstacleCheckRadius = 0.5f;

    [Header("References")]
    public Transform player;
    public Transform enemyParent;

    [Header("Optional")]
    public int maxSpawnAttemptsPerEnemy = 100;

    private readonly List<GameObject> aliveEnemies = new List<GameObject>();
    private int initialSpawnCount;

    void Start()
    {
        if (mapGenerator == null)
        {
            mapGenerator = FindObjectOfType<MapGenerator>();
        }

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (gameManagerObject == null)
        {
            gameManagerObject = GameObject.Find("GameManager");
        }

        initialSpawnCount = spawnHalfAtStart ? Mathf.CeilToInt(totalEnemyCount * 0.5f) : totalEnemyCount;

        SpawnInitialEnemies();
    }

    public void SpawnInitialEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner: enemyPrefab is not assigned.");
            return;
        }

        if (mapGenerator == null)
        {
            Debug.LogError("EnemySpawner: mapGenerator is not assigned.");
            return;
        }

        ClearDeadEnemyReferences();

        int spawnedCount = 0;

        for (int i = 0; i < initialSpawnCount; i++)
        {
            if (TrySpawnOneEnemy())
            {
                spawnedCount++;
            }
            else
            {
                Debug.LogWarning("EnemySpawner: Failed to spawn initial enemy index " + i);
            }
        }

        Debug.Log("EnemySpawner: Spawned " + spawnedCount + " / " + initialSpawnCount + " initial enemies.");
    }

    public bool TrySpawnOneEnemy()
    {
        if (enemyPrefab == null || mapGenerator == null)
        {
            return false;
        }

        ClearDeadEnemyReferences();

        for (int attempt = 0; attempt < maxSpawnAttemptsPerEnemy; attempt++)
        {
            Vector2 randomPosition = GetRandomPositionInsidePlayableArea();

            if (!IsInsidePlayableArea(randomPosition))
            {
                continue;
            }

            if (!IsFarEnoughFromPlayer(randomPosition))
            {
                continue;
            }

            if (!IsFarEnoughFromAliveEnemies(randomPosition))
            {
                continue;
            }

            if (IsBlockedByObstacle(randomPosition))
            {
                continue;
            }

            GameObject newEnemy = Instantiate(enemyPrefab, randomPosition, Quaternion.identity);

            if (enemyParent != null)
            {
                newEnemy.transform.SetParent(enemyParent);
            }

            aliveEnemies.Add(newEnemy);

            // Automatically try to inject spawner reference into enemy scripts if they support it
            newEnemy.SendMessage("SetSpawner", this, SendMessageOptions.DontRequireReceiver);

            return true;
        }

        return false;
    }

    public void NotifyEnemyKilled(GameObject deadEnemy)
    {
        if (deadEnemy != null)
        {
            aliveEnemies.Remove(deadEnemy);
        }

        ClearDeadEnemyReferences();

        Debug.Log("EnemySpawner: Enemy died. Alive count = " + aliveEnemies.Count);

        if (enableRespawn)
        {
            StartCoroutine(RespawnAfterDelay());
        }
        else
        {
            if (applyPenaltyWhenNoRespawn)
            {
                ApplyNoRespawnPenalty();
            }
        }
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);

        ClearDeadEnemyReferences();

        if (TrySpawnOneEnemy())
        {
            Debug.Log("EnemySpawner: Enemy respawned after delay.");
        }
        else
        {
            Debug.LogWarning("EnemySpawner: Failed to respawn enemy after delay.");
        }
    }

    void ApplyNoRespawnPenalty()
    {
        Debug.Log("EnemySpawner: Respawn disabled. Applying penalty: -" + noRespawnPenalty);

        if (gameManagerObject != null)
        {
            // This tries to call a method on GameManager without causing compile errors
            // Supported method names can be AddScore(int), ChangeScore(int), DeductScore(int), AddPoints(int)
            gameManagerObject.SendMessage("AddScore", -noRespawnPenalty, SendMessageOptions.DontRequireReceiver);
            gameManagerObject.SendMessage("ChangeScore", -noRespawnPenalty, SendMessageOptions.DontRequireReceiver);
            gameManagerObject.SendMessage("DeductScore", noRespawnPenalty, SendMessageOptions.DontRequireReceiver);
            gameManagerObject.SendMessage("AddPoints", -noRespawnPenalty, SendMessageOptions.DontRequireReceiver);
        }
    }

    Vector2 GetRandomPositionInsidePlayableArea()
    {
        GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY);

        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);

        return new Vector2(x, y);
    }

    bool IsInsidePlayableArea(Vector2 position)
    {
        GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY);

        return position.x >= minX &&
               position.x <= maxX &&
               position.y >= minY &&
               position.y <= maxY;
    }

    void GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY)
    {
        float tileSize = mapGenerator.tileSize;

        float originX = -(mapGenerator.width - 1) * tileSize / 2f + mapGenerator.mapShiftX;
        float originY = -(mapGenerator.height - 1) * tileSize / 2f + mapGenerator.mapShiftY;

        // Inner playable area excludes the outer border walls
        minX = originX + tileSize + edgePadding;
        maxX = originX + (mapGenerator.width - 2) * tileSize - edgePadding;

        minY = originY + tileSize + edgePadding;
        maxY = originY + (mapGenerator.height - 2) * tileSize - edgePadding;
    }

    bool IsFarEnoughFromPlayer(Vector2 position)
    {
        if (player == null)
        {
            return true;
        }

        return Vector2.Distance(position, player.position) >= minDistanceFromPlayer;
    }

    bool IsFarEnoughFromAliveEnemies(Vector2 position)
    {
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (aliveEnemies[i] == null)
            {
                aliveEnemies.RemoveAt(i);
                continue;
            }

            float distance = Vector2.Distance(position, aliveEnemies[i].transform.position);
            if (distance < minDistanceBetweenEnemies)
            {
                return false;
            }
        }

        return true;
    }

    bool IsBlockedByObstacle(Vector2 position)
    {
        Collider2D hit = Physics2D.OverlapCircle(position, obstacleCheckRadius, obstacleLayer);
        return hit != null;
    }

    void ClearDeadEnemyReferences()
    {
        for (int i = aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (aliveEnemies[i] == null)
            {
                aliveEnemies.RemoveAt(i);
            }
        }
    }

    public int GetAliveEnemyCount()
    {
        ClearDeadEnemyReferences();
        return aliveEnemies.Count;
    }

    void OnDrawGizmosSelected()
    {
        if (mapGenerator == null)
        {
            return;
        }

        GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY);

        Vector3 center = new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);

        Gizmos.color = Color.yellow;
        for (int i = 0; i < aliveEnemies.Count; i++)
        {
            if (aliveEnemies[i] != null)
            {
                Gizmos.DrawWireSphere(aliveEnemies[i].transform.position, obstacleCheckRadius);
            }
        }
    }
}