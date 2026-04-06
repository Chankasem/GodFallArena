using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneChanger : MonoBehaviour
{

    public void GoToGame()
    {
        SceneManager.LoadScene("Way1");
    }


    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Exited");
    }
}