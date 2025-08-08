using UnityEngine;

[CreateAssetMenu(fileName = "Health", menuName = "Health/HP")]
public class HealthData : ScriptableObject
{
    public float maxHealth = 100;
    public float currentHealth;
    public float maxArmor = 100;
    public float currentArmor;
    [Range(0f, 100f)]
    public float armorDamageReceive = 20f;
    public bool useArmor = false;

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

    public void ResetArmor()
    {
        currentArmor = maxArmor;
    }

    public void TakeDamage(float amount)
    {
        if (currentArmor > 0 && useArmor)
        {
            float reducedDamage = amount * (armorDamageReceive/100);
            currentArmor -= reducedDamage;

            if (currentArmor < 0)
            {
                float overflow = -currentArmor;
                currentArmor = 0;
                currentHealth -= overflow;
            }
        }
        else
        {
            currentHealth -= amount;
        }
    }

    public void RestoreHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }

    public void RestoreArmor(float amount)
    {
        currentArmor = Mathf.Clamp(currentArmor + amount, 0, maxArmor);
    }

    public bool IsDead()
    {
        return currentHealth <= 0f;
    }
}