using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class AlienController : MonoBehaviour
{
    public HealthData healthData;
    public WavesController waveController;
    public Animator animator;

    public GameObject laserPrefab;
    public Transform muzzle;
    public float laserCooldown = 1.5f;
    public float attackRange = 10f;
    public float damage = 30f;
    public float stopDistance = 5f;

    private float timeSinceLastLaser;
    private Transform target;
    private NavMeshAgent agent;
    private HealthBar healthBar;
    

    public AudioClip[] audioClips;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag("Player").transform;

        healthData.ResetHealth();
        healthData.ResetArmor();
        healthBar = GetComponentInChildren<HealthBar>();
        if (healthBar != null)
        {
            healthBar.UpdateHealth(healthData.currentHealth, healthData.maxHealth);
            healthBar.UpdateArmor(healthData.currentArmor, healthData.maxArmor);
            healthBar.Setup(transform);
        }
    }

    private void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, target.position);

        if (distanceToPlayer > stopDistance)
        {
            agent.isStopped = false;
            agent.destination = target.position;
        }
        else
        {
            agent.isStopped = true;
        }

        Vector3 lookDirection = (target.position - transform.position).normalized;
        lookDirection.y = 0f;
        if (lookDirection != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 5f);
        }

        timeSinceLastLaser += Time.deltaTime;

        if (distanceToPlayer <= attackRange && timeSinceLastLaser >= laserCooldown)
        {
            FireLaser();
            timeSinceLastLaser = 0f;
        }

        muzzle.LookAt(target);
    }

    void FireLaser()
    {
        animator.SetTrigger("Fire");
        GameObject laser = Instantiate(laserPrefab, muzzle.position, muzzle.rotation);
        LaserProjectile laserScript = laser.GetComponent<LaserProjectile>();
        soundFXController.instance.PlaySoundFXClip(audioClips[0], transform, 1);
        if (laserScript != null)
        {
            laserScript.shooter = this;
        }
    }

    public void OnHitPlayer(GameObject player)
    {
        PlayerHealthManager playerHealth = player.GetComponent<PlayerHealthManager>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Debug.Log("Alien causou dano no jogador: " + damage);
        }
    }

    public void TakeDamage(float amount)
    {
        healthData.TakeDamage(amount);
        
        healthBar.UpdateHealth(healthData.currentHealth, healthData.maxHealth);
        healthBar.UpdateArmor(healthData.currentArmor, healthData.maxArmor);
        
        if (healthData.IsDead())
        {
            Die();
        }
    }

    public void Die()
    {
        // animator.SetTrigger("Dying");
        //
        // if (healthBar != null)
        // {
        //     healthBar.gameObject.SetActive(false); // Esconde a healthbar
        // }
        //
        // agent.isStopped = true;      // Para o movimento
        // agent.velocity = Vector3.zero; // Garante que ele não deslize

        waveController?.onAlienKilled();
        Destroy(gameObject);
    }
}