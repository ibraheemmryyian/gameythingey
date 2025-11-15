using System.Collections.Generic;
using Memory;

namespace AI.Core
{
    [System.Serializable]
    public class GoapGoal
    {
        public string key;
        public bool value;
    }

    [System.Serializable]
    public class LLMResponse
    {
        public string dialogue;
        public string intent;
        public GoapGoal new_goal;
        // Unity's JsonUtility does not support lists of complex objects well, so we simplify this for now.
        // public List<Memory.Memory> new_beliefs_to_add;
    }
}
