using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PickupItem : MonoBehaviour
{
    [Header("Item Settings")]
    public ItemType itemType;
    public int healthRestoreAmount = 2;
    public float firepowerDuration = 8f;
    public int firepowerDamageBonus = 1;

    [Header("Optional")]
    public bool destroyIfUsed = true;
    public bool allowHealthPickupAtFullHealth = false;

    private bool hasBeenPicked = false;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenPicked)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
        PlayerShooting playerShooting = other.GetComponent<PlayerShooting>();

        if (playerMovement == null)
        {
            Debug.LogWarning("PickupItem: PlayerMovement not found on player.");
            return;
        }

        bool itemWasUsed = false;

        switch (itemType)
        {
            case ItemType.HealthPack:
                if (allowHealthPickupAtFullHealth || playerMovement.health < playerMovement.maxHealth)
                {
                    playerMovement.Heal(healthRestoreAmount);
                    itemWasUsed = true;

                    Debug.Log("PickupItem: Player picked up Health Pack. Restore amount = " + healthRestoreAmount);
                }
                else
                {
                    Debug.Log("PickupItem: Player is already at full health. Health Pack not consumed.");
                }
                break;

            case ItemType.Firepower:
                if (playerShooting != null)
                {
                    playerShooting.ActivateFirepower(firepowerDuration, firepowerDamageBonus);
                    itemWasUsed = true;

                    Debug.Log("PickupItem: Player picked up Firepower. Duration = " +
                              firepowerDuration + ", Bonus = " + firepowerDamageBonus);
                }
                else
                {
                    Debug.LogWarning("PickupItem: PlayerShooting not found on player. Firepower not applied.");
                }
                break;
        }

        if (itemWasUsed && destroyIfUsed)
        {
            hasBeenPicked = true;
            Destroy(gameObject);
        }
    }
}