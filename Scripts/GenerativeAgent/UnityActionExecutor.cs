using UnityEngine;
using UnityEngine.AI;

namespace GenerativeAgent
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class UnityActionExecutor : MonoBehaviour
    {
        private NavMeshAgent navMeshAgent;

        void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }

        public void ExecuteAction(string actionName, string targetTag)
        {
            GameObject target = null;
            if (!string.IsNullOrEmpty(targetTag))
            {
                target = GameObject.FindGameObjectWithTag(targetTag);
            }

            switch (actionName)
            {
                case "Wander":
                    Wander();
                    break;
                case "Scavenge":
                    if (target != null)
                    {
                        Scavenge(target);
                    }
                    break;
                case "Flee":
                    if (target != null)
                    {
                        Flee(target);
                    }
                    break;
            }
        }

        private void Wander()
        {
            Vector3 randomDirection = Random.insideUnitSphere * 10;
            randomDirection += transform.position;
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection, out hit, 10, 1);
            navMeshAgent.SetDestination(hit.position);
        }

        private void Scavenge(GameObject target)
        {
            navMeshAgent.SetDestination(target.transform.position);
            // In a real game, you'd check for distance and then grant the resource
        }

        private void Flee(GameObject safeSpot)
        {
            navMeshAgent.SetDestination(safeSpot.transform.position);
        }
    }
}
