using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public float bulletOffsetDistance = 1.0f;
    public float minShootDistance = 0.15f;

    [Header("Bullet Damage")]
    public int baseDamage = 1;

    [Header("Shoot Safety")]
    public float blockShootAtStartTime = 0.3f;
    public float blockShootAfterFocusTime = 0.2f;

    [Header("Firepower Effect")]
    public bool firepowerActive = false;
    public int currentDamageBonus = 0;
    public float firepowerEndTime = 0f;

    [Header("Shoot Sound")]
    public AudioClip shootSound;
    [Range(0, 1)] public float shootVolume = 0.5f;

    private Collider2D[] playerColliders;
    private float startTime;
    private float lastFocusTime = -999f;
    private AudioSource audioSource;

    void Start()
    {
        playerColliders = GetComponents<Collider2D>();
        startTime = Time.time;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        Debug.Log("[PlayerShooting Start] gameObject=" + gameObject.name +
                  " | startTime=" + startTime);
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            lastFocusTime = Time.time;
            Debug.Log("[PlayerShooting Focus] regained focus at " + lastFocusTime);
        }
    }

    void Update()
    {
        UpdateFirepowerState();

        if (PlayerMovement.IsPaused())
        {
            return;
        }

        if (Time.time - startTime < blockShootAtStartTime)
        {
            return;
        }

        if (Time.time - lastFocusTime < blockShootAfterFocusTime)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[PlayerShooting Update] MouseButtonDown detected on " + gameObject.name);
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.Log("[PlayerShooting Shoot] called on " + gameObject.name);

        if (bulletPrefab == null)
        {
            Debug.LogError("Bullet Prefab is not assigned!");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        PlayShootSound();

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0f;

        Vector2 direction = (Vector2)(mouseWorldPosition - transform.position);
        float distance = direction.magnitude;

        if (distance < minShootDistance)
        {
            direction = Vector2.right;
        }
        else
        {
            direction.Normalize();
        }

        Vector3 spawnPosition = transform.position + (Vector3)(direction * bulletOffsetDistance);

        Debug.Log("[PlayerShooting Shoot] spawnPosition=" + spawnPosition +
                  " | mouseWorldPosition=" + mouseWorldPosition +
                  " | direction=" + direction);

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);

        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        if (bulletMovement != null)
        {
            bulletMovement.damage = GetCurrentBulletDamage();
            bulletMovement.SetDirection(direction);

            Debug.Log("[PlayerShooting Shoot] bullet damage = " + bulletMovement.damage);
        }
        else
        {
            Debug.LogWarning("BulletMovement script is missing on bullet prefab.");
        }

        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        if (bulletCollider != null && playerColliders != null)
        {
            foreach (Collider2D playerCollider in playerColliders)
            {
                if (playerCollider != null)
                {
                    Physics2D.IgnoreCollision(bulletCollider, playerCollider);
                }
            }
        }
    }

    void PlayShootSound()
    {
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound, shootVolume);
        }
    }

    public void ActivateFirepower(float duration, int damageBonus)
    {
        if (duration <= 0f)
        {
            return;
        }

        firepowerActive = true;
        currentDamageBonus = Mathf.Max(0, damageBonus);
        firepowerEndTime = Time.time + duration;

        Debug.Log("[PlayerShooting ActivateFirepower] firepower activated" +
                  " | duration=" + duration +
                  " | damageBonus=" + currentDamageBonus +
                  " | endTime=" + firepowerEndTime);
    }

    void UpdateFirepowerState()
    {
        if (!firepowerActive)
        {
            return;
        }

        if (Time.time >= firepowerEndTime)
        {
            firepowerActive = false;
            currentDamageBonus = 0;

            Debug.Log("[PlayerShooting UpdateFirepowerState] firepower expired");
        }
    }

    public int GetCurrentBulletDamage()
    {
        if (firepowerActive && Time.time < firepowerEndTime)
        {
            return baseDamage + currentDamageBonus;
        }

        return baseDamage;
    }

    public bool IsFirepowerActive()
    {
        return firepowerActive && Time.time < firepowerEndTime;
    }

    public float GetRemainingFirepowerTime()
    {
        if (!IsFirepowerActive())
        {
            return 0f;
        }

        return firepowerEndTime - Time.time;
    }
}