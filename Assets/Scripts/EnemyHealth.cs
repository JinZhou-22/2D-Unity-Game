using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int scoreValue = 10;

    [Header("Runtime")]
    [SerializeField] private int currentHealth;

    private bool destroyedByHealth = false;
    private static int illegalDestroyCount = 0;
    private static bool applicationIsQuitting = false;

    private EnemySpawner spawner;

    public int CurrentHealth
    {
        get { return currentHealth; }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;

        Debug.Log("EnemyHealth.SetSpawner: " + gameObject.name +
                  " linked to EnemySpawner.");
    }

    void Awake()
    {
        if (maxHealth < 1)
        {
            maxHealth = 1;
        }

        currentHealth = maxHealth;

        Debug.Log("EnemyHealth.Awake: " + gameObject.name +
                  ", maxHealth=" + maxHealth +
                  ", currentHealth=" + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        Debug.Log("EnemyHealth.TakeDamage: " + gameObject.name +
                  ", damage=" + damage +
                  ", currentHealth=" + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (destroyedByHealth)
        {
            return;
        }

        destroyedByHealth = true;

        Debug.Log("EnemyHealth.Die: " + gameObject.name +
                  " died by health reaching zero (currentHealth=" +
                  currentHealth + "/" + maxHealth + ")");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);

            Debug.Log("EnemyHealth.Die: added score +" + scoreValue);
        }
        else
        {
            Debug.LogWarning("EnemyHealth.Die: GameManager.Instance is null, cannot add score.");
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.NotifyEnemyKilled();
            Debug.Log("EnemyHealth.Die: notified LevelManager that one enemy was killed.");
        }
        else
        {
            Debug.LogWarning("EnemyHealth.Die: LevelManager.Instance is null, cannot notify level progress.");
        }

        if (spawner != null)
        {
            spawner.NotifyEnemyKilled(gameObject);
            Debug.Log("EnemyHealth.Die: notified EnemySpawner for respawn.");
        }
        else
        {
            Debug.LogWarning("EnemyHealth.Die: spawner is null, cannot notify respawn system.");
        }

        Destroy(gameObject);
    }

    public void RequestDestroyWithReason(string reason)
    {
        Debug.Log("EnemyHealth.RequestDestroyWithReason: " + gameObject.name +
                  ", reason='" + reason + "'" +
                  ", currentHealth=" + currentHealth + "/" + maxHealth);

        currentHealth = 0;
        Die();
    }

    void OnApplicationQuit()
    {
        applicationIsQuitting = true;
    }

    void OnDestroy()
    {
        if (applicationIsQuitting)
        {
            return;
        }

        if (!Application.isPlaying)
        {
            return;
        }

        if (!destroyedByHealth && currentHealth > 0)
        {
            illegalDestroyCount++;

            Debug.LogError("========================================");
            Debug.LogError("ILLEGAL DESTROY DETECTED");
            Debug.LogError("Enemy: " + gameObject.name);
            Debug.LogError("Health: " + currentHealth + "/" + maxHealth);
            Debug.LogError("Illegal destroy count: " + illegalDestroyCount);
            Debug.LogError("This enemy was NOT destroyed by EnemyHealth.Die().");
            Debug.LogError("Destroy stack trace:\n" + UnityEngine.StackTraceUtility.ExtractStackTrace());
            Debug.LogError("Possible culprits: EnemySpawner, GameManager, boundary checks, BulletMovement, or other cleanup scripts.");
            Debug.LogError("========================================");
        }
        else if (destroyedByHealth)
        {
            Debug.Log("EnemyHealth.OnDestroy: " + gameObject.name +
                      " properly destroyed by health system (currentHealth=" +
                      currentHealth + "/" + maxHealth + ")");
        }
    }
}