using UnityEngine;
using UnityEngine.UI;

public class Crosshair : MonoBehaviour
{
    [Header("Crosshair")]
    public Image crosshairImage;
    public Sprite normalSprite;
    public Sprite canSprite;
    public Sprite cannotSprite;

    public float normalScale = 1f;
    public float interactScale = 1.4f;
    public float scaleSpeed = 12f;

    [Header("Prompt UI (objek yang sudah ada)")]
    public GameObject promptE;        // "E" untuk ambil item
    public GameObject promptLocked;   // "Locked" pintu tanpa kunci
    public GameObject promptOpen;     // "Open" pintu bisa dibuka

    void Start()
    {
        if (crosshairImage == null) crosshairImage = GetComponent<Image>();
        SetPrompts(false, false, false);
    }

    void Update()
    {
        var cur = PlayerInteractor.I != null ? PlayerInteractor.I.Current : null;

        // ---- sprite crosshair ----
        if (cur == null)            crosshairImage.sprite = normalSprite;
        else if (cur.CanInteract()) crosshairImage.sprite = canSprite;
        else                        crosshairImage.sprite = cannotSprite;

        float target = cur == null ? normalScale : interactScale;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, Time.deltaTime * scaleSpeed);

        // ---- prompt ----
        bool showE = false, showLocked = false, showOpen = false;

        if (cur is Pickup)
        {
            showE = true;
        }
        else if (cur is LockedDoor)
        {
            if (cur.CanInteract()) showOpen = true;
            else showLocked = true;
        }

        SetPrompts(showE, showLocked, showOpen);
    }

    void SetPrompts(bool e, bool locked, bool open)
    {
        if (promptE != null && promptE.activeSelf != e) promptE.SetActive(e);
        if (promptLocked != null && promptLocked.activeSelf != locked) promptLocked.SetActive(locked);
        if (promptOpen != null && promptOpen.activeSelf != open) promptOpen.SetActive(open);
    }
}