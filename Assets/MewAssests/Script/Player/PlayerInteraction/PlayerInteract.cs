using UnityEngine;

public class PlayerInteract : PlayerInteraction
{
    public bool diamond;
    public bool ruby;
    public bool keyItem;
    public bool questCompleted;
    protected override void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag) && currentInteractable == null)
        {
            IInteractable interactable = other.GetComponentInParent<IInteractable>();

            if (interactable == null) return;
            currentInteractable = interactable;
        }
    }
    protected override void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(targetTag) && currentInteractable != null)
        {
            IInteractable interactable = other.GetComponentInParent<IInteractable>();

            if (interactable == null) return;
            currentInteractable = interactable;
        } 
    }
    protected override void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(targetTag) && currentInteractable != null)
        { 
            currentInteractable = null;
        } 
    }

    public override void OnInteract()
    {
        if(currentInteractable != null)
        {
            currentInteractable.GetInteract(player);
        }
    }
}
