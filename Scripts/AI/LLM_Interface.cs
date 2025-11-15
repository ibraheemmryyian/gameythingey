using UnityEngine;
using AI.Core;
using Memory;

namespace AI
{
    public class LLM_Interface : MonoBehaviour
    {
        public PsychologicalState psychologicalState;
        public KnowledgeBase knowledgeBase;

        public string PromptLLM()
        {
            // --- This is where you would serialize the NPC's state into a detailed prompt ---
            string prompt = "Given the following state of an NPC in a survival game, generate a response in JSON format.\\n";
            prompt += $"Traits: Openness={psychologicalState.traits.Openness}, Conscientiousness={psychologicalState.traits.Conscientiousness}, etc.\\n";
            prompt += $"Needs: Hunger={psychologicalState.needs.Hunger}, Safety={psychologicalState.needs.Safety}, etc.\\n";
            prompt += $"Current Mood: {psychologicalState.currentMood}\\n";
            prompt += "Recent Memories:\\n";
            foreach (var memory in knowledgeBase.memories)
            {
                prompt += $"- {memory.Subject} {memory.Action} at {memory.Timestamp} (Sentiment: {memory.Sentiment})\\n";
            }
            prompt += "Current Beliefs:\\n";
            foreach (var belief in knowledgeBase.beliefs)
            {
                prompt += $"- Believes {belief.Key} is {belief.Value}\\n";
            }
            prompt += "Generate a JSON response with fields: 'dialogue', 'intent', and 'new_goal' (with 'key' and 'value').";

            // --- Placeholder for actual LLM API call ---
            string mockJsonResponse = @"
            {
                ""dialogue"": ""I'm starting to get hungry. I should find some food before it gets dark."",
                ""intent"": ""Satisfy hunger"",
                ""new_goal"": {
                    ""key"": ""hasFood"",
                    ""value"": true
                }
            }";

            return mockJsonResponse;
        }

        public LLMResponse GetLLMResponse()
        {
            string jsonResponse = PromptLLM();
            return JsonUtility.FromJson<LLMResponse>(jsonResponse);
        }
    }
}
