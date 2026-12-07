using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float lifeTime = 3f;
    public int damage = 1;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;
    public AudioClip hitSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float moveSpeed;
    private string targetType;
    private AudioSource audioSource;

    public void Initialize(Vector2 direction, float speed, string newTargetType)
    {
        moveDirection = direction.normalized;
        moveSpeed = speed;
        targetType = newTargetType;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    void Start()
    {
        rb.velocity = moveDirection * moveSpeed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (targetType == "Player" && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            SpawnHitEffect();
            PlayHitSound();
            Destroy(gameObject);
            return;
        }

        if (targetType == "BreakableWall" && other.CompareTag("BreakableWall"))
        {
            Destroy(other.gameObject);

            SpawnHitEffect();
            PlayHitSound();
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("UnbreakableWall"))
        {
            SpawnHitEffect();
            PlayHitSound();
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall"))
        {
            SpawnHitEffect();
            PlayHitSound();
            Destroy(gameObject);
        }
    }

    void SpawnHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }
    }

    void PlayHitSound()
    {
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound, soundVolume);
        }
    }
}