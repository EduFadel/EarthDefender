using System;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Camera camera;
    public float interactDistance = 3f;
    public LayerMask mask;

    public PlayerUI playerUI;
    
    void Update()
    {
        playerUI.UpdateText(String.Empty);
        Ray ray = new Ray(camera.transform.position, camera.transform.forward);
        Debug.DrawRay(ray.origin,ray.direction * interactDistance, Color.green);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, interactDistance, mask))
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();
                playerUI.UpdateText(interactable.promptMessage);
                if (Input.GetKeyDown("e"))
                {
                    interactable.BaseInteract();
                }
            }
        }
    }
}
