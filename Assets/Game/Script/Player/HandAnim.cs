using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HandAnim : MonoBehaviour
{
    public static HandAnim I;

    [Serializable]
    public class HandSet
    {
        public Sprite idle;
        public Sprite[] walk;
    }

    [Header("Referensi")]
    public Image handImage;
    public PlayerController player;
    public Flashlight flashlight;

    [Header("Pose per item")]
    public HandSet empty;
    public HandSet flashlightOn;
    public HandSet flashlightOff;
    public HandSet key;

    [Header("Animasi ganti item")]
    public Sprite[] takeOut;   // ambil item
    public Sprite[] putAway;   // taruh item

    [Header("Setting")]
    public float fps = 12f;
    public float switchShowTime = 0.4f;

    ItemType shown = ItemType.None; // item yang SUDAH siap di tangan
    bool busy;
    float walkTimer;
    float idleHold;

    void Awake()
    {
        I = this;
        if (handImage == null) handImage = GetComponent<Image>();
    }

    // Dipakai skrip lain
    public bool IsBusy => busy;
    public bool IsReady(ItemType t) => !busy && shown == t;

    // Dipanggil Flashlight saat tekan F
    public void ShowIdleBriefly() { idleHold = switchShowTime; }

    void Update()
    {
        if (Inventory.I == null || handImage == null) return;

        // Item di inventory berubah -> mulai animasi
        if (!busy && Inventory.I.equipped != shown)
            StartCoroutine(SwitchRoutine());

        if (busy) return; // animasi transisi sedang jalan

        HandSet set = GetSet(shown);
        if (set == null) return;

        if (idleHold > 0f)
        {
            idleHold -= Time.deltaTime;
            handImage.sprite = set.idle;
            return;
        }

        bool moving = player != null && player.IsMoving();
        if (moving && set.walk != null && set.walk.Length > 0)
        {
            walkTimer += Time.deltaTime;
            int f = (int)(walkTimer * fps) % set.walk.Length;
            handImage.sprite = set.walk[f];
        }
        else
        {
            walkTimer = 0f;
            handImage.sprite = set.idle;
        }
    }

    IEnumerator SwitchRoutine()
    {
        busy = true;

        // 1. Taruh item lama
        if (shown != ItemType.None)
            yield return PlayFrames(putAway);

        shown = ItemType.None;

        // 2. Ambil item baru (cek ulang, siapa tahu sudah ganti lagi)
        ItemType target = Inventory.I.equipped;
        if (target != ItemType.None)
            yield return PlayFrames(takeOut);

        shown = target;
        busy = false; // sekarang item boleh dipakai
    }

    IEnumerator PlayFrames(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0) yield break;
        float wait = 1f / fps;
        foreach (Sprite s in frames)
        {
            handImage.sprite = s;
            yield return new WaitForSeconds(wait);
        }
    }

    HandSet GetSet(ItemType t)
    {
        switch (t)
        {
            case ItemType.Flashlight:
                return (flashlight != null && flashlight.IsOn()) ? flashlightOn : flashlightOff;
            case ItemType.Key:
                return key;
            default:
                return empty;
        }
    }
}