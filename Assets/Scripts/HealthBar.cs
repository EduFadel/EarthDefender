using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public Slider armorSlider;
    private Transform target;
    
    public void Setup(Transform target)
    {
        this.target = target;
    }

    public void UpdateHealth(float current, float max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;
    }
    
    public void UpdateArmor(float current, float max)
    {
        armorSlider.maxValue = max;
        armorSlider.value = current;
    }

    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward; 
    }
}