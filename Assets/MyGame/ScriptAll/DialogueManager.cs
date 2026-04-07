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
        dialoguePanel.SetActive(false); 

        GameObject fadeObj = GameObject.Find("fadePanel"); 
        if (fadeObj != null)
        {
            Animator fadeAnim = fadeObj.GetComponent<Animator>();
            if (fadeAnim != null)
            {
                fadeAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
                fadeAnim.Play("SceneFadeIn");
            }
        }
    }

    public void StartDialogue(string[] lines)
    {
        isTalking = true;
        dialoguePanel.SetActive(true); 
        Time.timeScale = 0f; 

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

            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        isTyping = false;
    }

    void EndDialogue()
    {
        isTalking = false;
        Time.timeScale = 1f; 

        dialoguePanel.SetActive(false);
        dialogueText.text = "";

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = true;
        }
    }
}