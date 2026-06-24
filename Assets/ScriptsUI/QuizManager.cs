using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;
    public GameObject menuCanvas;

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

    private int score = 0;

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
        foreach (QuizQuestion question in questions)
        {
            if (question.animalName == animalName)
            {
                currentQuestion = question;
                break;
            }
        }

        if (currentQuestion == null)
            return;

        quizPanel.SetActive(true);
        resultPanel.SetActive(false);

        questionText.text = currentQuestion.question;

        answer1Text.text = currentQuestion.answers[0];
        answer2Text.text = currentQuestion.answers[1];
        answer3Text.text = currentQuestion.answers[2];
    }

    public void SelectAnswer(int answerIndex)
    {
        quizPanel.SetActive(false);
        resultPanel.SetActive(true);

        if (answerIndex == currentQuestion.correctAnswerIndex)
        {
            resultText.text = "✅ Richtig!";
            score++;
            UpdateScore();
        }
        else
        {
            resultText.text = "❌ Falsch!";
        }

        infoText.text = currentQuestion.informationText;
    }

    void UpdateScore()
    {
        scoreText.text = "Punkte: " + score;
    }

    public void ContinueGame()
    {
        resultPanel.SetActive(false);
        quizPanel.SetActive(false);
        menuCanvas.SetActive(true);
       

    }
}