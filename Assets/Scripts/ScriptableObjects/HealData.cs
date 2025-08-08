using UnityEngine;

[CreateAssetMenu(fileName = "Consumables", menuName = "Consumables/Consumable")]
public class HealData : ScriptableObject
{
    public enum EffectType
    {
        Health,
        Armor
    }

    [Header("Item Settings")]
    public string itemName;
    public EffectType type;
    public float amount;
    
}
