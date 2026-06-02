using UnityEngine;
using TMPro;

public class GuideAnimationCode : MonoBehaviour
{
    public static bool dialogueInUse = false;

    [Header("Animaciones")]
    public string walkAnimation = "Guia_Walk";
    public string idleAnimation = "Guia_Idle";

    [Header("Movimiento del guia")]
    public float speed = 1f;
    public float distance = 5f;

    [Header("UI Dialogo")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("UI Interaccion")]
    public GameObject interactPanel;
    public TMP_Text interactText;

    [Header("Textos del guia")]
    [TextArea(2, 5)]
    public string[] messages;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;
    private int direction = 1;

    private bool playerNear = false;
    private bool dialogueOpen = false;
    private bool interactionFinished = false;
    private int currentMessage = 0;
    private string currentAnimation = "";

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;

        PlayAnimation(walkAnimation);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (interactPanel != null)
            interactPanel.SetActive(false);

        if (interactText != null)
            interactText.text = "Presiona E";
    }

    void Update()
    {
        if (playerNear && !interactionFinished)
        {
            StopGuide();

            if (!dialogueOpen)
            {
                if (!dialogueInUse && interactPanel != null)
                    interactPanel.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                    OpenDialogue();
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.RightArrow))
                    NextMessage();

                if (Input.GetKeyDown(KeyCode.LeftArrow))
                    PreviousMessage();

                if (Input.GetKeyDown(KeyCode.E) && currentMessage == messages.Length - 1)
                    CloseDialogueAndContinue();
            }
        }
        else
        {
            WalkGuide();
        }
    }

    void WalkGuide()
    {
        PlayAnimation(walkAnimation);

        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        if (transform.position.x >= startPosition.x + distance)
            direction = -1;
        else if (transform.position.x <= startPosition.x - distance)
            direction = 1;

        if (spriteRenderer != null)
            spriteRenderer.flipX = direction < 0;
    }

    void StopGuide()
    {
        PlayAnimation(idleAnimation);
    }

    void OpenDialogue()
    {
        dialogueInUse = true;
        dialogueOpen = true;
        currentMessage = 0;
        PlayerController.canMove = false;

        if (interactPanel != null)
            interactPanel.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowMessage();
    }

    void NextMessage()
    {
        if (messages == null || messages.Length == 0)
            return;

        if (currentMessage < messages.Length - 1)
        {
            currentMessage++;
            ShowMessage();
        }
    }

    void PreviousMessage()
    {
        if (messages == null || messages.Length == 0)
            return;

        if (currentMessage > 0)
        {
            currentMessage--;
            ShowMessage();
        }
    }

    void ShowMessage()
    {
        if (dialogueText == null)
            return;

        if (messages == null || messages.Length == 0)
        {
            dialogueText.text = "No hay mensajes configurados.";
            return;
        }

        if (currentMessage == messages.Length - 1)
            dialogueText.text = messages[currentMessage] + "\n\n← Volver     E: Jugar";
        else if (currentMessage == 0)
            dialogueText.text = messages[currentMessage] + "\n\n→ Siguiente";
        else
            dialogueText.text = messages[currentMessage] + "\n\n← Volver     → Siguiente";
    }

    void CloseDialogueAndContinue()
    {
        dialogueOpen = false;
        interactionFinished = true;
        dialogueInUse = false;
        PlayerController.canMove = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (interactPanel != null)
            interactPanel.SetActive(false);
    }

    void PlayAnimation(string animationName)
    {
        if (animator == null)
            return;

        if (currentAnimation == animationName)
            return;

        animator.Play(animationName);
        currentAnimation = animationName;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNear = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            dialogueOpen = false;
            interactionFinished = false;

            dialogueInUse = false;
            PlayerController.canMove = true;

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            if (interactPanel != null)
                interactPanel.SetActive(false);
        }
    }
}