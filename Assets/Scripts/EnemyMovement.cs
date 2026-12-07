using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Chase Settings")]
    public float moveSpeed = 1.2f;
    public float chaseBoostDistance = 3f;
    public float chaseBoostMultiplier = 1.2f;
    public float stopDistance = 0.9f;

    [Header("Attack Settings")]
    public float attackRange = 0.2f;
    public float attackCooldown = 1.0f;
    public int attackDamage = 1;
    public float attackPauseDuration = 0.2f;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayer;
    public float collisionCheckDistance = 0.15f;

    [Header("Boundary Padding")]
    public float boundaryPadding = 0.2f;

    [Header("Visual Settings")]
    public float moveTiltAmount = 3f;

    private Transform player;
    private PlayerMovement playerMovement;
    private Collider2D playerCollider;
    private MapGenerator mapGenerator;
    private Rigidbody2D rb;
    private Collider2D enemyCollider;

    private float originalScaleX;
    private float originalScaleY;
    private float originalScaleZ;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private bool facingRight = true;

    private float lastAttackTime = -Mathf.Infinity;
    private bool isAttackPaused = false;
    private float attackPauseTimer = 0f;

    private Vector2 lastMoveDirection = Vector2.zero;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerMovement = playerObject.GetComponent<PlayerMovement>();
            playerCollider = playerObject.GetComponent<Collider2D>();

            if (playerMovement == null)
            {
                Debug.LogWarning("EnemyMovement: PlayerMovement not found on Player object.");
            }

            if (playerCollider == null)
            {
                Debug.LogWarning("EnemyMovement: Collider2D not found on Player object.");
            }
        }
        else
        {
            Debug.LogWarning("EnemyMovement: Player object with tag 'Player' not found.");
        }

        mapGenerator = FindObjectOfType<MapGenerator>();
        if (mapGenerator != null)
        {
            CalculateMapBounds();
        }
        else
        {
            Debug.LogWarning("EnemyMovement: MapGenerator not found.");
        }

        originalScaleX = Mathf.Abs(transform.localScale.x);
        originalScaleY = Mathf.Abs(transform.localScale.y);
        originalScaleZ = transform.localScale.z;

        SetupRigidBody();
        ApplyVisualDirection();
    }

    void SetupRigidBody()
    {
        if (rb == null) return;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    void FixedUpdate()
    {
        if (player == null || playerMovement == null || mapGenerator == null || rb == null || enemyCollider == null)
            return;

        if (PlayerMovement.IsPaused())
        {
            HoldPosition();
            return;
        }

        UpdateAttackPause();

        float centerDistanceToPlayer = Vector2.Distance(rb.position, player.position);
        float edgeDistanceToPlayer = GetEdgeDistanceToPlayer();

        if (!isAttackPaused)
        {
            if (edgeDistanceToPlayer > stopDistance)
            {
                MoveEnemy(centerDistanceToPlayer);
            }
            else
            {
                HoldPosition();
            }
        }
        else
        {
            HoldPosition();
        }

        CheckAttack(edgeDistanceToPlayer);
        UpdateFacingDirection();
        ApplyVisualDirection();
    }

    float GetEdgeDistanceToPlayer()
    {
        if (playerCollider == null || enemyCollider == null)
        {
            return Vector2.Distance(rb.position, player.position);
        }

        ColliderDistance2D colliderDistance = enemyCollider.Distance(playerCollider);

        // distance > 0  : separated
        // distance = 0  : touching
        // distance < 0  : overlapping
        return Mathf.Max(0f, colliderDistance.distance);
    }

    void UpdateAttackPause()
    {
        if (!isAttackPaused)
            return;

        attackPauseTimer -= Time.fixedDeltaTime;

        if (attackPauseTimer <= 0f)
        {
            attackPauseTimer = 0f;
            isAttackPaused = false;
        }
    }

    void MoveEnemy(float centerDistanceToPlayer)
    {
        Vector2 currentPos = rb.position;
        Vector2 direction = ((Vector2)player.position - currentPos).normalized;

        float currentSpeed = moveSpeed;
        if (centerDistanceToPlayer < chaseBoostDistance)
        {
            currentSpeed *= chaseBoostMultiplier;
        }

        Vector2 desiredMove = direction * currentSpeed * Time.fixedDeltaTime;
        Vector2 targetPos = currentPos;

        bool canMoveX = true;
        bool canMoveY = true;

        if (Mathf.Abs(desiredMove.x) > 0.0001f)
        {
            Vector2 xDir = new Vector2(Mathf.Sign(desiredMove.x), 0f);
            canMoveX = !WillHitObstacle(xDir, Mathf.Abs(desiredMove.x) + collisionCheckDistance);
        }

        if (Mathf.Abs(desiredMove.y) > 0.0001f)
        {
            Vector2 yDir = new Vector2(0f, Mathf.Sign(desiredMove.y));
            canMoveY = !WillHitObstacle(yDir, Mathf.Abs(desiredMove.y) + collisionCheckDistance);
        }

        if (canMoveX)
        {
            targetPos.x += desiredMove.x;
        }

        if (canMoveY)
        {
            targetPos.y += desiredMove.y;
        }

        targetPos = ClampToMapBounds(targetPos);

        Vector2 actualMove = targetPos - currentPos;

        if (actualMove.sqrMagnitude > 0.000001f)
        {
            lastMoveDirection = actualMove.normalized;
            rb.MovePosition(targetPos);
        }
        else
        {
            lastMoveDirection = Vector2.zero;
            rb.MovePosition(currentPos);
        }
    }

    void HoldPosition()
    {
        Vector2 clampedPos = ClampToMapBounds(rb.position);
        rb.MovePosition(clampedPos);
        lastMoveDirection = Vector2.zero;
    }

    Vector2 ClampToMapBounds(Vector2 position)
    {
        position.x = Mathf.Clamp(position.x, minX + boundaryPadding, maxX - boundaryPadding);
        position.y = Mathf.Clamp(position.y, minY + boundaryPadding, maxY - boundaryPadding);
        return position;
    }

    void CheckAttack(float edgeDistanceToPlayer)
{
    Debug.Log(
        "[Enemy1 Check] edgeDistance=" + edgeDistanceToPlayer.ToString("F3") +
        " | attackRange=" + attackRange.ToString("F3") +
        " | stopDistance=" + stopDistance.ToString("F3") +
        " | enemyPos=" + transform.position +
        " | playerPos=" + player.position
    );

    if (edgeDistanceToPlayer > attackRange)
    {
        Debug.Log("[Enemy1 Check] Not in attack range.");
        return;
    }

    if (Time.time - lastAttackTime < attackCooldown)
    {
        Debug.Log("[Enemy1 Check] Cooldown not finished.");
        return;
    }

    Debug.Log("[Enemy1 Check] Attack condition passed.");
    PerformAttack();
}

void PerformAttack()
{
    lastAttackTime = Time.time;

    if (attackPauseDuration > 0f)
    {
        isAttackPaused = true;
        attackPauseTimer = attackPauseDuration;
    }

    if (playerMovement != null)
    {
        Debug.Log("[Enemy1 Melee] Attacked player! Damage: " + attackDamage);
        playerMovement.TakeDamage(attackDamage);
    }
    else
    {
        Debug.LogWarning("[Enemy1 Melee] playerMovement is NULL!");
    }
}

    bool WillHitObstacle(Vector2 direction, float distance)
    {
        if (direction == Vector2.zero || rb == null)
            return false;

        RaycastHit2D hit = Physics2D.Raycast(rb.position, direction, distance, obstacleLayer);

        if (hit.collider == null)
            return false;

        if (hit.collider == enemyCollider)
            return false;

        return true;
    }

    void UpdateFacingDirection()
    {
        if (player == null)
            return;

        float dx = player.position.x - rb.position.x;

        if (dx > 0.01f)
        {
            facingRight = true;
        }
        else if (dx < -0.01f)
        {
            facingRight = false;
        }
    }

    void ApplyVisualDirection()
    {
        float scaleX = facingRight ? originalScaleX : -originalScaleX;

        float zRotation = 0f;
        if (lastMoveDirection.sqrMagnitude > 0.0001f)
        {
            zRotation = Mathf.Clamp(lastMoveDirection.x * -moveTiltAmount, -moveTiltAmount, moveTiltAmount);
        }

        transform.localScale = new Vector3(scaleX, originalScaleY, originalScaleZ);
        transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
    }

    void CalculateMapBounds()
    {
        float tileSize = mapGenerator.tileSize;
        int width = mapGenerator.width;
        int height = mapGenerator.height;

        float offsetX = -(width - 1) * tileSize / 2f + mapGenerator.mapShiftX;
        float offsetY = -(height - 1) * tileSize / 2f + mapGenerator.mapShiftY;

        minX = offsetX + tileSize;
        maxX = offsetX + (width - 2) * tileSize;

        minY = offsetY + tileSize;
        maxY = offsetY + (height - 2) * tileSize;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.1f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, stopDistance);
    }
}