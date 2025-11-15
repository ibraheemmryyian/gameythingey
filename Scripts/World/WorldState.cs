using System.Collections.Generic;
using UnityEngine;

namespace World
{
    public class WorldState : MonoBehaviour
    {
        public static WorldState Instance { get; private set; }

        public List<Transform> foodSources = new List<Transform>();
        public Transform Player { get; private set; }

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

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                Player = playerObject.transform;
            }
        }

        public Transform GetClosestFoodSource(Vector3 position)
        {
            Transform closest = null;
            float minDistance = float.MaxValue;
            foreach (Transform source in foodSources)
            {
                float distance = Vector3.Distance(position, source.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = source;
                }
            }
            return closest;
        }
    }
}
