using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour {
    
    // Suponha que você tenha uma lista ou array de armas
    public List<Weapon> allWeapons;
    public Weapon currentWeapon;

    public void EquipWeapon(int index) {
        if(currentWeapon.timeSinceFired >= currentWeapon.timeBetweenShots )
            if (index >= 0 && index < allWeapons.Count) {
                currentWeapon = allWeapons[index];
            
                for (int i = 0; i < allWeapons.Count; i++) {
                    allWeapons[i].gameObject.SetActive(i == index);
                }
            }
    }
}

