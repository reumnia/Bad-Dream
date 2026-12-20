using UnityEngine;
using UnityEngine.Events;

public class LoopDoor : MonoBehaviour
{
    [SerializeField] private bool _autoActive = true;
    [SerializeField] private string _tag = "Player";
    [SerializeField] private bool _isOneTime;
    [SerializeField] private bool _useBlink = true;

    public UnityEvent OnTrigger;
    private bool _isActive;

    private void Awake()
    {
        _isActive = _autoActive;
    }

    public void SetActive(bool value)
    {
        _isActive = value;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(_tag) || !_isActive) return;

        if (_useBlink && EyeBlink.I != null)
        {
            if (EyeBlink. I.IsBusy) return;
            _isActive = false;

            var pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.canMove = false;

            EyeBlink.I.Blink(() =>
            {
                OnTrigger?.Invoke();
                if (pc != null) pc.canMove = true;

                if (_isOneTime) Destroy(gameObject);
                else _isActive = true;
            });
        }
        else
        {
            OnTrigger?.Invoke();
            if (_isOneTime) Destroy(gameObject);
        }
    }
}