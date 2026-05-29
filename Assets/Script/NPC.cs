using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    [Header("Dialogue")]
    public NPCDialogue dialogueData;

    public GameObject dialoguePanel;

    public TMP_Text dialogueText;
    public TMP_Text nameText;

    public Image potraitImage;

    [Header("Interact UI")]
    public GameObject interactText;

    private int dialogueIndex;

    private bool isTyping;
    private bool isDialogueActive;

    // MATIKAN INTERAKSI NPC
    public bool disableInteraction = false;

    private bool playerInRange = false;

    public bool CanInteract()
    {
        return !isDialogueActive && !disableInteraction;
    }

    public void Interact()
    {
        // kalau NPC dimatikan
        if (disableInteraction)
            return;

        if (dialogueData == null)
            return;

        if (!isDialogueActive)
        {
            StartDialogue();
        }
        else
        {
            NextLine();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;

        dialogueIndex = 0;

        dialoguePanel.SetActive(true);

        // sembunyikan petunjuk E
        if (interactText != null)
        {
            interactText.SetActive(false);
        }

        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();

            dialogueText.SetText(
                dialogueData.dialogueLines[dialogueIndex]
            );

            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;

        nameText.SetText(
            dialogueData.speakerNames[dialogueIndex]
        );

        potraitImage.sprite =
            dialogueData.speakerPortraits[dialogueIndex];

        dialogueText.SetText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;

            yield return new WaitForSeconds(
                dialogueData.typingSpeed
            );
        }

        isTyping = false;
    }

    public void EndDialogue()
    {
        StopAllCoroutines();

        isDialogueActive = false;

        QuestionManager qm =
            FindObjectOfType<QuestionManager>();

        // kalau pertanyaan aktif jangan tutup panel
        if (qm != null && qm.choicePanel.activeSelf)
        {
            return;
        }

        dialogueText.SetText("");

        dialoguePanel.SetActive(false);

        // munculkan soal setelah dialog selesai
        if (qm != null)
        {
            qm.ShowQuestion();
        }
    }

    // =========================
    // DETEKSI PLAYER MASUK AREA
    // =========================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (!disableInteraction &&
                interactText != null)
            {
                interactText.SetActive(true);
            }
        }
    }

    // =========================
    // DETEKSI PLAYER KELUAR AREA
    // =========================
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (interactText != null)
            {
                interactText.SetActive(false);
            }
        }
    }
}