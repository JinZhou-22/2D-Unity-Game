using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 12f;
    public float acceleration = 12f;
    public float deceleration = 16f;

    [Header("Sprint Settings")]
    public float sprintDuration = 1.5f;
    public float sprintCooldown = 2.5f;

    [Header("Player Stats")]
    public int maxHealth = 5;
    public int health = 5;
    public int lives = 3;

    [Header("Visual")]
    public Color normalColor = Color.white;
    public Color sprintColor = Color.yellow;
    public Color hurtColor = new Color(1f, 0.35f, 0.55f, 1f);

    public Vector3 normalScale = new Vector3(1f, 1f, 1f);
    public Vector3 sprintScale = new Vector3(1.15f, 1.15f, 1f);
    public float scaleSmoothSpeed = 10f;

    [Header("Visual Toggle")]
    public bool enableFlip = false;
    public bool enableTilt = false;

    public float tiltAngle = 4f;
    public float tiltSmoothSpeed = 8f;

    [Header("Damage Feedback")]
    public float hurtFlashDuration = 0.2f;
    public float damageInvincibleDuration = 0.3f;

    [Header("Hit Effect")]
    public GameObject hurtEffectPrefab;
    public Vector3 hurtEffectOffset = new Vector3(0f, 0.15f, 0f);

    [Header("Knockback")]
    public float knockbackForce = 2.2f;
    public float knockbackDuration = 0.12f;

    [Header("Map Boundaries")]
    [SerializeField] private bool enableMapBoundaries = true;
    [SerializeField] private float boundaryPadding = 0.3f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private CapsuleCollider2D playerCollider;

    private Vector2 inputMovement;
    private Vector2 currentVelocity;
    private Vector2 knockbackVelocity;

    private bool isSprinting = false;
    private bool isSprintCoolingDown = false;
    private float sprintTimer = 0f;
    private float cooldownTimer = 0f;

    private bool isInvincible = false;
    private bool isKnockbackActive = false;
    private bool isDead = false;
    private bool isHurtFlashing = false;

    private bool isPaused = false;

    private Bounds mapBounds;
    private bool hasMapBounds = false;

    void Start()
    {
        ResetPauseState();
        isPaused = false;

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<CapsuleCollider2D>();

        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        health = Mathf.Clamp(health, 1, maxHealth);
        isDead = false;
        isInvincible = false;
        isKnockbackActive = false;
        isHurtFlashing = false;
        isPaused = false;

        normalScale = MakePositiveScale(normalScale);
        sprintScale = MakePositiveScale(sprintScale);
        transform.localScale = normalScale;

        if (sr != null)
        {
            sr.color = normalColor;
            sr.flipX = false;
        }

        transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        HandlePause();

        if (isPaused || isDead)
        {
            inputMovement = Vector2.zero;
            UpdateVisuals();
            return;
        }

        HandleMovementInput();
        HandleSprint();
        UpdateVisuals();

        if (Input.GetKeyDown(KeyCode.B))
        {
            DebugCurrentBounds();
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (isPaused || isDead)
        {
            rb.velocity = Vector2.zero;
            currentVelocity = Vector2.zero;
            return;
        }

        MovePlayer();
    }

    void HandleMovementInput()
    {
        inputMovement.x = Input.GetAxisRaw("Horizontal");
        inputMovement.y = Input.GetAxisRaw("Vertical");
        inputMovement = inputMovement.normalized;
    }

    void MovePlayer()
    {
        float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;
        Vector2 targetVelocity = inputMovement * currentSpeed;

        float smoothRate = inputMovement != Vector2.zero ? acceleration : deceleration;
        currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, smoothRate * Time.fixedDeltaTime);

        Vector2 finalVelocity = currentVelocity;

        if (isKnockbackActive)
        {
            finalVelocity += knockbackVelocity;
        }

        Vector2 targetPosition = rb.position + finalVelocity * Time.fixedDeltaTime;

        if (enableMapBoundaries && hasMapBounds)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, mapBounds.min.x, mapBounds.max.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, mapBounds.min.y, mapBounds.max.y);
        }

        rb.MovePosition(targetPosition);
    }

    void HandleSprint()
    {
        bool shiftHeld = Input.GetKey(KeyCode.LeftShift);
        bool isMoving = inputMovement != Vector2.zero;

        if (isSprintCoolingDown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                isSprintCoolingDown = false;
            }
        }

        if (!isSprintCoolingDown && shiftHeld && isMoving)
        {
            isSprinting = true;
            sprintTimer += Time.deltaTime;

            if (sprintTimer >= sprintDuration)
            {
                StopSprint();
            }
        }
        else
        {
            if (isSprinting)
            {
                StopSprint();
            }
        }
    }

    void StopSprint()
    {
        isSprinting = false;
        isSprintCoolingDown = true;
        cooldownTimer = sprintCooldown;
        sprintTimer = 0f;
    }

    void UpdateVisuals()
    {
        KeepFixedFacing();
        HandleScale();
        HandleColor();
    }

    void KeepFixedFacing()
    {
        if (sr != null)
        {
            sr.flipX = false;
        }

        transform.rotation = Quaternion.identity;
    }

    void HandleScale()
    {
        Vector3 targetScale = isSprinting ? sprintScale : normalScale;
        targetScale = MakePositiveScale(targetScale);

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            scaleSmoothSpeed * Time.deltaTime
        );
    }

    void HandleColor()
    {
        if (sr == null || isHurtFlashing)
            return;

        sr.color = isSprinting ? sprintColor : normalColor;
    }

    Vector3 MakePositiveScale(Vector3 scaleValue)
    {
        return new Vector3(
            Mathf.Abs(scaleValue.x),
            Mathf.Abs(scaleValue.y),
            Mathf.Abs(scaleValue.z <= 0f ? 1f : scaleValue.z)
        );
    }

    public void SetMapBounds(Bounds bounds)
    {
        mapBounds = bounds;
        hasMapBounds = true;

        if (rb != null)
        {
            Vector3 currentPos = transform.position;
            Vector3 clampedPos = new Vector3(
                Mathf.Clamp(currentPos.x, mapBounds.min.x, mapBounds.max.x),
                Mathf.Clamp(currentPos.y, mapBounds.min.y, mapBounds.max.y),
                currentPos.z
            );

            if (Vector3.Distance(currentPos, clampedPos) > 0.01f)
            {
                transform.position = clampedPos;
            }
        }
    }

    public void DisableMapBoundaries()
    {
        hasMapBounds = false;
    }

    public void EnableMapBoundaries()
    {
        if (enableMapBoundaries)
        {
            hasMapBounds = true;
        }
    }

    public float GetBoundaryPadding()
    {
        return boundaryPadding;
    }

    public void DebugCurrentBounds()
    {
        if (hasMapBounds)
        {
            Debug.Log($"X Range: [{mapBounds.min.x:F2}, {mapBounds.max.x:F2}]");
            Debug.Log($"Y Range: [{mapBounds.min.y:F2}, {mapBounds.max.y:F2}]");
            Debug.Log($"Player Position: {transform.position:F2}");
        }
        else
        {
            Debug.Log("No map boundaries have been set!");
        }
    }

    public bool IsWithinBounds()
    {
        if (!hasMapBounds) return true;

        return transform.position.x >= mapBounds.min.x &&
               transform.position.x <= mapBounds.max.x &&
               transform.position.y >= mapBounds.min.y &&
               transform.position.y <= mapBounds.max.y;
    }

    public Bounds GetCurrentBounds()
    {
        return mapBounds;
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible || isDead)
            return;

        health -= damage;
        health = Mathf.Max(health, 0);

        Debug.Log("Player took damage. Health = " + health + ", Lives = " + lives);

        if (hurtEffectPrefab != null)
        {
            Instantiate(hurtEffectPrefab, transform.position + hurtEffectOffset, Quaternion.identity);
        }

        StartCoroutine(HurtFlash());
        StartCoroutine(Invincible());

        if (health <= 0)
        {
            lives--;
            Debug.Log("Player lost one life. Remaining lives = " + lives);

            if (lives > 0)
            {
                health = maxHealth;
                Debug.Log("Player respawned with full health.");
            }
            else
            {
                HandlePlayerDeath();
            }
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (isDead)
        {
            return;
        }

        int oldHealth = health;
        health += amount;
        health = Mathf.Clamp(health, 0, maxHealth);

        Debug.Log("PlayerMovement.Heal: health " + oldHealth + " -> " + health + " / " + maxHealth);
    }

    void HandlePlayerDeath()
    {
        if (isDead)
            return;

        isDead = true;
        isPaused = true;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        currentVelocity = Vector2.zero;
        inputMovement = Vector2.zero;

        Debug.Log("Player died. Game Over.");

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ShowLosePanel("You have been defeated. No lives remaining.");
        }
        else
        {
            Debug.LogWarning("PlayerMovement: LevelManager.Instance is null.");
            Time.timeScale = 0f;
        }
    }

    IEnumerator HurtFlash()
    {
        if (sr == null)
            yield break;

        isHurtFlashing = true;
        sr.color = hurtColor;

        yield return new WaitForSecondsRealtime(hurtFlashDuration);

        if (!isDead)
        {
            sr.color = isSprinting ? sprintColor : normalColor;
        }

        isHurtFlashing = false;
    }

    IEnumerator Invincible()
    {
        isInvincible = true;
        yield return new WaitForSecondsRealtime(damageInvincibleDuration);
        isInvincible = false;
    }

    public void ApplyKnockback(Vector2 sourcePosition)
    {
        if (rb == null || isDead)
            return;

        Vector2 direction = ((Vector2)transform.position - sourcePosition).normalized;

        if (direction == Vector2.zero)
        {
            direction = Vector2.up;
        }

        StopCoroutine(nameof(KnockbackRoutine));
        StartCoroutine(KnockbackRoutine(direction));
    }

    IEnumerator KnockbackRoutine(Vector2 direction)
    {
        isKnockbackActive = true;
        knockbackVelocity = direction * knockbackForce;

        yield return new WaitForSecondsRealtime(knockbackDuration);

        knockbackVelocity = Vector2.zero;
        isKnockbackActive = false;
    }

    void HandlePause()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isDead)
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }

            currentVelocity = Vector2.zero;
        }
    }

    public static bool IsPaused()
    {
        return Time.timeScale == 0f;
    }

    public static void ResetPauseState()
    {
        Time.timeScale = 1f;
    }
}