using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class QuizNPCCode : MonoBehaviour
{
    [Header("Animaciones")]
    public string walkAnimation = "Mago_Walk";
    public string idleAnimation = "Mago_Idle";

    [Header("Movimiento del mago")]
    public float speed = 0.8f;
    public float distance = 2f;

    [Header("UI Dialogo")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("UI Interaccion")]
    public GameObject interactPanel;
    public TMP_Text interactText;

    [Header("Configuracion")]
    public string nextSceneName = "Test2";
    public int questionsPerQuiz = 5;
    public int requiredCorrectAnswers = 4;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector3 startPosition;
    private int direction = 1;

    private bool playerNear = false;
    private bool quizOpen = false;
    private bool quizFinished = false;
    private bool quizPassed = false;

    private int currentQuestion = 0;
    private int correctAnswers = 0;
    private string currentAnimation = "";

    private List<QuestionData> allQuestions = new List<QuestionData>();
    private List<QuestionData> selectedQuestions = new List<QuestionData>();

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = transform.position;

        CreateQuestions();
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
        if (playerNear)
        {
            StopWizard();

            if (!quizOpen && !quizFinished)
            {
                if (!GuideAnimationCode.dialogueInUse && interactPanel != null)
                    interactPanel.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                    StartQuiz();
            }
            else if (quizOpen)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1))
                    AnswerQuestion(1);

                if (Input.GetKeyDown(KeyCode.Alpha2))
                    AnswerQuestion(2);

                if (Input.GetKeyDown(KeyCode.Alpha3))
                    AnswerQuestion(3);
            }
            else if (quizFinished)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (quizPassed)
                        LoadNextLevel();
                    else
                        RestartQuiz();
                }
            }
        }
        else
        {
            WalkWizard();
        }
    }

    void WalkWizard()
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

    void StopWizard()
    {
        PlayAnimation(idleAnimation);
    }

    void StartQuiz()
    {
        quizOpen = true;
        quizFinished = false;
        quizPassed = false;

        currentQuestion = 0;
        correctAnswers = 0;

        SelectRandomQuestions();

        PlayerController.canMove = false;
        GuideAnimationCode.dialogueInUse = true;

        if (interactPanel != null)
            interactPanel.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowQuestion();
    }

    void SelectRandomQuestions()
    {
        selectedQuestions.Clear();

        List<QuestionData> temporaryList = new List<QuestionData>(allQuestions);

        int amount = Mathf.Min(questionsPerQuiz, temporaryList.Count);

        for (int i = 0; i < amount; i++)
        {
            int randomIndex = Random.Range(0, temporaryList.Count);
            selectedQuestions.Add(temporaryList[randomIndex]);
            temporaryList.RemoveAt(randomIndex);
        }
    }

    void ShowQuestion()
    {
        if (dialogueText == null)
            return;

        QuestionData question = selectedQuestions[currentQuestion];

        dialogueText.text =
            "Pregunta " + (currentQuestion + 1) + "/" + selectedQuestions.Count +
            "\n" + question.questionText +
            "\n\n1 " + question.option1 +
            "   2 " + question.option2 +
            "   3 " + question.option3;
    }

    void AnswerQuestion(int selectedOption)
    {
        if (selectedQuestions.Count == 0)
            return;

        if (selectedOption == selectedQuestions[currentQuestion].correctOption)
            correctAnswers++;

        currentQuestion++;

        if (currentQuestion >= selectedQuestions.Count)
            FinishQuiz();
        else
            ShowQuestion();
    }

    void FinishQuiz()
    {
        quizOpen = false;
        quizFinished = true;

        if (correctAnswers >= requiredCorrectAnswers)
        {
            quizPassed = true;

            dialogueText.text =
                "¡Excelente!\n\n" +
                "Correctas: " + correctAnswers + "/" + selectedQuestions.Count +
                "\n\nE para pasar de nivel.";
        }
        else
        {
            quizPassed = false;

            dialogueText.text =
                "Debes repasar.\n\n" +
                "Correctas: " + correctAnswers + "/" + selectedQuestions.Count +
                "\n\nE para intentar otra vez.";
        }
    }

    void RestartQuiz()
    {
        StartQuiz();
    }

    void LoadNextLevel()
    {
        PlayerController.canMove = true;
        GuideAnimationCode.dialogueInUse = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        SceneManager.LoadScene(nextSceneName);
    }

    void CreateQuestions()
    {
        allQuestions.Clear();

        allQuestions.Add(new QuestionData("CONEJO\n¿Qué come?", "Carne", "Hierbas", "Peces", 2));
        allQuestions.Add(new QuestionData("CONEJO\n¿Dónde vive?", "Madriguera", "Océano", "Nubes", 1));
        allQuestions.Add(new QuestionData("CONEJO\n¿Qué es?", "Herbívoro", "Carnívoro", "Insectívoro", 1));
        allQuestions.Add(new QuestionData("CONEJO\n¿Qué crece siempre?", "Dientes", "Alas", "Cuernos", 1));

        allQuestions.Add(new QuestionData("JIRAFA\n¿Dónde vive?", "Sabana", "Océano", "Hielo", 1));
        allQuestions.Add(new QuestionData("JIRAFA\n¿Qué come?", "Hojas", "Peces", "Carne", 1));
        allQuestions.Add(new QuestionData("JIRAFA\n¿Qué tiene largo?", "Cuello", "Cola", "Pico", 1));
        allQuestions.Add(new QuestionData("JIRAFA\nCome hojas de...", "Acacia", "Pino", "Cactus", 1));

        allQuestions.Add(new QuestionData("HIPOPÓTAMO\n¿Dónde vive?", "Ríos", "Desierto", "Cielo", 1));
        allQuestions.Add(new QuestionData("HIPOPÓTAMO\n¿Qué come?", "Pasto", "Carne", "Peces", 1));
        allQuestions.Add(new QuestionData("HIPOPÓTAMO\n¿Qué es?", "Herbívoro", "Carnívoro", "Insectívoro", 1));
        allQuestions.Add(new QuestionData("HIPOPÓTAMO\nPuede...", "Correr rápido", "Volar", "Trepar", 1));

        allQuestions.Add(new QuestionData("ANIMALES\nHerbívoro significa:", "Come plantas", "Come carne", "Come rocas", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nHábitat es:", "Donde vive", "Su color", "Su tamaño", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nCuello largo:", "Jirafa", "Conejo", "Hipopótamo", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nVive cerca del agua:", "Hipopótamo", "Jirafa", "Conejo", 1));

        allQuestions.Add(new QuestionData("ANIMALES\nVive en madrigueras:", "Conejo", "Jirafa", "Hipopótamo", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nCome acacias:", "Jirafa", "Conejo", "Hipopótamo", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nCome pasto:", "Hipopótamo", "Jirafa", "León", 1));
        allQuestions.Add(new QuestionData("ANIMALES\nCome hierbas:", "Conejo", "Tiburón", "Águila", 1));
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
            quizOpen = false;
            quizFinished = false;
            quizPassed = false;

            PlayerController.canMove = true;
            GuideAnimationCode.dialogueInUse = false;

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            if (interactPanel != null)
                interactPanel.SetActive(false);
        }
    }
}

public class QuestionData
{
    public string questionText;
    public string option1;
    public string option2;
    public string option3;
    public int correctOption;

    public QuestionData(string questionText, string option1, string option2, string option3, int correctOption)
    {
        this.questionText = questionText;
        this.option1 = option1;
        this.option2 = option2;
        this.option3 = option3;
        this.correctOption = correctOption;
    }
}