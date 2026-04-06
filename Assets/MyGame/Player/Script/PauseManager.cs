using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel; 
    public string restartSceneName; 
    public GameObject settingPanel;

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingPanel != null && settingPanel.activeSelf)
            {
                CloseSetting();
            }
            else if (pausePanel.activeSelf)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true); 
        Time.timeScale = 0f;        

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false); 
        Time.timeScale = 1f;         
    }


    public void Restart()
    {
        Time.timeScale = 1f;

        if (GameTimer.instance != null)
        {
            GameTimer.instance.ResetAndStartTimer();
        }
        if (!string.IsNullOrEmpty(restartSceneName))
        {
            SceneManager.LoadScene(restartSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void OpenSetting()
    {
        if (settingPanel != null && pausePanel != null)
        {
            settingPanel.SetActive(true); 
            pausePanel.SetActive(false);  
        }
    }

    public void CloseSetting()
    {
        if (settingPanel != null && pausePanel != null)
        {
            settingPanel.SetActive(false); 
            pausePanel.SetActive(true);  
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu"); 
    }
}