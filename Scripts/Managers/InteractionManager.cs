using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public KeyCode interactionKey = KeyCode.E;
    public Transform player;

    void Update()
    {
        if (Input.GetKeyDown(interactionKey))
        {
            Collider[] colliders = Physics.OverlapSphere(player.position, 10f); // A large radius to find all potential interactables
            foreach (Collider collider in colliders)
            {
                Interactable interactable = collider.GetComponent<Interactable>();
                if (interactable != null)
                {
                    float distance = Vector3.Distance(player.position, interactable.transform.position);
                    if (distance <= interactable.interactionRadius)
                    {
                        interactable.Interact();
                    }
                }
            }
        }
    }
}
