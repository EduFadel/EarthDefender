using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public float lookSpeed = 2f;
    public float lookXLimit = 45f;
    private float rotationX = 0f;

    void Update()
    {
        if (Time.timeScale == 0) return;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
    }
}