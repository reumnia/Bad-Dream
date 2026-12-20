using UnityEngine;

[RequireComponent(typeof(Light))]
public class CeilingLamp : MonoBehaviour
{
    [SerializeField] private GameObject _visualPrefab;
    [SerializeField] private Vector3 _offset = new Vector3(0f, 0.2f, 0f);
    [SerializeField] private Sprite _onSprite;
    [SerializeField] private Sprite _offSprite;
    [SerializeField] private float _offBelow = 0.5f; // intensity di bawah ini = sprite off

    private Light _light;
    private MeshRenderer _visual;
    private AudioSource _buzz;
    private MaterialPropertyBlock _mpb;
    private bool _lastOn;
    private bool _initialized;

    private void Awake()
    {
        _light = GetComponent<Light>();

        if (_visualPrefab != null)
        {
            GameObject v = Instantiate(_visualPrefab, transform);
            v.transform.localPosition = _offset;
            _visual = v.GetComponent<MeshRenderer>();
            _buzz = v.GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        bool on = _light.enabled
                  && gameObject.activeInHierarchy
                  && _light.intensity >= _offBelow;

        if (_initialized && on == _lastOn) return;

        _initialized = true;
        _lastOn = on;
        SetSprite(on ? _onSprite : _offSprite);
        SetBuzz(on);
    }

    private void SetSprite(Sprite s)
    {
        if (s == null || _visual == null) return;
        if (_mpb == null) _mpb = new MaterialPropertyBlock();

        _visual.GetPropertyBlock(_mpb);
        _mpb.SetTexture("_BaseMap", s.texture);
        _visual.SetPropertyBlock(_mpb);
    }

    private void SetBuzz(bool on)
    {
        if (_buzz == null) return;

        if (on && !_buzz.isPlaying) _buzz.Play();
        else if (!on && _buzz.isPlaying) _buzz.Stop();
    }
}