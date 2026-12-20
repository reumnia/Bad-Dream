using UnityEngine;

public class Pickup : MonoBehaviour, IInteractable
{
    public ItemType item = ItemType.Flashlight;
    public float interactRange = 1.8f;

    public float InteractRange => interactRange;
    public bool CanInteract() => true;

    public void Interact()
    {
        if (Inventory.I == null) return;
        Inventory. I.Add(item);
        Destroy(gameObject);
    }
}