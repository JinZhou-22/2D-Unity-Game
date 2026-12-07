using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyStrongRanged : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 1.8f;
    public float stopDistance = 5f;
    public float retreatDistance = 2.5f;

    [Header("Detection")]
    public float detectionRange = 8f;
    public LayerMask blockLayer;          // Unbreakable wall layer
    public LayerMask breakableWallLayer;  // Breakable wall layer
    public LayerMask playerLayer;         // Player layer

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootCooldown = 1.2f;
    public float projectileSpeed = 7f;

    [Header("Optional")]
    public bool drawDebugRay = true;

    private Rigidbody2D rb;
    private float shootTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        shootTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 myPos = transform.position;
        Vector2 playerPos = player.position;
        Vector2 dirToPlayer = (playerPos - myPos).normalized;
        float distance = Vector2.Distance(myPos, playerPos);

        // Face direction (optional)
        if (dirToPlayer.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (dirToPlayer.x > 0 ? 1 : -1);
            transform.localScale = scale;
        }

        // Out of detection range: do nothing
        if (distance > detectionRange)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        // Check what is the first thing between enemy and player
        RaycastHit2D hit = Physics2D.Raycast(
            myPos,
            dirToPlayer,
            distance,
            blockLayer | breakableWallLayer | playerLayer
        );

        if (drawDebugRay)
        {
            Debug.DrawRay(myPos, dirToPlayer * distance, Color.magenta);
        }

        bool playerVisible = false;
        bool breakableWallInFront = false;
        Transform breakableWallTarget = null;

        if (hit.collider != null)
        {
            if (((1 << hit.collider.gameObject.layer) & playerLayer) != 0)
            {
                playerVisible = true;
            }
            else if (((1 << hit.collider.gameObject.layer) & breakableWallLayer) != 0)
            {
                breakableWallInFront = true;
                breakableWallTarget = hit.collider.transform;
            }
            else if (((1 << hit.collider.gameObject.layer) & blockLayer) != 0)
            {
                // Unbreakable wall blocks line of sight
                playerVisible = false;
                breakableWallInFront = false;
            }
        }

        // Movement logic
        if (playerVisible)
        {
            // Keep distance for ranged attack
            if (distance > stopDistance)
            {
                rb.velocity = dirToPlayer * moveSpeed;
            }
            else if (distance < retreatDistance)
            {
                rb.velocity = -dirToPlayer * moveSpeed;
            }
            else
            {
                rb.velocity = Vector2.zero;
            }

            TryShoot(dirToPlayer, "Player");
        }
        else if (breakableWallInFront)
        {
            // Stop and shoot breakable wall
            rb.velocity = Vector2.zero;

            Vector2 dirToWall = ((Vector2)breakableWallTarget.position - myPos).normalized;
            TryShoot(dirToWall, "BreakableWall");
        }
        else
        {
            // If blocked by unbreakable wall or nothing useful to shoot, chase a bit
            if (distance > stopDistance)
            {
                rb.velocity = dirToPlayer * moveSpeed;
            }
            else
            {
                rb.velocity = Vector2.zero;
            }
        }
    }

    void TryShoot(Vector2 direction, string targetType)
    {
        if (shootTimer > 0f) return;
        if (projectilePrefab == null) return;

        Transform spawnPoint = firePoint != null ? firePoint : transform;

        GameObject bullet = Instantiate(
            projectilePrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        EnemyProjectile enemyProjectile = bullet.GetComponent<EnemyProjectile>();
        if (enemyProjectile != null)
        {
            enemyProjectile.Initialize(direction.normalized, projectileSpeed, targetType);
        }

        shootTimer = shootCooldown;
    }
}