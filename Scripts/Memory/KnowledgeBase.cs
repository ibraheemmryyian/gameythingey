using System.Collections.Generic;
using UnityEngine;

namespace Memory
{
    public class KnowledgeBase : MonoBehaviour
    {
        public List<Memory> memories = new List<Memory>();
        public Dictionary<string, string> beliefs = new Dictionary<string, string>(); // e.g., {"Player", "Ally"}, {"WaterSource", "Safe"}

        private float reflectionTimer = 0f;
        public float reflectionInterval = 120f; // Reflect every 2 minutes

        void Update()
        {
            reflectionTimer += Time.deltaTime;
            if (reflectionTimer >= reflectionInterval)
            {
                Reflect();
                reflectionTimer = 0f;
            }
        }

        public void AddMemory(Memory newMemory)
        {
            memories.Add(newMemory);
        }

        private void Reflect()
        {
            // Simple reflection: count positive/negative memories about subjects
            Dictionary<string, int> sentimentScores = new Dictionary<string, int>();

            foreach (Memory memory in memories)
            {
                if (!sentimentScores.ContainsKey(memory.Subject))
                {
                    sentimentScores[memory.Subject] = 0;
                }

                if (memory.Sentiment == Sentiment.Positive)
                {
                    sentimentScores[memory.Subject]++;
                }
                else if (memory.Sentiment == Sentiment.Negative)
                {
                    sentimentScores[memory.Subject]--;
                }
            }

            foreach (var pair in sentimentScores)
            {
                if (pair.Value > 2)
                {
                    beliefs[pair.Key] = "Ally";
                }
                else if (pair.Value < -2)
                {
                    beliefs[pair.Key] = "Enemy";
                }
                else
                {
                    beliefs[pair.Key] = "Neutral";
                }
            }
            Debug.Log(gameObject.name + " has reflected and updated its beliefs.");
        }
    }
}
