# Generative Agent AI Setup Guide

This guide explains how to set up and use the "Generative Agent" AI system. This architecture is designed to create a "black box" AI whose behavior is driven by a Large Language Model (LLM), resulting in emergent, unpredictable, and human-like behavior.

## Architecture Overview

The system is built around a single, powerful script: `GenerativeAgent.cs`. This script is the "brain" of the NPC and contains:
-   **PsychologicalState:** The NPC's needs (Hunger, Safety) and personality traits (OCEAN model).
-   **KnowledgeBase:** A list of the NPC's memories.
-   **AvailableActions:** A list of actions the NPC knows it can perform.

The agent operates on a "thinking" loop:
1.  It serializes its entire current state (needs, traits, memories) into a detailed prompt.
2.  It sends this prompt to an LLM, asking, "Based on who you are, what is your next action?"
3.  It receives a JSON response from the LLM containing the chosen action, dialogue, and any new memories.
4.  It uses the `UnityActionExecutor.cs` script to execute the chosen action in the game world, using proper NavMesh pathfinding.

## Scene Setup

1.  **Bake a NavMesh:** This AI uses Unity's NavMesh system for pathfinding. You must bake a NavMesh for your scene. Go to `Window > AI > Navigation`, select the `Bake` tab, and click `Bake`.
2.  **Create the Agent:**
    *   Create a `Capsule` or other object for your NPC.
    *   Attach the `GenerativeAgent.cs` script to it.
    *   Attach the `UnityActionExecutor.cs` script to it. This will also automatically add a `NavMeshAgent` component.
3.  **Define Available Actions:** In the Inspector for the `GenerativeAgent` component, populate the `Available Actions` list. For example:
    *   **Action 1:**
        *   `Name`: `Wander`
        *   `Description`: `Move to a random nearby location to patrol the area.`
    *   **Action 2:**
        *   `Name`: `Scavenge`
        *   `Description`: `Find a resource point to satisfy your hunger.`
    *   **Action 3:**
        *   `Name`: `Flee`
        *   `Description`: `Run to a designated safe spot to increase your safety.`
4.  **Create World Objects:** Create objects for the agent to interact with and **give them the correct tags**:
    *   An object tagged `ResourcePoint` for the `Scavenge` action.
    *   An object tagged `SafeSpot` for the `Flee` action.

## Making the AI "Live": Integrating a Real LLM

The `GenerativeAgent.cs` script currently uses a mocked LLM response for demonstration purposes. To make the AI truly generative, you need to replace this with a live API call.

1.  **Open `GenerativeAgent.cs`:** Navigate to the `MockLLMResponse` method.
2.  **Replace the Mock Logic:** Replace the `if/else` logic in this method with a real API call to your chosen LLM provider (e.g., OpenAI, Anthropic).
3.  **Construct the Request:** Use the `prompt` variable (which contains the agent's full state) as the body of your request.
4.  **Send and Parse:** Send the request to the LLM and parse the JSON response. Ensure the JSON string you get back is deserialized into the `LLMResponse` class format.

**Example using a Coroutine for an asynchronous API call (recommended):**

```csharp
// In GenerativeAgent.cs

// ... (other variables)
private bool isThinking = false;

void Update()
{
    // ... (needs decay)

    thinkTimer += Time.deltaTime;
    if (thinkTimer >= thinkInterval && !isThinking)
    {
        StartCoroutine(ThinkCoroutine());
        thinkTimer = 0f;
    }
}

IEnumerator ThinkCoroutine()
{
    isThinking = true;
    string prompt = ConstructMasterPrompt();

    // --- REPLACE THIS SECTION ---
    // string mockedJsonResponse = MockLLMResponse(prompt);
    // yield return null; // Simulate a delay
    // --- WITH A REAL API CALL ---
    UnityWebRequest request = new UnityWebRequest("YOUR_LLM_API_ENDPOINT", "POST");
    byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(prompt);
    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
    request.downloadHandler = new DownloadHandlerBuffer();
    request.SetRequestHeader("Content-Type", "application/json");
    // Add your API key header here

    yield return request.SendWebRequest();

    string jsonResponse;
    if (request.result != UnityWebRequest.Result.Success) {
        Debug.LogError(request.error);
        jsonResponse = "{}"; // Handle error
    } else {
        jsonResponse = request.downloadHandler.text;
    }
    // --- END REPLACEMENT ---

    LLMResponse response = JsonUtility.FromJson<LLMResponse>(jsonResponse);

    if (!string.IsNullOrEmpty(response.new_memory))
    {
        knowledgeBase.memories.Add(response.new_memory);
    }

    actionExecutor.ExecuteAction(response.action, response.target);
    Debug.Log(response.dialogue);
    isThinking = false;
}
```

This setup provides a complete, functional, and truly generative AI agent that is ready to be the showcase of your MVP.
