using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public class PlayerHealthManager : MonoBehaviour
{
    public HealthData healthData;
    public PlayerUI playerUI;
    public PlayableDirector deathTimeline;
    
    private void Start()
    {
        healthData.ResetHealth();
        healthData.ResetArmor();
    }

    public void TakeDamage(float amount)
    {
        healthData.TakeDamage(amount);

        Debug.Log("Player levou dano! Vida atual: " + healthData.currentHealth);
        
        playerUI.UpdateHealthUI(healthData.maxHealth, healthData.currentHealth);
        playerUI.UpdateArmorUI(healthData.maxArmor, healthData.currentArmor);

        if (healthData.IsDead())
        {
            Die();
        }
        
    }

    public void HealDamage(float amount)
    {
        healthData.RestoreHealth(amount);
        playerUI.UpdateHealthUI(healthData.maxHealth, healthData.currentHealth);
    }

    public void HealArmor(float amount)
    {
        healthData.RestoreArmor(amount);
        playerUI.UpdateArmorUI(healthData.maxArmor, healthData.currentArmor);
    }

    void Die()
    {
        Debug.Log("Jogador morreu!");
        deathTimeline.Play();
        
        foreach (AlienController alien in FindObjectsOfType<AlienController>())
        {
            alien.enabled = false;
            alien.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }
}
