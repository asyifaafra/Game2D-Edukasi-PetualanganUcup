using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    public GameObject questionPanel;

    public void ShowQuestion()
    {
        questionPanel.SetActive(true);
    }

    public void HideQuestion()
    {
        questionPanel.SetActive(false);
    }

    public void CorrectAnswer()
    {
        Debug.Log("Jawaban Benar!");

        HideQuestion();
    }

    public void WrongAnswer()
    {
        Debug.Log("Jawaban Salah!");
    }
}