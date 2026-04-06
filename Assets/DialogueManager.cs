using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text dialogueText;
    public GameObject dialoguePanel;
    public float typingSpeed = 0.05f;

    private Queue<string> sentences;
    private bool isTyping = false;
    private string currentSentence;
    public static bool isTalking = false;

    void Awake()
    {
        sentences = new Queue<string>();
        dialoguePanel.SetActive(false); // ปิดหน้าต่างพูดไว้ก่อน

        // หา Object ที่ชื่อ fadePanel แล้วสั่งเล่น Animation
        GameObject fadeObj = GameObject.Find("fadePanel"); // เปลี่ยนชื่อให้ตรงกับใน Hierarchy
        if (fadeObj != null)
        {
            Animator fadeAnim = fadeObj.GetComponent<Animator>();
            if (fadeAnim != null)
            {
                // สั่งให้เล่น Animation สว่างขึ้น
                // อย่าลืมตั้งค่า Animator ของ fadePanel ให้ Update Mode เป็น "Unscaled Time"
                fadeAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
                fadeAnim.Play("SceneFadeIn");
            }
        }
    }

    public void StartDialogue(string[] lines)
    {
        isTalking = true;
        dialoguePanel.SetActive(true); // เปิดเฉพาะตอนเริ่มคุย
        Time.timeScale = 0f; // หยุดเวลาเกม

        sentences.Clear();
        foreach (string line in lines)
        {
            sentences.Enqueue(line);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }

        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentSentence = sentences.Dequeue();
        StartCoroutine(TypeSentence(currentSentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        isTyping = true;
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;

            // --- แก้ไขตรงนี้ ---
            // ต้องใช้ WaitForSecondsRealtime เพราะเราตั้ง Time.timeScale = 0
            // ถ้าใช้ WaitForSeconds เฉยๆ ตัวหนังสือจะไม่วิ่งครับ
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        isTalking = false;
        Time.timeScale = 1f; // กลับมาเดินเวลาปกติ

        dialoguePanel.SetActive(false); // ปิดหน้าต่างคุย
        dialogueText.text = "";

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = true;
        }
    }
}