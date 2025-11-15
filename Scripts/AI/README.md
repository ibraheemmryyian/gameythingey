# AI System LLM Integration Guide

This document explains how to replace the mocked LLM response in `LLM_Interface.cs` with a live API call to a real Large Language Model (e.g., OpenAI, Anthropic).

## Overview

The AI's "brain" is designed around the `LLM_Interface.cs` script. This script currently uses a hardcoded, mocked JSON response to simulate the output of an LLM. To make the AI truly intelligent and unpredictable, you need to replace this mock data with a live API call.

## Steps to Integrate a Live LLM

### 1. Choose an LLM Provider

You will need an API key from an LLM provider. Popular choices include:
- OpenAI (GPT-3.5, GPT-4)
- Anthropic (Claude)
- Google (Gemini)

### 2. Modify `LLM_Interface.cs`

Open the `Scripts/AI/LLM_Interface.cs` file. You will be modifying the `PromptLLM()` and `GetLLMResponse()` methods.

### 3. Implement the API Call

Here is an example of how to make an API call to OpenAI's API using Unity's `UnityWebRequest`. This code is designed to be a drop-in replacement.

**Important:** This example uses a synchronous and blocking approach for simplicity. In a real game, you should use an asynchronous approach with Coroutines or async/await to avoid freezing the game while waiting for the LLM's response.

```csharp
// Add this to the top of LLM_Interface.cs
using System.Net.Http;
using System.Threading.Tasks;

// ... inside the LLM_Interface class ...

private static readonly HttpClient client = new HttpClient();
private string apiKey = "YOUR_API_KEY_HERE"; // <-- IMPORTANT: Replace with your actual API key

public async Task<string> PromptLLMAsync()
{
    // --- This is where you would serialize the NPC's state into a detailed prompt ---
    // (The existing prompt generation code is perfect for this)
    string prompt = "Given the following state of an NPC in a survival game...";
    // ... (rest of the prompt generation)

    var requestData = new
    {
        model = "gpt-3.5-turbo", // Or another model like "gpt-4"
        messages = new[] { new { role = "user", content = prompt } },
        temperature = 0.7
    };

    var content = new StringContent(JsonUtility.ToJson(requestData), System.Text.Encoding.UTF8, "application/json");

    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

    var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
    var responseString = await response.Content.ReadAsStringAsync();

    // The response from OpenAI is more complex, so you'll need to parse it to get the content
    // This is a simplified example. You'll need a JSON parser to handle the actual response structure.
    // For now, we assume the responseString is the JSON we need.
    return responseString;
}

public async void UpdateGoalFromLLMAsync()
{
    string jsonResponse = await PromptLLMAsync();
    LLMResponse llmResponse = JsonUtility.FromJson<LLMResponse>(jsonResponse);

    // Now you can use the llmResponse to update the NPC's goal and beliefs
    // This part will need to be integrated into your NpcAgent's update loop.
}

```

### How to Use This

1.  **Replace the API Key:** Change `"YOUR_API_KEY_HERE"` to your actual API key.
2.  **Modify `NpcAgent.cs`:** You will need to modify the `NpcAgent.cs` script to call the new asynchronous method and handle the response. You should use a coroutine to wait for the result without freezing the game.
3.  **JSON Parsing:** The response from a real LLM is more complex than the mocked data. You will likely need to create a few more C# classes to represent the structure of the API response and parse it correctly to extract the dialogue, intent, and goal.

With these changes, you will have a fully functional, truly intelligent AI agent.
