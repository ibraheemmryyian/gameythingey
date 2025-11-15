using System.Collections.Generic;
using UnityEngine;
using AI.Core;
using AI.GOAP;
using Memory;

namespace AI
{
    public class NpcAgent : MonoBehaviour, IGoap
    {
        public LLM_Interface llmInterface;
        public GoapAgent goapAgent;
        public KnowledgeBase knowledgeBase;

        private HashSet<KeyValuePair<string, object>> currentGoal;
        private float llmTimer = 0f;
        public float llmInterval = 10f; // Get a new goal from the LLM every 10 seconds

        void Start()
        {
            llmInterface = GetComponent<LLM_Interface>();
            goapAgent = GetComponent<GoapAgent>();
            knowledgeBase = GetComponent<KnowledgeBase>();
        }

        void Update()
        {
            llmTimer += Time.deltaTime;
            if (llmTimer >= llmInterval)
            {
                UpdateGoalFromLLM();
                llmTimer = 0f;
            }
        }

        private void UpdateGoalFromLLM()
        {
            LLMResponse response = llmInterface.GetLLMResponse();

            // Set the new goal for the GOAP planner
            currentGoal = new HashSet<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>(response.new_goal.key, response.new_goal.value)
            };

            // Add new beliefs to the knowledge base
            // foreach (var belief in response.new_beliefs_to_add)
            // {
            //     knowledgeBase.AddMemory(belief);
            // }

            Debug.Log("New goal from LLM: " + response.new_goal.key);
        }

        public HashSet<KeyValuePair<string, object>> GetWorldState()
        {
            HashSet<KeyValuePair<string, object>> worldState = new HashSet<KeyValuePair<string, object>>();
            // This is where you would populate the world state with information about the world
            // For now, we'll just add a placeholder
            worldState.Add(new KeyValuePair<string, object>("needsFood", goapAgent.characterState.needs.Hunger < 50));
            return worldState;
        }

        public HashSet<KeyValuePair<string, object>> CreateGoalState()
        {
            return currentGoal ?? new HashSet<KeyValuePair<string, object>>();
        }
    }
}
