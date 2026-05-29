using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestionManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject choicePanel;

    public TMP_Text questionText;
    public TMP_Text dialogueText;
    public TMP_Text nameText;

    public GameObject dialoguePanel;

    [Header("Score")]
    public ScoreManager scoreManager;
    public ScorePopup scorePopup;

    [Header("Buttons")]
    public Button buttonA;
    public Button buttonB;
    public Button buttonC;

    [Header("Dialogue Portrait")]
    public Image dialoguePortrait;

    [Header("Afra Renderer")]
    public SpriteRenderer afraRenderer;

    [Header("Happy Sprite")]
    public Sprite afraHappyFace;
    public Sprite afraHappyBody;

    [Header("Sad Sprite")]
    public Sprite afraSadFace;
    public Sprite afraSadBody;

    [Header("Ucup Portrait")]
    public Sprite ucupFace;

    [Header("NPC Script")]
    public NPC npcScript;

    bool isHappyDialogue = false;
    bool canContinueHappyDialogue = false;

    int happyStep = 0;

    void Start()
    {
        choicePanel.SetActive(false);
    }

    void Update()
    {
        if (isHappyDialogue &&
            canContinueHappyDialogue &&
            Input.GetKeyDown(KeyCode.E))
        {
            happyStep++;

            if (happyStep > 2)
            {
                isHappyDialogue = false;
                canContinueHappyDialogue = false;

                dialoguePanel.SetActive(false);
            }
            else
            {
                ShowHappyDialogue();
            }
        }
    }

    // =========================
    // TAMPILKAN SOAL
    // =========================
    public void ShowQuestion()
    {
        choicePanel.SetActive(true);

        questionText.text =
            "Dibawah ini, hewan manakah yang termasuk hewan pemakan rumput (herbivora)?";

        buttonA.GetComponentInChildren<TMP_Text>().text =
            "A. Kucing";

        buttonB.GetComponentInChildren<TMP_Text>().text =
            "B. Harimau";

        buttonC.GetComponentInChildren<TMP_Text>().text =
            "C. Kambing";

        buttonA.onClick.RemoveAllListeners();
        buttonB.onClick.RemoveAllListeners();
        buttonC.onClick.RemoveAllListeners();

        buttonA.onClick.AddListener(WrongAnswer);
        buttonB.onClick.AddListener(WrongAnswer);
        buttonC.onClick.AddListener(CorrectAnswer);
    }

    // =========================
    // JAWABAN BENAR
    // =========================
    public void CorrectAnswer()
    {
        if (npcScript != null)
        {
            npcScript.disableInteraction = true;
        }

        choicePanel.SetActive(false);

        if (scoreManager != null)
        {
            scoreManager.AddScore(10);
        }

        if (scorePopup != null)
        {
            scorePopup.ShowPopup(10);
        }

        dialoguePanel.SetActive(true);

        isHappyDialogue = true;
        canContinueHappyDialogue = true;

        happyStep = 0;

        ShowHappyDialogue();
    }

    // =========================
    // DIALOG HAPPY
    // =========================
    void ShowHappyDialogue()
    {
        if (happyStep == 0)
        {
            nameText.text = "Asyifa";

            dialoguePortrait.sprite = afraHappyFace;

            afraRenderer.sprite = afraHappyBody;

            dialogueText.text =
                "Yeay! Jawaban kamu benar, terima kasih Ucup!";
        }
        else if (happyStep == 1)
        {
            nameText.text = "Ucup";

            dialoguePortrait.sprite = ucupFace;

            dialogueText.text =
                "Sama-sama Asyifa, senang bisa membantu!";
        }
        else if (happyStep == 2)
        {
            nameText.text = "Ucup";

            dialoguePortrait.sprite = ucupFace;

            dialogueText.text =
                "Aku lanjut jalan pulang dulu ya!";
        }
    }

    // =========================
    // JAWABAN SALAH
    // =========================
    public void WrongAnswer()
    {
        choicePanel.SetActive(false);

        HealthManager health =
            FindObjectOfType<HealthManager>();

        if (health != null)
        {
            health.TakeDamage();
        }
    }

    // =========================
    // DIALOG SEDIH
    // =========================
    public void ShowSadAfra()
    {
        dialoguePanel.SetActive(true);

        nameText.text = "Asyifa";

        dialoguePortrait.sprite = afraSadFace;

        afraRenderer.sprite = afraSadBody;

        dialogueText.text =
            "Yahh... jawaban kamu salah...";
    }

    // =========================
    // CLOSE BUTTON
    // =========================
    public void CloseDialogue()
    {
        // Jika sedang dialog setelah jawaban benar
        if (isHappyDialogue)
        {
            isHappyDialogue = false;
            canContinueHappyDialogue = false;

            dialoguePanel.SetActive(false);

            return;
        }

        // Dialog biasa NPC
        dialoguePanel.SetActive(false);

        ShowQuestion();
    }

    // =========================
    // EKSPRESI SEDIH SAJA
    // =========================
    public void ShowSadFaceOnly()
    {
        afraRenderer.sprite = afraSadBody;
    }
}