using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System;
using System.Text; // สำหรับ Encoding

public class ScoreSubmitter : MonoBehaviour
{
    [Header("Settings")]
    public string vercelUrl = "https://godfall-server.vercel.app/api/score";

    // รหัสลับต้องตรงกับใน server.js และหน้าเว็บ
    private string SECRET_KEY = "KuyKuMaiBok";

    private string GetPlayerGuid()
    {
        if (!PlayerPrefs.HasKey("PlayerInternalID"))
        {
            string newGuid = Guid.NewGuid().ToString();
            PlayerPrefs.SetString("PlayerInternalID", newGuid);
            PlayerPrefs.Save();
        }
        return PlayerPrefs.GetString("PlayerInternalID");
    }

    public void SendData(string playerName, float time)
    {
        StartCoroutine(PostScoreRoutine(playerName, time));
    }

    IEnumerator PostScoreRoutine(string name, float time)
    {
        // 1. สร้าง Object ข้อมูลให้ตรงกับ Schema ใน Server
        ScoreData data = new ScoreData();
        data.player_id = GetPlayerGuid();
        data.player_name = name;
        data.elapsed_time = time;

        // 2. แปลงเป็น JSON String
        string json = JsonUtility.ToJson(data);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        // 3. เตรียมคำขอ (UnityWebRequest)
        using (UnityWebRequest www = new UnityWebRequest(vercelUrl, "POST"))
        {
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();

            // 4. ใส่ Headers (สำคัญมาก!)
            www.SetRequestHeader("Content-Type", "application/json");
            www.SetRequestHeader("x-api-key", SECRET_KEY); // ส่งกุญแจลับไปยืนยันตัวตน

            www.timeout = 10;

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("❌ ส่งข้อมูลไม่สำเร็จ: " + www.error);
            }
            else
            {
                Debug.Log("✅ ส่งคะแนนสำเร็จ! ตอบกลับ: " + www.downloadHandler.text);
            }
        }
    }

    // Class สำหรับช่วยแปลงเป็น JSON
    [Serializable]
    public class ScoreData
    {
        public string player_id;
        public string player_name;
        public float elapsed_time;
    }
}