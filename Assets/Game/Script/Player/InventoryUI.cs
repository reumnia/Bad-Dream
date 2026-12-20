using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Ikon")]
    public Sprite flashlightIcon;
    public Sprite keyIcon;
    public Sprite emptySlotSprite;

    [Header("Slot")]
    public Image slotFlashlight;
    public Image slotKey;

    [Header("Popup")]
    public GameObject popup;
    public Image popupIcon;
    public TMP_Text popupText;
    public float popupTime = 2f;

    Coroutine popupRoutine;

    void Start()
    {
        if (popup) popup.SetActive(false);
        if (Inventory.I != null) Inventory.I.OnAdded += ShowPopup;
    }

    void OnDestroy()
    {
        if (Inventory.I != null) Inventory.I.OnAdded -= ShowPopup;
    }

    void Update()
    {
        var inv = Inventory.I;
        if (inv == null) return;

        if (slotFlashlight)
        {
            slotFlashlight.sprite = inv.hasFlashlight ? flashlightIcon : emptySlotSprite;
            slotFlashlight.transform.localScale = Vector3.one * (inv.equipped == ItemType.Flashlight ? 1.2f : 1f);
        }
        if (slotKey)
        {
            slotKey.sprite = inv.hasKey ? keyIcon : emptySlotSprite;
            slotKey.transform.localScale = Vector3.one * (inv.equipped == ItemType.Key ? 1.2f : 1f);
        }
    }

    void ShowPopup(ItemType t)
    {
        if (!popup) return;
        if (popupRoutine != null) StopCoroutine(popupRoutine);
        popupRoutine = StartCoroutine(PopupRoutine(t));
    }

    IEnumerator PopupRoutine(ItemType t)
    {
        if (t == ItemType.Flashlight) { popupIcon.sprite = flashlightIcon; popupText.text = "Obtained Flashlight"; }
        else if (t == ItemType.Key)   { popupIcon.sprite = keyIcon;        popupText.text = "Obtained Exit Key"; }
        popup.SetActive(true);
        yield return new WaitForSeconds(popupTime);
        popup.SetActive(false);
    }
}