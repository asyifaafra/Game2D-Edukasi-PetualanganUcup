using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private NPC currentNPC;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentNPC != null)
            {
                currentNPC.Interact();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        NPC npc = other.GetComponent<NPC>();

        if (npc != null)
        {
            currentNPC = npc;
            Debug.Log("Masuk area NPC");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        NPC npc = other.GetComponent<NPC>();

        if (npc != null)
        {
            currentNPC = null;
            Debug.Log("Keluar area NPC");
        }
    }
}