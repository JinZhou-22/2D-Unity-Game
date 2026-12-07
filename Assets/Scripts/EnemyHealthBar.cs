using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    public EnemyHealth enemyHealth;
    public Image fillImage;

    [Header("Smooth Effect")]
    public bool smoothDecrease = false;
    public float smoothSpeed = 8f;

    private float currentFill = 1f;

    void Start()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }

        if (fillImage == null)
        {
            Debug.LogError("EnemyHealthBar: fillImage is not assigned on " + gameObject.name);
            return;
        }

        if (enemyHealth == null)
        {
            Debug.LogError("EnemyHealthBar: enemyHealth not found on " + gameObject.name);
            return;
        }

        ForceRefresh();
    }

    void LateUpdate()
    {
        if (enemyHealth == null || fillImage == null)
        {
            return;
        }

        transform.rotation = Quaternion.identity;

        float targetFill = 0f;

        if (enemyHealth.MaxHealth > 0)
        {
            targetFill = (float)enemyHealth.CurrentHealth / enemyHealth.MaxHealth;
        }

        targetFill = Mathf.Clamp01(targetFill);

        if (smoothDecrease)
        {
            currentFill = Mathf.Lerp(currentFill, targetFill, smoothSpeed * Time.deltaTime);
        }
        else
        {
            currentFill = targetFill;
        }

        fillImage.fillAmount = currentFill;
    }

    public void ForceRefresh()
    {
        if (enemyHealth == null || fillImage == null)
        {
            return;
        }

        float targetFill = 1f;

        if (enemyHealth.MaxHealth > 0)
        {
            targetFill = (float)enemyHealth.CurrentHealth / enemyHealth.MaxHealth;
        }

        targetFill = Mathf.Clamp01(targetFill);
        currentFill = targetFill;
        fillImage.fillAmount = currentFill;

        Debug.Log("EnemyHealthBar.ForceRefresh: " + gameObject.name +
                  ", fill=" + currentFill +
                  ", health=" + enemyHealth.CurrentHealth + "/" + enemyHealth.MaxHealth);
    }
}