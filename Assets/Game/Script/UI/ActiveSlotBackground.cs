using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ActiveSlotBackground : MonoBehaviour
{
    [SerializeField] private float _fadeSpeed = 10f;
    [SerializeField] private bool _startHighlighted;

    private CanvasGroup _group;
    private float _target;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.interactable = false;
        _group.blocksRaycasts = false;
        _target = _startHighlighted ? 1f : 0f;
        _group.alpha = _target;
    }

    public void SetHighlighted(bool highlighted)
    {
        _target = highlighted ? 1f : 0f;
    }

    private void Update()
    {
        if (Mathf.Approximately(_group.alpha, _target))
        {
            return;
        }
        _group.alpha = Mathf.MoveTowards(_group.alpha, _target, _fadeSpeed * Time.unscaledDeltaTime);
    }
}