using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Interactable : MonoBehaviour
{
    public string promptMessage;

    public void BaseInteract()
    {
        Interact();
    }
    
    public virtual void Interact()
    {
        
    }
}
