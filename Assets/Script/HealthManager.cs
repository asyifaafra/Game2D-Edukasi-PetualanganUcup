using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthManager : MonoBehaviour
{
    public TMP_Text healthText;

    public GameObject gameOverText;

    public QuestionManager questionManager;

    bool isRestarting = false;

    void Start()
    {
        UpdateHealthUI();

        if (gameOverText != null)
        {
            gameOverText.SetActive(false);
        }
    }

    public void TakeDamage()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        GameData.instance.health--;

        UpdateHealthUI();

        questionManager.ShowSadAfra();

        if (GameData.instance.health > 0)
        {
            Invoke(nameof(RestartScene), 2f);
        }
        else
        {
            if (gameOverText != null)
            {
                gameOverText.SetActive(true);
            }

            Invoke(nameof(ResetGame), 3f);
        }
    }

    void UpdateHealthUI()
    {
        healthText.text =
            "Health : " + GameData.instance.health;
    }

    void RestartScene()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void ResetGame()
    {
        GameData.instance.health = 3;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}