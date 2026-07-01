using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;
    public GameObject menuCanvas;

    [SerializeField]
    private ARTapToPlaceObjectNew arPlacement;

    [Header("UI")]
    public GameObject quizPanel;
    public GameObject resultPanel;

    public TMP_Text questionText;

    public TMP_Text answer1Text;
    public TMP_Text answer2Text;
    public TMP_Text answer3Text;

    public TMP_Text resultText;
    public TMP_Text infoText;

    public TMP_Text scoreText;

    [Header("Fragen")]
    public QuizQuestion[] questions;

    private QuizQuestion currentQuestion;

    // Alle Fragen des aktuell ausgewählten Tieres
    private List<QuizQuestion> currentQuestions = new List<QuizQuestion>();

    // Aktuelle Frage
    private int currentQuestionIndex = 0;

    // Anzahl Fragen pro Runde
    private const int questionsPerRound = 5;

    private int score = 0;

    public Button nextQuestionButton;
    public Button continueButton;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(false);

        UpdateScore();
    }

    public void ShowQuestion(string animalName)
    {
        currentQuestions = questions
            .Where(q => q.animalName == animalName)
            .OrderBy(q => Random.value)
            .Take(questionsPerRound)
            .ToList();

        currentQuestionIndex = 0;

        ShowCurrentQuestion();
    }

    public void SelectAnswer(int answerIndex)
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(true);

        if (answerIndex == currentQuestion.correctAnswerIndex)
        {
            resultText.text = "Richtig!";
            score++;
            UpdateScore();
        }
        else
        {
            resultText.text = "Falsch!";
        }

        infoText.text = currentQuestion.informationText;

        if (currentQuestionIndex < currentQuestions.Count - 1)
        {
            nextQuestionButton.gameObject.SetActive(true);
            continueButton.gameObject.SetActive(false);
        }
        else
        {
            nextQuestionButton.gameObject.SetActive(false);
            continueButton.gameObject.SetActive(true);
        }

    }

    private void ShowCurrentQuestion()
    {
        currentQuestion = currentQuestions[currentQuestionIndex];

        quizPanel.SetActive(true);
        resultPanel.SetActive(false);

        questionText.text = currentQuestion.question;

        answer1Text.text = currentQuestion.answers[0];
        answer2Text.text = currentQuestion.answers[1];
        answer3Text.text = currentQuestion.answers[2];
    }

    void UpdateScore()
    {
        scoreText.text = "Punkte: " + score;
    }

    public void NextQuestion()
    {
        currentQuestionIndex++;

        ShowCurrentQuestion();
    }

    public void ContinueGame()
    {
        resultPanel.SetActive(false);
        quizPanel.SetActive(false);
        menuCanvas.SetActive(true);

        arPlacement.ResetPlacement();
        currentQuestions.Clear();
        currentQuestionIndex = 0;


    }


}