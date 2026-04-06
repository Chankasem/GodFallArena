using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class DataSender : MonoBehaviour
{
    // เปลี่ยนเป็น URL ของเว็บคุณ (เช่น https://yourdomain.com/update_score.php)
    string url = "https://yourdomain.com/api/update_time.php";

    public void SendCurrentTime(string playerName, float time)
    {
        StartCoroutine(PostData(playerName, time));
    }

    IEnumerator PostData(string name, float time)
    {
        WWWForm form = new WWWForm();
        form.AddField("player_name", name);
        form.AddField("elapsed_time", time.ToString("F2")); // ส่งเป็นทศนิยม 2 ตำแหน่ง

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