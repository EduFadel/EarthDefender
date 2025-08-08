using UnityEngine;

[CreateAssetMenu(fileName="Weapon", menuName="Weapon/Gun")]
public class WeaponData : ScriptableObject
{

    public string name;
    public int damage;
    public int maxAmmo;
    public int rpm;
    public int maxDistance;
    public int currentAmmo;
    public int reloadTime;
    
}
