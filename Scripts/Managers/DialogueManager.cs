using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public string GetDialogue(NPC npc)
    {
        // Placeholder for LLM integration.
        // For now, use a simple rule-based system.
        switch (npc.personality)
        {
            case NPC.PersonalityType.Brave:
                return "Hmph. What do you want? Don't waste my time.";
            case NPC.PersonalityType.Paranoid:
                if (npc.memory.trustScore < 0)
                {
                    return "I knew it! You're one of them! Get away from me!";
                }
                return "Who are you? What do you want? Are you following me?";
            case NPC.PersonalityType.Greedy:
                if (npc.memory.trustScore > 5)
                {
                    return "You've been good to me. Maybe we can make a deal...";
                }
                return "Got anything for me? Shiny things? Coin?";
            default:
                return "...";
        }
    }
}
