using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    public string[] speakerNames;

    public Sprite[] speakerPortraits;

    [TextArea(3, 5)]
    public string[] dialogueLines;

    public float typingSpeed = 0.05f;

    public bool[] autoProgressLines;

    public float autoProgressDelay = 1.5f;

    public AudioClip voiceSound;

    public float voicePitch = 1f;
}