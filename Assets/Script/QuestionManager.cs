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

    int happyStep = 0;

    bool canContinueHappyDialogue = false;

    void Start()
    {
        choicePanel.SetActive(false);
    }

    void Update()
    {
        // lanjut dialog happy pakai tombol E
        if (isHappyDialogue &&
            canContinueHappyDialogue &&
            Input.GetKeyDown(KeyCode.E))
        {
            happyStep++;

            if (happyStep > 2)
            {
                isHappyDialogue = false;

                dialoguePanel.SetActive(false);
            }
            else
            {
                ShowHappyDialogue();
            }
        }
    }

    // TAMPILKAN SOAL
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

    // JAWABAN BENAR
    public void CorrectAnswer()
    {
        // matikan NPC
        npcScript.disableInteraction = true;

        // tutup soal
        choicePanel.SetActive(false);

        // tampilkan panel dialog
        dialoguePanel.SetActive(true);

        // aktifkan dialog happy
        isHappyDialogue = true;

        canContinueHappyDialogue = true;

        // mulai dari dialog pertama
        happyStep = 0;

        // tampilkan dialog
        ShowHappyDialogue();
    }

    // DIALOG HAPPY
    void ShowHappyDialogue()
    {
        // dialog 1
        if (happyStep == 0)
        {
            nameText.text = "Afra";

            dialoguePortrait.sprite = afraHappyFace;

            afraRenderer.sprite = afraHappyBody;

            dialogueText.text =
                "Yeay! Jawaban kamu benar, terima kasih Ucup!";
        }

        // dialog 2
        else if (happyStep == 1)
        {
            nameText.text = "Ucup";

            dialoguePortrait.sprite = ucupFace;

            dialogueText.text =
                "Sama-sama Afra, senang bisa membantu!";
        }

        // dialog 3
        else if (happyStep == 2)
        {
            nameText.text = "Ucup";

            dialoguePortrait.sprite = ucupFace;

            dialogueText.text =
                "Aku lanjut jalan pulang dulu ya!";
        }
    }

    // JAWABAN SALAH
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

    // DIALOG SEDIH
    public void ShowSadAfra()
    {
        dialoguePanel.SetActive(true);

        nameText.text = "Afra";

        dialoguePortrait.sprite = afraSadFace;

        afraRenderer.sprite = afraSadBody;

        dialogueText.text =
            "Yahh... jawaban kamu salah...";
    }
}