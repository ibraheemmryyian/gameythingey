using UnityEngine;
using World;

namespace AI.GOAP
{
    public class ForageForFoodAction : GoapAction
    {
        private bool done = false;
        private Transform foodSource;

        public ForageForFoodAction()
        {
            addPrecondition("needsFood", true);
            addEffect("hasFood", true);
        }

        public override void Reset()
        {
            done = false;
            foodSource = null;
        }

        public override bool IsDone()
        {
            return done;
        }

        public override bool CheckProceduralPrecondition(GameObject agent)
        {
            foodSource = WorldState.Instance.GetClosestFoodSource(agent.transform.position);
            return foodSource != null;
        }

        public override bool Perform(GameObject agent)
        {
            agent.transform.position = Vector3.MoveTowards(agent.transform.position, foodSource.position, 5 * Time.deltaTime);

            if (Vector3.Distance(agent.transform.position, foodSource.position) < 1)
            {
                // Here you would add food to the NPC's inventory
                agent.GetComponent<Core.PsychologicalState>().needs.Hunger = 100;
                done = true;
            }

            return true;
        }

        public override bool RequiresInRange()
        {
            return true;
        }
    }
}
