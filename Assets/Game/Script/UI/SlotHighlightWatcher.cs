using UnityEngine;

public class SlotHighlightWatcher : MonoBehaviour
{
    [SerializeField] private ActiveSlotBackground _background;
    [SerializeField] private float _activeScaleThreshold = 1.05f;

    private bool _last;

    private void Update()
    {
        bool active = transform.localScale.x > _activeScaleThreshold;
        if (active == _last) return;
        _last = active;
        _background.SetHighlighted(active);
    }
}