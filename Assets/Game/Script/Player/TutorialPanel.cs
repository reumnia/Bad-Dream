using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class TutorialPanel : MonoBehaviour
{
    public static TutorialPanel I;

    [SerializeField] private float _fadeSpeed = 2f;
    [SerializeField] private float _showDelay = 1f;

    private CanvasGroup _group;
    private float _target;
    private float _timer;

    private void Awake()
    {
        I = this;
        _group = GetComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;
    }

    private void Update()
    {
        if (_timer < _showDelay)
        {
            _timer += Time.deltaTime;
            if (_timer >= _showDelay) _target = 1f;
        }

        _group.alpha = Mathf.MoveTowards(_group.alpha, _target, _fadeSpeed * Time.deltaTime);

        if (_target == 0f && _timer >= _showDelay && _group.alpha <= 0f)
            gameObject.SetActive(false);
    }

    public void Hide()
    {
        _timer = _showDelay;
        _target = 0f;
    }
}