using UnityEngine;
using TMPro;

public class ScorePopup : MonoBehaviour
{
    public TMP_Text popupText;

    public void ShowPopup(int score)
    {
        popupText.text = "+" + score + " SCORE";

        gameObject.SetActive(true);

        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.Play("ScorePopup", 0, 0f);
        }

        CancelInvoke();

        Invoke(nameof(HidePopup), 1.5f);
    }

    void HidePopup()
    {
        gameObject.SetActive(false);
    }
}