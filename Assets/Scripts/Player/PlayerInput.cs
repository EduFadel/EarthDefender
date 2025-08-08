using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public static Action fireInput;
    public static Action reloadInput;
    public static Action aimInput;
    public PlayerWeaponManager weaponManager;
    public PlayerHealthManager healthManager;
    
    private void Update()
    {
        if (Time.timeScale == 0 || healthManager.healthData.IsDead()) return;
        
        if (Input.GetMouseButton(0))
        {
            fireInput?.Invoke();
        }

        if (Input.GetKeyDown("r"))
        {
            reloadInput?.Invoke();
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            aimInput?.Invoke();
        }

        if (!weaponManager.currentWeapon.isAiming && !weaponManager.currentWeapon.isReloading)
        {
            if (Input.GetKeyDown("1"))
            {
                weaponManager.EquipWeapon(0); // M16A1
            
            }
        
            if (Input.GetKeyDown("2"))
            {
                weaponManager.EquipWeapon(1); // Barrett
            }
        }
        
    }
}
