using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class KeyBindManager : MonoBehaviour
{
    private static KeyBindManager _instance;
    public static Dictionary<string, KeyCode> Keys = new Dictionary<string, KeyCode>();

    [System.Serializable]
    public struct KeyUI
    {
        public string actionName;
        public TMP_Text keyText;
        public Button bindButton; // เพิ่มช่องสำหรับใส่ปุ่มกด (ถ้ามี)
    }

    public KeyUI[] keyConfigs;
    private string currentWaitingAction = null;

    void Awake()
    {
        // 1. Singleton: เก็บตัวแรกที่สร้างไว้ ลบตัวที่สร้างใหม่ทิ้ง
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllKeys();
        }
        else
        {
            // 2. ก่อนลบตัวใหม่: "โอนถ่าย" ข้อมูล UI จากหน้าเมนูใหม่ไปให้ตัวเก่าที่รันข้ามฉากมา
            _instance.keyConfigs = this.keyConfigs;
            _instance.UpdateAllUI();

            // 3. สำคัญมาก: ต้องแก้ Link ของปุ่มกด (OnClick) ใน Inspector ใหม่ด้วยถ้าคุณใช้ Button
            _instance.RebindButtonEvents();

            Destroy(gameObject);
            return;
        }
    }

    // ฟังก์ชันช่วยเชื่อมต่อ Event ของปุ่มใหม่เมื่อโหลด Scene
    void RebindButtonEvents()
    {
        foreach (var config in keyConfigs)
        {
            if (config.bindButton != null)
            {
                config.bindButton.onClick.RemoveAllListeners();
                string action = config.actionName;
                config.bindButton.onClick.AddListener(() => StartWaitingForKey(action));
            }
        }
    }

    public void UpdateAllUI()
    {
        foreach (var config in keyConfigs)
        {
            if (Keys.ContainsKey(config.actionName) && config.keyText != null)
                config.keyText.text = Keys[config.actionName].ToString();
        }
    }

    // --- ส่วนที่เหลือ (StartWaitingForKey, BindNewKey, OnGUI) เหมือนเดิม ---
    public void StartWaitingForKey(string actionName)
    {
        currentWaitingAction = actionName;
        UpdateUI(actionName, "...");
    }

    void OnGUI()
    {
        if (currentWaitingAction != null)
        {
            Event e = Event.current;
            if (e.isKey && e.keyCode != KeyCode.None) BindNewKey(e.keyCode);
            else if (e.isMouse) BindNewKey((KeyCode)((int)KeyCode.Mouse0 + e.button));
        }
    }

    void BindNewKey(KeyCode newKey)
    {
        Keys[currentWaitingAction] = newKey;
        PlayerPrefs.SetString(currentWaitingAction, newKey.ToString());
        UpdateUI(currentWaitingAction, newKey.ToString());
        currentWaitingAction = null;
    }

    void UpdateUI(string action, string text)
    {
        foreach (var config in keyConfigs)
        {
            if (config.actionName == action && config.keyText != null) config.keyText.text = text;
        }
    }

    void LoadAllKeys()
    {
        InitKey("Jump", KeyCode.Space);
        InitKey("Attack", KeyCode.K);
        InitKey("Roll", KeyCode.Q);
        InitKey("Crouch", KeyCode.C);
        InitKey("Sprint", KeyCode.LeftShift);
    }

    void InitKey(string action, KeyCode defaultKey)
    {
        string savedKeyStr = PlayerPrefs.GetString(action, defaultKey.ToString());
        KeyCode savedKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), savedKeyStr);
        if (!Keys.ContainsKey(action)) Keys.Add(action, savedKey);
    }
}