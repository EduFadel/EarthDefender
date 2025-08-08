using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject deathMenu;
    public AudioSource backgroundMusic;
    public Toggle toggleMusic;

    private void Awake()
    {
        Time.timeScale = 1;
        if (toggleMusic != null)
        {
            toggleMusic.onValueChanged.AddListener(delegate { MuteMusic(toggleMusic); });
            pauseMenu.SetActive(false);
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseGame();
        }
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void PauseGame()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            if (Time.timeScale != 0)
            {
                Time.timeScale = 0;
                pauseMenu.SetActive(true);
                // Ativa o cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Time.timeScale = 1;
                pauseMenu.SetActive(false);
                // Esconde o cursor
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    public void MuteMusic(Toggle toggleTemp)
    {
        if (toggleTemp.isOn)
        {
            backgroundMusic.volume = 0;
        }
        else
        {
            backgroundMusic.volume = 1;
        }
    }
    
    public void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void DeathScreen()
    {
        deathMenu.SetActive(true);
    }
}