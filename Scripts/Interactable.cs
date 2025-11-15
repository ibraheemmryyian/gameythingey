using UnityEngine;

public class Interactable : MonoBehaviour
{
    public float interactionRadius = 2.0f;

    public virtual void Interact()
    {
        // This method is meant to be overridden by subclasses
        Debug.Log("Interacting with " + transform.name);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
