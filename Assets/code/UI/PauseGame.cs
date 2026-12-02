using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGame : MainMenu
{
    [Header("UI Panels (Pop-ups)")]
    [SerializeField] private GameObject pausePanel;
    public bool isPaused = false;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        { Pause(); }
    }

    public void Pause()
    {
        isPaused = true;
         // Freezes time

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Restores normal time

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }


}