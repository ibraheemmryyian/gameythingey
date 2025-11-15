using UnityEngine;

namespace AI.GOAP
{
    public class WanderAction : GoapAction
    {
        private bool done = false;
        private Vector3 targetPosition;

        public WanderAction()
        {
            addEffect("isWandering", true);
        }

        public override void Reset()
        {
            done = false;
            targetPosition = Vector3.zero;
        }

        public override bool IsDone()
        {
            return done;
        }

        public override bool CheckProceduralPrecondition(GameObject agent)
        {
            return true;
        }

        public override bool Perform(GameObject agent)
        {
            if (targetPosition == Vector3.zero)
            {
                targetPosition = new Vector3(Random.Range(-20f, 20f), 0, Random.Range(-20f, 20f));
            }

            agent.transform.position = Vector3.MoveTowards(agent.transform.position, targetPosition, 5 * Time.deltaTime);

            if (Vector3.Distance(agent.transform.position, targetPosition) < 1)
            {
                done = true;
            }

            return true;
        }

        public override bool RequiresInRange()
        {
            return false;
        }
    }
}
