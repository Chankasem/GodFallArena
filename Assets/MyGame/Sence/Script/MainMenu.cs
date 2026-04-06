using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public string gameSceneName = "GameScene";
    public GameObject settingsPanel;
    public Slider volumeSlider;

    [Header("Timer Setup")]
    public GameObject timerPrefab; 

    public void StartGame()
    {
        GameTimer timerScript = null;

        if (GameTimer.instance == null)
        {
            if (timerPrefab != null)
            {
                GameObject go = Instantiate(timerPrefab);
                timerScript = go.GetComponent<GameTimer>();
            }
        }
        else
        {
            timerScript = GameTimer.instance;
        }

        if (timerScript != null)
        {
            timerScript.StartTimer();
            Debug.Log("Timer Started Successfully!");
        }
        else
        {
            Debug.LogError("ไม่พบสคริปต์ GameTimer ใน Prefab! กรุณาเช็คการลากใส่ช่อง Timer Prefab");
        }

        SceneManager.LoadScene(gameSceneName);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void OpenSettings() => settingsPanel.SetActive(true);
    public void CloseSettings() => settingsPanel.SetActive(false);
    public void QuitGame() => Application.Quit();
}