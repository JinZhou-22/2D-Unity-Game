using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public Image fillImage;

    [Header("Smooth Effect")]
    public bool smoothDecrease = false;
    public float smoothSpeed = 8f;

    private float currentFill = 1f;

    void Start()
    {
        if (playerMovement == null)
        {
            playerMovement = GetComponentInParent<PlayerMovement>();
        }

        if (fillImage == null)
        {
            Debug.LogError("PlayerHealthBar: fillImage is not assigned on " + gameObject.name);
            return;
        }

        if (playerMovement == null)
        {
            Debug.LogError("PlayerHealthBar: playerMovement not found on " + gameObject.name);
            return;
        }

        ForceRefresh();
    }

    void LateUpdate()
    {
        if (playerMovement == null || fillImage == null)
        {
            return;
        }

        transform.rotation = Quaternion.identity;

        float targetFill = 0f;

        if (playerMovement.maxHealth > 0)
        {
            targetFill = (float)playerMovement.health / playerMovement.maxHealth;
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
        if (playerMovement == null || fillImage == null)
        {
            return;
        }

        float targetFill = 1f;

        if (playerMovement.maxHealth > 0)
        {
            targetFill = (float)playerMovement.health / playerMovement.maxHealth;
        }

        targetFill = Mathf.Clamp01(targetFill);
        currentFill = targetFill;
        fillImage.fillAmount = currentFill;

        Debug.Log("PlayerHealthBar.ForceRefresh: " + gameObject.name +
                  ", fill=" + currentFill +
                  ", health=" + playerMovement.health + "/" + playerMovement.maxHealth);
    }
}