using UnityEngine;

public class NPC : Interactable
{
    public enum PersonalityType { Brave, Paranoid, Greedy }

    public string npcId;
    public PersonalityType personality;

    [System.Serializable]
    public class Memory
    {
        public int trustScore = 0;
    }

    public Memory memory = new Memory();

    private Renderer npcRenderer;

    void Start()
    {
        npcRenderer = GetComponent<Renderer>();
        SetColorByPersonality();
    }

    void SetColorByPersonality()
    {
        switch (personality)
        {
            case PersonalityType.Brave:
                npcRenderer.material.color = Color.red;
                break;
            case PersonalityType.Paranoid:
                npcRenderer.material.color = Color.blue;
                break;
            case PersonalityType.Greedy:
                npcRenderer.material.color = Color.green;
                break;
        }
    }

    // --- Action Logic ---
    public float speed = 3.0f;
    public float detectionRadius = 10.0f;
    private Transform player;
    private enum ActionState { Wandering, Following, Fleeing }
    private ActionState currentState = ActionState.Wandering;
    private Vector3 wanderPoint;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRadius)
        {
            switch (personality)
            {
                case PersonalityType.Brave:
                    currentState = ActionState.Following;
                    break;
                case PersonalityType.Paranoid:
                    currentState = ActionState.Fleeing;
                    break;
                case PersonalityType.Greedy:
                    // For now, greedy NPCs will just wander.
                    currentState = ActionState.Wandering;
                    break;
            }
        }
        else
        {
            currentState = ActionState.Wandering;
        }

        ExecuteState();
    }

    void ExecuteState()
    {
        switch (currentState)
        {
            case ActionState.Following:
                FollowPlayer();
                break;
            case ActionState.Fleeing:
                Flee();
                break;
            case ActionState.Wandering:
                Wander();
                break;
        }
    }

    void FollowPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void Flee()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, -speed * Time.deltaTime);
    }

    void Wander()
    {
        if (Vector3.Distance(transform.position, wanderPoint) < 1.0f)
        {
            wanderPoint = new Vector3(Random.Range(-10f, 10f), 0, Random.Range(-10f, 10f));
        }
        transform.position = Vector3.MoveTowards(transform.position, wanderPoint, speed * Time.deltaTime);
    }

    public override void Interact()
    {
        base.Interact();
        string dialogue = DialogueManager.Instance.GetDialogue(this);
        Debug.Log(dialogue);
        // Example of modifying trust:
        AdjustTrust(1);
    }

    public void AdjustTrust(int amount)
    {
        memory.trustScore += amount;
    }
}
