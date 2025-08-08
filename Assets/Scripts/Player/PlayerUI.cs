using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public TextMeshProUGUI prompText;
    public TextMeshProUGUI aliensLeftText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI waveCounter;
    public TextMeshProUGUI selectedWeaponText;
    
    public Slider healthSlider;
    public TextMeshProUGUI healthAmount;
    public Slider armorSlider;
    public TextMeshProUGUI armorAmount;

    public PlayerHealthManager playerHealthManager;
    public PlayerWeaponManager weaponManager;
    public WavesController wavesController;

    private void Start()
    {
        float maxArmor = playerHealthManager.healthData.maxArmor;
        float maxHealth = playerHealthManager.healthData.maxHealth;
        healthAmount.text = maxHealth > 0 ? maxHealth.ToString() : string.Empty;
        armorAmount.text = maxArmor > 0 ? maxArmor.ToString() : string.Empty;
    }

    void Update()
    {
        if (weaponManager.currentWeapon != null)
        {
            int current = weaponManager.currentWeapon.weaponData.currentAmmo;
            int max = weaponManager.currentWeapon.weaponData.maxAmmo;
            ammoText.text = $"| {current} / {max}";
        }


        selectedWeaponText.text = weaponManager.currentWeapon.name;
        waveCounter.text = $"Onda: {wavesController.currentWave}";


        if (wavesController.currentWave == wavesController.aliensPerWave.Length && wavesController.aliensAlive == 0)
        {
            aliensLeftText.text = $"Você venceu a invasão!";
        }
        else if (wavesController.aliensAlive > 0)
        {
            aliensLeftText.text = $"Aliens restantes: {wavesController.aliensAlive}";
        }
        else if (wavesController.aliensAlive == 0)
        {
            aliensLeftText.text = $"Aliens chegando...";
        }
    }

    public void UpdateText(string promptMessage)
    {
        prompText.text = promptMessage;
    }

    public void UpdateHealthUI(float maxHealth, float currentHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
        healthAmount.text = currentHealth.ToString();
    }

    public void UpdateArmorUI(float maxArmor, float currentArmor)
    {
        armorSlider.maxValue = maxArmor;
        armorSlider.value = currentArmor;
        armorAmount.text = currentArmor.ToString();
    }
}