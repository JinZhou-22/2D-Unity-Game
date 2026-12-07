using UnityEngine;
using System.Collections.Generic;

public class MapGenerator : MonoBehaviour
{
    [Header("Map Size")]
    public int width = 23;
    public int height = 23;
    public float tileSize = 1f;

    [Header("Map Position Offset")]
    public float mapShiftX = 0f;
    public float mapShiftY = 0f;

    [Header("Prefabs")]
    public GameObject floorPrefab;
    public GameObject breakableWallPrefab;
    public GameObject unbreakableWallPrefab;
    public GameObject player;
    public GameObject bulletSpeedPrefab;
    public GameObject healthPrefab;

    [Header("Random Generation")]
    [Range(0f, 1f)]
    public float breakableChance = 0.08f;
    [Range(0f, 1f)]
    public float unbreakableChance = 0.03f;

    [Header("Safe Area")]
    public Vector2Int playerSpawnGrid = new Vector2Int(1, 1);
    public int safeRadius = 2;

    [Header("Boundary Settings")]
    public bool autoSetBoundaries = true;
    public float customBoundaryPadding = -1f;

    private Transform mapParent;
    private Vector3 mapOffset;
    private Bounds rawMapBounds;
    private List<Vector2Int> validItemPositions = new List<Vector2Int>();

    void Start()
    {
        GenerateMap();
    }

    public void GenerateMap()
    {
        if (mapParent != null)
            DestroyImmediate(mapParent.gameObject);

        GameObject parentObject = new GameObject("GeneratedMap");
        mapParent = parentObject.transform;

        float offsetX = -(width - 1) * tileSize / 2f + mapShiftX;
        float offsetY = -(height - 1) * tileSize / 2f + mapShiftY;
        mapOffset = new Vector3(offsetX, offsetY, 0f);

        CalculateRawMapBounds();
        validItemPositions.Clear();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 worldPos = GridToWorldPosition(x, y);

                if (floorPrefab != null)
                    Instantiate(floorPrefab, worldPos, Quaternion.identity, mapParent);

                if (IsBorder(x, y))
                {
                    if (unbreakableWallPrefab != null)
                        Instantiate(unbreakableWallPrefab, worldPos, Quaternion.identity, mapParent);
                    continue;
                }

                if (IsInSafeZone(x, y) || IsNearSpawnPath(x, y))
                    continue;

                bool hasWall = false;
                float roll = Random.value;

                if (roll < unbreakableChance)
                {
                    if (unbreakableWallPrefab != null)
                        Instantiate(unbreakableWallPrefab, worldPos, Quaternion.identity, mapParent);
                    hasWall = true;
                }
                else if (roll < unbreakableChance + breakableChance)
                {
                    if (breakableWallPrefab != null)
                        Instantiate(breakableWallPrefab, worldPos, Quaternion.identity, mapParent);
                    hasWall = true;
                }

                if (!hasWall)
                    validItemPositions.Add(new Vector2Int(x, y));
            }
        }

        PlacePlayerAtSpawn();
        if (autoSetBoundaries)
            SetMapBoundaries();

        SpawnStartingItems();
    }

    void SpawnStartingItems()
    {
        if (validItemPositions.Count < 2) return;

        List<Vector2Int> pos = GetRandomPositions(2);
        SpawnItem(bulletSpeedPrefab, pos[0]);
        SpawnItem(healthPrefab, pos[1]);
    }

    public void OnItemCollected()
    {
        if (validItemPositions.Count == 0) return;

        GameObject randomPrefab = Random.value > 0.5f ? bulletSpeedPrefab : healthPrefab;
        Vector2Int randomPos = GetRandomPositions(1)[0];
        SpawnItem(randomPrefab, randomPos);
    }

    void SpawnItem(GameObject prefab, Vector2Int gridPos)
    {
        if (prefab == null) return;

        Vector3 worldPos = GridToWorldPosition(gridPos.x, gridPos.y);
        GameObject item = Instantiate(prefab, worldPos, Quaternion.identity, mapParent);

        ItemPickup pickup = item.GetComponent<ItemPickup>();
        if (pickup == null) pickup = item.AddComponent<ItemPickup>();
        pickup.generator = this;
    }

    List<Vector2Int> GetRandomPositions(int count)
    {
        List<Vector2Int> result = new List<Vector2Int>(validItemPositions);
        List<Vector2Int> output = new List<Vector2Int>();

        for (int i = 0; i < count; i++)
        {
            if (result.Count == 0) break;
            int index = Random.Range(0, result.Count);
            output.Add(result[index]);
            result.RemoveAt(index);
        }
        return output;
    }

    Vector3 GridToWorldPosition(int x, int y)
    {
        return new Vector3(x * tileSize, y * tileSize, 0f) + mapOffset;
    }

    void CalculateRawMapBounds()
    {
        Vector3 minPos = GridToWorldPosition(0, 0);
        Vector3 maxPos = GridToWorldPosition(width - 1, height - 1);
        rawMapBounds.SetMinMax(minPos, maxPos);
    }

    bool IsBorder(int x, int y)
    {
        return x == 0 || y == 0 || x == width - 1 || y == height - 1;
    }

    bool IsInSafeZone(int x, int y)
    {
        return Mathf.Abs(x - playerSpawnGrid.x) <= safeRadius && Mathf.Abs(y - playerSpawnGrid.y) <= safeRadius;
    }

    bool IsNearSpawnPath(int x, int y)
    {
        return (x <= 5 && y <= 2) || (x <= 2 && y <= 5);
    }

    void PlacePlayerAtSpawn()
    {
        if (player == null) return;
        Vector3 spawnPos = GridToWorldPosition(playerSpawnGrid.x, playerSpawnGrid.y);
        player.transform.position = spawnPos;
    }

    private void SetMapBoundaries()
    {
        if (player == null) return;
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm == null) return;

        float padding = customBoundaryPadding >= 0 ? customBoundaryPadding : 0.3f;

        Vector3 min = rawMapBounds.min + new Vector3(padding, padding, 0);
        Vector3 max = rawMapBounds.max - new Vector3(padding, padding, 0);
        Bounds bounds = new Bounds();
        bounds.SetMinMax(min, max);

        pm.SetMapBounds(bounds);
    }

    public void RegenerateMap() => GenerateMap();

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || rawMapBounds.size == Vector3.zero) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(rawMapBounds.center, rawMapBounds.size);

        if (player != null)
        {
            Gizmos.color = Color.green;
            float pad = customBoundaryPadding >= 0 ? customBoundaryPadding : 0.3f;
            Vector3 min = rawMapBounds.min + new Vector3(pad, pad, 0);
            Vector3 max = rawMapBounds.max - new Vector3(pad, pad, 0);
            Gizmos.DrawWireCube((min + max) / 2f, max - min);
        }
    }
}

public class ItemPickup : MonoBehaviour
{
    public MapGenerator generator;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            generator.OnItemCollected();
        }
    }
}