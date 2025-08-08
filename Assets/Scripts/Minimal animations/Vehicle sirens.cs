using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Policecarlights : MonoBehaviour
{
    public float waitTime = .5f;
    
    [Header("Lights")] 
    public GameObject Light1;
    public GameObject Light2;
    
    

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(Lights());
    }

    IEnumerator Lights()
    {
        yield return new WaitForSeconds(waitTime);
        
        Light1.SetActive(false);
        Light2.SetActive(true);

        yield return new WaitForSeconds(waitTime);
        
        Light1.SetActive(true);
        Light2.SetActive(false);
        
        StartCoroutine(Lights());
       
    }
}