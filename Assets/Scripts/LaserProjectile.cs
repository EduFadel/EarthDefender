using System;
using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    public float speed = 10f;
    public AlienController shooter; // Referência ao inimigo que disparou
    public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * (speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Chama o alien que disparou para aplicar dano no player
            shooter?.OnHitPlayer(other.gameObject);
        }

        Destroy(gameObject); // Laser some ao colidir com qualquer coisa
    }
}