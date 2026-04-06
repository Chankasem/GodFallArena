using UnityEngine;
using TMPro;

public class TimerDisplay : MonoBehaviour
{
    private TMP_Text timeText;

    void Start()
    {
        timeText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (GameTimer.instance != null)
        {
            timeText.text = GameTimer.instance.GetFormattedTime();
        }
    }
}