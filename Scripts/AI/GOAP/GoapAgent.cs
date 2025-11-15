using System.Collections.Generic;
using UnityEngine;
using AI.Core;

namespace AI.GOAP
{
    public class GoapAgent : MonoBehaviour
    {
        public PsychologicalState characterState;
        private GoapPlanner planner;
        private Queue<GoapAction> currentActions;
        private IGoap dataProvider;

        void Awake()
        {
            planner = new GoapPlanner();
            dataProvider = GetComponent<IGoap>();
        }

        void Update()
        {
            if (currentActions != null && currentActions.Count > 0)
            {
                GoapAction action = currentActions.Peek();
                if (action.IsDone())
                {
                    currentActions.Dequeue();
                }
                else
                {
                    action.Perform(gameObject);
                }
            }
            else
            {
                HashSet<KeyValuePair<string, object>> worldState = dataProvider.GetWorldState();
                HashSet<KeyValuePair<string, object>> goal = dataProvider.CreateGoalState();

                HashSet<GoapAction> actions = new HashSet<GoapAction>(GetComponents<GoapAction>());
                currentActions = planner.Plan(gameObject, actions, worldState, goal);
            }
        }
    }

    public interface IGoap
    {
        HashSet<KeyValuePair<string, object>> GetWorldState();
        HashSet<KeyValuePair<string, object>> CreateGoalState();
    }
}
