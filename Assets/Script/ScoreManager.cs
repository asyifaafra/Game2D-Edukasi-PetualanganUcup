using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        GameData.instance.score += amount;

        UpdateScoreUI();
    }

    public void UpdateScoreUI()
    {
        scoreText.text =
            "Score : " + GameData.instance.score;
    }
}