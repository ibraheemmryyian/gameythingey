using System.Collections.Generic;
using UnityEngine;
using Memory;
using AI.Core;

namespace World
{
    public class FactionManager : MonoBehaviour
    {
        public static FactionManager Instance { get; private set; }

        private Dictionary<string, List<KnowledgeBase>> factions = new Dictionary<string, List<KnowledgeBase>>();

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

        public void JoinFaction(string factionName, KnowledgeBase npcKnowledge)
        {
            if (!factions.ContainsKey(factionName))
            {
                factions[factionName] = new List<KnowledgeBase>();
            }
            factions[factionName].Add(npcKnowledge);
        }

        public void BroadcastToFaction(string factionName, Memory.Memory memory)
        {
            if (factions.ContainsKey(factionName))
            {
                foreach (KnowledgeBase member in factions[factionName])
                {
                    member.AddMemory(memory);
                }
            }
        }
    }
}
