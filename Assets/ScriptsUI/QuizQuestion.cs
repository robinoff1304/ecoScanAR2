using UnityEngine;

[System.Serializable]
public class QuizQuestion
{
    public string animalName;

    [TextArea]
    public string question;

    public string[] answers;

    public int correctAnswerIndex;

    [TextArea]
    public string informationText;
}