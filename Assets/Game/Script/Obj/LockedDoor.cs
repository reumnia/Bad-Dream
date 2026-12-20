using UnityEngine;
using UnityEngine. Events;

public class LockedDoor : MonoBehaviour, IInteractable
{
    public UnityEvent OnUnlock;
    public float interactRange = 2.5f;

    [Header("Buka Pintu")]
    public Transform hinge;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    bool opened;
    Quaternion closedRot, openRot;
    float t;

    public float InteractRange => interactRange;

    void Start()
    {
        if (hinge != null)
        {
            closedRot = hinge.localRotation;
            openRot = closedRot * Quaternion.Euler(0f, openAngle, 0f);
        }
    }

    bool HoldingKey() => HandAnim.I != null && HandAnim.I.IsReady(ItemType.Key);

    public bool CanInteract() => !opened && HoldingKey();

    public void Interact()
    {
        if (!CanInteract()) return;
        opened = true;
        Inventory.I.Remove(ItemType.Key);
        OnUnlock?.Invoke();

        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        if (hinge == null) gameObject.SetActive(false);
    }

    void Update()
    {
        if (!opened || hinge == null || t >= 1f) return;
        t += Time.deltaTime * openSpeed;
        hinge.localRotation = Quaternion. Slerp(closedRot, openRot, Mathf.SmoothStep(0f, 1f, t));
    }
}