using UnityEngine;
using UnityEngine.UI; 
using System.Collections.Generic;

public class HealthDisplay : MonoBehaviour
{
    public GameObject heartPrefab;
    public PlayerHealth playerHealth;
    private List<Image> heartImages = new List<Image>();

    void Start()
    {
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
                heartImages[i].color = Color.white;
            }
            else
            {

                heartImages[i].color = new Color(0, 0, 0, 1f);
            }
        }
    }
}