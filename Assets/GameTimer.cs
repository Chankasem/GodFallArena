using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public static GameTimer instance;

    public float elapsedTime = 0f;
    private bool isTimerRunning = false;
    private string lastSceneName;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isTimerRunning)
        {
            elapsedTime += Time.unscaledDeltaTime;
        }
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
        Debug.Log("Timer Start: " + isTimerRunning);
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        float fraction = (elapsedTime * 100) % 100;
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, fraction);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (lastSceneName == "MainMenu" && scene.name != "MainMenu")
        {
            ResetAndStartTimer();
        }
        else if (scene.name != "MenuScene")
        {
            ResumeTimer();
        }

        lastSceneName = scene.name; 
    }

    public void ResumeTimer()
    {
        isTimerRunning = true;
    }

    public void ResetAndStartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
        Debug.Log("Timer Reset and Started");
    }
}