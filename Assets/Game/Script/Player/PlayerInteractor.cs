using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public static PlayerInteractor I;

    [Header("Raycast")]
    public float maxCheckDistance = 5f;     // ray memeriksa sejauh ini
    public LayerMask hitMask = ~0;

    [Header("Toleransi saat dekat")]
    public float closeRadius = 0.25f;       // radius SphereCast cadangan
    public float closeDistance = 1.5f;      // SphereCast hanya dalam jarak ini

    [Header("Debug")]
    public bool showRay = true;

    public IInteractable Current { get; private set; }
    public float CurrentDistance { get; private set; }

    void Awake() { I = this; }

    void Update()
    {
        Current = null;
        Vector3 origin = transform.position;
        Vector3 dir = transform.forward;
        float drawLen = maxCheckDistance;

        // 1) ray lurus
        if (Physics.Raycast(origin, dir, out RaycastHit hit, maxCheckDistance, hitMask, QueryTriggerInteraction.Collide))
        {
            drawLen = hit.distance;
            TrySet(hit);
        }

        // 2) cadangan: spherecast pendek kalau ray lurus meleset
        if (Current == null &&
            Physics.SphereCast(origin, closeRadius, dir, out RaycastHit sHit, closeDistance, hitMask, QueryTriggerInteraction.Collide))
        {
            TrySet(sHit);
        }

        if (showRay)
        {
            Color c = Current == null ? Color.white : (Current.CanInteract() ? Color.green : Color.red);
            Debug.DrawRay(origin, dir * drawLen, c);
        }

        if (Current != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (HandAnim.I != null && HandAnim.I.IsBusy) return;
            if (Current.CanInteract()) Current.Interact();
        }
    }

    void TrySet(RaycastHit h)
    {
        var target = h.collider.GetComponentInParent<IInteractable>();
        if (target == null) return;

        // jarak dinamis: hanya aktif kalau player sudah cukup dekat dengan objek ini
        if (h.distance <= target.InteractRange)
        {
            Current = target;
            CurrentDistance = h.distance;
        }
    }
}