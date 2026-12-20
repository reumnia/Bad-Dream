using UnityEngine;
using UnityEngine.InputSystem;

public enum ItemType { None, Flashlight, Key }

public class Inventory : MonoBehaviour
{
    public static Inventory I;

    public bool hasFlashlight;
    public bool hasKey;
    public ItemType equipped = ItemType.None;

    public System.Action<ItemType> OnAdded;
    public System.Action<ItemType> OnRemoved;

    void Awake() { I = this; }

    public bool Has(ItemType t)
    {
        if (t == ItemType.Flashlight) return hasFlashlight;
        if (t == ItemType.Key) return hasKey;
        return true; // None selalu "punya"
    }

    public void Add(ItemType t)
    {
        if (t == ItemType.Flashlight) hasFlashlight = true;
        if (t == ItemType.Key) hasKey = true;
        equipped = t; // auto pegang
        OnAdded?.Invoke(t);
    }

    public void Remove(ItemType t)
    {
        if (t == ItemType.Flashlight) hasFlashlight = false;
        if (t == ItemType.Key) hasKey = false;
        if (equipped == t) equipped = ItemType.None;
        OnRemoved?.Invoke(t);
    }

    public void Equip(ItemType t) { if (Has(t)) equipped = t; }

    public void Toggle(ItemType t)
    {
        if (!Has(t)) return;
        equipped = (equipped == t) ? ItemType.None : t;
    }

    public void Cycle(int dir)
    {
        ItemType[] order = { ItemType.None, ItemType.Flashlight, ItemType.Key };
        int i = System.Array.IndexOf(order, equipped);
        for (int n = 0; n < order.Length; n++)
        {
            i = (i + dir + order.Length) % order.Length;
            if (Has(order[i])) { equipped = order[i]; return; }
        }
    }

    void Update()
    {
        // tidak bisa ganti item saat animasi tangan masih jalan
        if (HandAnim.I != null && HandAnim.I.IsBusy) return;

        var k = Keyboard.current;
        if (k != null)
        {
            if (k.digit1Key.wasPressedThisFrame) Toggle(ItemType.Flashlight);
            if (k.digit2Key.wasPressedThisFrame) Toggle(ItemType.Key);
        }

        var m = Mouse.current;
        if (m != null)
        {
            float s = m.scroll.ReadValue().y;
            if (s > 0.1f) Cycle(1);
            else if (s < -0.1f) Cycle(-1);
        }
    }
}