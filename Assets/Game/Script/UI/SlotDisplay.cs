using UnityEngine;
using UnityEngine.UI;

public class SlotDisplay : MonoBehaviour
{
    [SerializeField] private ItemType _item;
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _itemSprite;
    [SerializeField] private Sprite _emptySprite;
    [SerializeField] private ActiveSlotBackground _background;

    private bool _lastOwned;
    private bool _lastActive;

    private void Start()
    {
        _icon.sprite = _emptySprite;
        if (_background != null) _background.SetHighlighted(false);
    }

    private void Update()
    {
        if (Inventory.I == null) return;

        bool owned = Inventory.I.Has(_item);
        if (owned != _lastOwned)
        {
            _lastOwned = owned;
            _icon.sprite = owned ? _itemSprite : _emptySprite;
        }

        bool active = owned && Inventory.I.equipped == _item;
        if (active != _lastActive)
        {
            _lastActive = active;
            if (_background != null) _background.SetHighlighted(active);
        }
    }
}