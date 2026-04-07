using UnityEngine;

public class IntoTrigger : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject interactIconCanvas; 

    [Header("Dialogue Settings")]
    public string[] storyLines;
    public bool destroyAfterUse = true; 

    private bool isPlayerNearby = false;
    private bool hasTriggered = false;

    void Awake()
    {
        if (interactIconCanvas != null)
        {
            interactIconCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (DialogueManager.isTalking) return;

        if (isPlayerNearby && !hasTriggered && Input.GetKeyDown(KeyCode.E))
        {
            TriggerDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            isPlayerNearby = true;

            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;

            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(false);
            }
        }
    }

    public void TriggerDialogue()
    {
        DialogueManager manager = FindObjectOfType<DialogueManager>();
        if (manager != null)
        {
            hasTriggered = true; 

            if (interactIconCanvas != null)
            {
                interactIconCanvas.SetActive(false);
            }

 
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.enabled = false;

                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.velocity = Vector2.zero;

                Animator anim = player.GetComponent<Animator>();
                if (anim != null) anim.SetFloat("Speed", 0);
            }

            manager.StartDialogue(storyLines);

            if (destroyAfterUse)
            {
                GetComponent<Collider2D>().enabled = false;
                this.enabled = false;

            }
        }
    }
}