using UnityEngine;
using UnityEngine.UI; // ต้องมีตัวนี้เพื่อจัดการ Image
using System.Collections.Generic;

public class HealthDisplay : MonoBehaviour
{
    public GameObject heartPrefab;
    public PlayerHealth playerHealth;
    private List<Image> heartImages = new List<Image>();

    void Start()
    {
        // สร้างหัวใจรอไว้เท่ากับเลือดสูงสุดตอนเริ่มเกม
        for (int i = 0; i < playerHealth.maxHealth; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, transform);
            newHeart.transform.localScale = Vector3.one;
            heartImages.Add(newHeart.GetComponent<Image>());
        }
        RefreshHealth();
    }

    public void RefreshHealth()
    {
        if (playerHealth == null) return;

        for (int i = 0; i < heartImages.Count; i++)
        {
            if (i < playerHealth.GetCurrentHealth())
            {
                // เลือดที่เหลืออยู่ = สีปกติ (ขาว/แดง)
                heartImages[i].color = Color.white;
            }
            else
            {
                // เลือดที่เสียไป = สีดำจางๆ หรือโปร่งใส
                heartImages[i].color = new Color(0, 0, 0, 1f);
            }
        }
    }
}