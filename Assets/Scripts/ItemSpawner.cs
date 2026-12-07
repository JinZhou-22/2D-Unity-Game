using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Item Prefabs")]
    public GameObject firepowerPrefab;
    public GameObject healthPackPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 10f;
    public int maxItemsOnMap = 3;
    [Range(0f, 1f)] public float firepowerChance = 0.5f;

    [Header("Map Reference")]
    public MapGenerator mapGenerator;
    public Transform player;
    public Transform itemParent;

    [Header("Spawn Rules")]
    public float edgePadding = 0.5f;
    public float minDistanceFromPlayer = 2.5f;
    public float minDistanceBetweenItems = 1.2f;
    public LayerMask obstacleLayer;
    public float obstacleCheckRadius = 0.4f;
    public int maxSpawnAttempts = 50;

    [Header("Debug")]
    public bool spawnOneItemAtStart = true;

    private float spawnTimer = 0f;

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

        if (spawnOneItemAtStart)
        {
            TrySpawnItem();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnItem();
        }
    }

    public void TrySpawnItem()
    {
        if (mapGenerator == null)
        {
            Debug.LogWarning("ItemSpawner: MapGenerator is missing.");
            return;
        }

        if (firepowerPrefab == null && healthPackPrefab == null)
        {
            Debug.LogWarning("ItemSpawner: Both item prefabs are missing.");
            return;
        }

        int currentItems = FindObjectsOfType<PickupItem>().Length;
        if (currentItems >= maxItemsOnMap)
        {
            Debug.Log("ItemSpawner: Max items on map reached. Current = " + currentItems);
            return;
        }

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 spawnPos = GetRandomPositionInsidePlayableArea();

            if (!IsFarEnoughFromPlayer(spawnPos))
            {
                continue;
            }

            if (!IsFarEnoughFromOtherItems(spawnPos))
            {
                continue;
            }

            if (IsBlockedByObstacle(spawnPos))
            {
                continue;
            }

            if (SpawnRandomItem(spawnPos))
            {
                return;
            }
        }

        Debug.LogWarning("ItemSpawner: Failed to spawn item after " + maxSpawnAttempts + " attempts.");
    }

    bool SpawnRandomItem(Vector2 position)
    {
        GameObject prefabToSpawn = ChooseRandomPrefab();

        if (prefabToSpawn == null)
        {
            Debug.LogWarning("ItemSpawner: No valid item prefab available.");
            return false;
        }

        GameObject item = Instantiate(prefabToSpawn, position, Quaternion.identity);

        if (itemParent != null)
        {
            item.transform.SetParent(itemParent);
        }

        Debug.Log("ItemSpawner: Spawned " + item.name + " at " + position);
        return true;
    }

    GameObject ChooseRandomPrefab()
    {
        bool hasFirepower = firepowerPrefab != null;
        bool hasHealthPack = healthPackPrefab != null;

        if (hasFirepower && hasHealthPack)
        {
            return Random.value < firepowerChance ? firepowerPrefab : healthPackPrefab;
        }

        if (hasFirepower)
        {
            return firepowerPrefab;
        }

        if (hasHealthPack)
        {
            return healthPackPrefab;
        }

        return null;
    }

    Vector2 GetRandomPositionInsidePlayableArea()
    {
        GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY);

        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);

        return new Vector2(x, y);
    }

    void GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY)
    {
        float tileSize = mapGenerator.tileSize;

        float originX = -(mapGenerator.width - 1) * tileSize / 2f + mapGenerator.mapShiftX;
        float originY = -(mapGenerator.height - 1) * tileSize / 2f + mapGenerator.mapShiftY;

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

    bool IsFarEnoughFromOtherItems(Vector2 position)
    {
        PickupItem[] items = FindObjectsOfType<PickupItem>();

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                continue;
            }

            if (Vector2.Distance(position, items[i].transform.position) < minDistanceBetweenItems)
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

    void OnDrawGizmosSelected()
    {
        if (mapGenerator == null)
        {
            return;
        }

        GetPlayableBounds(out float minX, out float maxX, out float minY, out float maxY);

        Vector3 center = new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, size);
    }
}