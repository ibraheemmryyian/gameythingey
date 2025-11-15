using System.Collections.Generic;
using UnityEngine;

namespace AI.GOAP
{
    public abstract class GoapAction : MonoBehaviour
    {
        public HashSet<KeyValuePair<string, object>> preconditions;
        public HashSet<KeyValuePair<string, object>> effects;

        public float cost = 1.0f;

        public GoapAction()
        {
            preconditions = new HashSet<KeyValuePair<string, object>>();
            effects = new HashSet<KeyValuePair<string, object>>();
        }

        public void DoReset()
        {
            Reset();
        }

        public void addPrecondition(string key, object value)
        {
            preconditions.Add(new KeyValuePair<string, object>(key, value));
        }

        public void addEffect(string key, object value)
        {
            effects.Add(new KeyValuePair<string, object>(key, value));
        }

        public abstract void Reset();
        public abstract bool IsDone();
        public abstract bool CheckProceduralPrecondition(GameObject agent);
        public abstract bool Perform(GameObject agent);
        public abstract bool RequiresInRange();
    }
}
