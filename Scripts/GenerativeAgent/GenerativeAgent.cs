using System.Collections.Generic;
using UnityEngine;

namespace GenerativeAgent
{
    [System.Serializable]
    public class PsychologicalState
    {
        public float Hunger = 100;
        public float Safety = 100;
        // OCEAN Traits
        public float Openness = 0.5f;
        public float Conscientiousness = 0.5f;
        public float Extraversion = 0.5f;
        public float Agreeableness = 0.5f;
        public float Neuroticism = 0.5f;
    }

    [System.Serializable]
    public class KnowledgeBase
    {
        public List<string> memories = new List<string>();
    }

    [System.Serializable]
    public class AvailableAction
    {
        public string name;
        [TextArea]
        public string description;
    }

    [System.Serializable]
    public class LLMResponse
    {
        public string action;
        public string target;
        public string dialogue;
        public string new_memory;
    }

    public class GenerativeAgent : MonoBehaviour
    {
        public PsychologicalState psychologicalState = new PsychologicalState();
        public KnowledgeBase knowledgeBase = new KnowledgeBase();
        public List<AvailableAction> availableActions = new List<AvailableAction>();
        public UnityActionExecutor actionExecutor;

        private float thinkTimer = 0f;
        public float thinkInterval = 5f;

        void Awake()
        {
            actionExecutor = GetComponent<UnityActionExecutor>();
        }

        void Update()
        {
            // Simulate needs decay
            psychologicalState.Hunger -= Time.deltaTime;
            psychologicalState.Safety -= Time.deltaTime / 2;

            thinkTimer += Time.deltaTime;
            if (thinkTimer >= thinkInterval)
            {
                Think();
                thinkTimer = 0f;
            }
        }

        private void Think()
        {
            string prompt = ConstructMasterPrompt();
            string mockedJsonResponse = MockLLMResponse(prompt);
            LLMResponse response = JsonUtility.FromJson<LLMResponse>(mockedJsonResponse);

            if (!string.IsNullOrEmpty(response.new_memory))
            {
                knowledgeBase.memories.Add(response.new_memory);
            }

            actionExecutor.ExecuteAction(response.action, response.target);
            // In a real game, you would display the dialogue here.
            Debug.Log(response.dialogue);
        }

        private string ConstructMasterPrompt()
        {
            string prompt = $"You are a survivor in a zombie apocalypse. Your current state is:\\n";
            prompt += JsonUtility.ToJson(psychologicalState, true);
            prompt += "\\nYour recent memories are:\\n";
            foreach (string memory in knowledgeBase.memories)
            {
                prompt += $"- {memory}\\n";
            }
            prompt += "\\nAvailable actions:\\n";
            foreach (AvailableAction action in availableActions)
            {
                prompt += $"- {action.name}: {action.description}\\n";
            }
            prompt += "\\nBased on your state and memories, what is your next action? Respond in JSON format with fields: 'action', 'target', 'dialogue', and 'new_memory'.";
            return prompt;
        }

        private string MockLLMResponse(string prompt)
        {
            // In a real implementation, this would be an API call.
            // For now, we simulate the LLM's reasoning.
            if (psychologicalState.Hunger < 40)
            {
                return @"{""action"": ""Scavenge"", ""target"": ""ResourcePoint"", ""dialogue"": ""I'm starving. I need to find some food."", ""new_memory"": ""I decided to look for food because I was hungry.""}"";
            }
            if (psychologicalState.Safety < 50)
            {
                return @"{""action"": ""Flee"", ""target"": ""SafeSpot"", ""dialogue"": ""It's not safe here. I need to find a better place to hide."", ""new_memory"": ""I felt unsafe and decided to run.""}"";
            }
            return @"{""action"": ""Wander"", ""target"": """", ""dialogue"": ""Just another day in this nightmare."", ""new_memory"": ""The area seems clear. I'll keep moving.""}"";
        }
    }
}
