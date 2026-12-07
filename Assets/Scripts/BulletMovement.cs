using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BulletMovement : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float bulletSpeed = 10f;
    public float lifeTime = 3f;
    public int damage = 1;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;
    public float hitEffectZOffset = -0.1f;
    
    [Header("Hit Sound")]
    public AudioClip hitSound;
    [Range(0f, 1f)] public float soundVolume = 1f;
    private AudioSource audioSource;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private bool hasHit = false;

    private float spawnTime;
    private int bulletID;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bulletID = GetInstanceID();
        audioSource = GetComponent<AudioSource>();

        Debug.Log("[Bullet Awake] ID=" + bulletID +
                  " | position=" + transform.position +
                  "\nCALL STACK:\n" + System.Environment.StackTrace);
    }

    void Start()
    {
        spawnTime = Time.time;

        Debug.Log("[Bullet Start] ID=" + bulletID +
                  " | position=" + transform.position +
                  " | direction=" + moveDirection);

        Destroy(gameObject, lifeTime);

        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.freezeRotation = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        rb.velocity = moveDirection * bulletSpeed;

        if (moveDirection == Vector2.zero)
        {
            Debug.LogWarning("[Bullet Warning] Bullet direction is zero. ID=" + bulletID);
        }
    }

    void FixedUpdate()
    {
        if (hasHit) return;
        rb.velocity = moveDirection * bulletSpeed;
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;

        Debug.Log("[SetDirection] ID=" + bulletID +
                  " | direction=" + moveDirection);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void HandleHit(Collider2D other)
    {
        if (hasHit) return;

        Debug.Log("[Bullet Hit] ID=" + bulletID +
                  " hit " + other.name +
                  " | Tag=" + other.tag);

        if (other.CompareTag("Player"))
        {
            return;
        }

        EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            Debug.Log("[Bullet] Hit enemy. ID=" + bulletID);
            SpawnHitEffect();
            PlayHitSound();
            enemyHealth.TakeDamage(damage);
            DestroyBullet("Hit Enemy");
            return;
        }

        if (other.CompareTag("BreakableWall") || other.CompareTag("DestructibleWall"))
        {
            Debug.Log("[Bullet] Hit breakable wall. ID=" + bulletID);
            SpawnHitEffect();
            PlayHitSound();
            Destroy(other.gameObject);
            DestroyBullet("Hit Breakable Wall");
            return;
        }

        if (other.CompareTag("UnbreakableWall") || other.CompareTag("IndestructibleWall"))
        {
            Debug.Log("[Bullet] Hit unbreakable wall. ID=" + bulletID);
            SpawnHitEffect();
            PlayHitSound();
            DestroyBullet("Hit Unbreakable Wall");
            return;
        }
    }

    private void SpawnHitEffect()
    {
        if (hitEffectPrefab == null)
        {
            Debug.LogWarning("[Bullet Warning] Hit effect prefab is missing.");
            return;
        }

        Vector3 effectPosition = transform.position;
        effectPosition.z += hitEffectZOffset;
        Instantiate(hitEffectPrefab, effectPosition, Quaternion.identity);
    }

    private void PlayHitSound()
    {
        if (hitSound == null)
        {
            Debug.LogWarning("[Bullet Warning] Hit sound clip is missing.");
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(hitSound, soundVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position, soundVolume);
        }
    }

    private void DestroyBullet(string reason)
    {
        hasHit = true;

        Debug.Log("[Bullet Destroy] ID=" + bulletID +
                  " | reason=" + reason +
                  " | lifetime=" + (Time.time - spawnTime));

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        Debug.Log("[Bullet OnDestroy] ID=" + bulletID +
                  " | position=" + transform.position);
    }
}