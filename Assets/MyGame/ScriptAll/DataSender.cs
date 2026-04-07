using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class DataSender : MonoBehaviour
{
    string url = "https://godfall-server.vercel.app/api/score";

    public void SendCurrentTime(string playerName, float time)
    {
        StartCoroutine(PostData(playerName, time));
    }

    IEnumerator PostData(string name, float time)
    {
        WWWForm form = new WWWForm();
        form.AddField("player_name", name);
        form.AddField("elapsed_time", time.ToString("F2")); 

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("Error: " + www.error);
            }
            else
            {
                Debug.Log("Time Sent Successfully!");
            }
        }
    }
}