using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;

    public GameObject dialoguePanel;

    public TMP_Text dialogueText;
    public TMP_Text nameText;

    public Image potraitImage;

    private int dialogueIndex;

    private bool isTyping;
    private bool isDialogueActive;

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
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

        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();

            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]);

            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();

            FindObjectOfType<QuestionManager>().ShowQuestion();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;

        nameText.SetText(dialogueData.speakerNames[dialogueIndex]);

        potraitImage.sprite =
            dialogueData.speakerPortraits[dialogueIndex];

        dialogueText.SetText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;

            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;
    }

    public void EndDialogue()
    {
        StopAllCoroutines();

        isDialogueActive = false;

        dialogueText.SetText("");

        dialoguePanel.SetActive(false);
    }
}