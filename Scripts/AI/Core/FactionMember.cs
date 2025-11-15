using UnityEngine;
using World;
using Memory;

namespace AI.Core
{
    public class FactionMember : MonoBehaviour
    {
        public string factionName;
        private KnowledgeBase knowledgeBase;

        void Start()
        {
            knowledgeBase = GetComponent<KnowledgeBase>();
            if (knowledgeBase != null && !string.IsNullOrEmpty(factionName))
            {
                FactionManager.Instance.JoinFaction(factionName, knowledgeBase);
            }
        }
    }
}
