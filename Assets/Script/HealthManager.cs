using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HealthManager : MonoBehaviour
{
    [Header("Health UI")]
    public Image heart1;
    public Image heart2;
    public Image heart3;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    [Header("Question Manager")]
    public QuestionManager questionManager;

    bool isRestarting = false;

    void Start()
    {
        UpdateHealthUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void TakeDamage()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        // Kurangi health
        GameData.instance.health--;

        // Update tampilan hati
        UpdateHealthUI();

        // Jika masih punya health
        if (GameData.instance.health > 0)
        {
            if (questionManager != null)
            {
                questionManager.ShowSadAfra();
            }

            Invoke(nameof(RestartScene), 2f);
        }
        // Jika health habis
        else
        {
            if (questionManager != null)
            {
                // Ubah Afra jadi sedih tanpa dialog
                questionManager.ShowSadFaceOnly();

                // Tutup dialog
                if (questionManager.dialoguePanel != null)
                {
                    questionManager.dialoguePanel.SetActive(false);
                }

                // Tutup panel soal
                if (questionManager.choicePanel != null)
                {
                    questionManager.choicePanel.SetActive(false);
                }
            }

            // Tampilkan Game Over
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Invoke(nameof(ResetGame), 3f);
        }
    }

    void UpdateHealthUI()
    {
        // Tampilkan semua hati dulu
        heart1.gameObject.SetActive(true);
        heart2.gameObject.SetActive(true);
        heart3.gameObject.SetActive(true);

        // Hilangkan dari kanan ke kiri
        if (GameData.instance.health <= 2)
        {
            heart3.gameObject.SetActive(false);
        }

        if (GameData.instance.health <= 1)
        {
            heart2.gameObject.SetActive(false);
        }

        if (GameData.instance.health <= 0)
        {
            heart1.gameObject.SetActive(false);
        }
    }

    void RestartScene()
    {
        isRestarting = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void ResetGame()
    {
        GameData.instance.health = 3;
        GameData.instance.score = 0;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}