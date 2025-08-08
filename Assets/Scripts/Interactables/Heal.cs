using System;
using UnityEngine;

public class Heal : Interactable
{
    public HealData data;

    public override void Interact()
    {
        PlayerHealthManager playerHealthManager = FindObjectOfType<PlayerHealthManager>();
        if (playerHealthManager == null || data == null) return;

        switch (data.type)
        {
            case HealData.EffectType.Health:
                playerHealthManager.HealDamage(data.amount);
                break;

            case HealData.EffectType.Armor:
                playerHealthManager.HealArmor(data.amount);
                break;
        }

        Debug.Log($"Usou {data.itemName}, recuperou {data.amount} de {data.type}");
        Destroy(gameObject);
    }
}
