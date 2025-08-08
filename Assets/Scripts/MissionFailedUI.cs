using UnityEngine;

public class MissionFailedUI : MonoBehaviour
{
    public GameObject restartButton;
    public GameObject quitButton;

    public void ShowButtons()
    {
        restartButton.SetActive(true);
        quitButton.SetActive(true);
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}