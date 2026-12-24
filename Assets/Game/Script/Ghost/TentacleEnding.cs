using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TentacleEnding : MonoBehaviour
{
    [Header("Tentakel di pintu (Quad)")]
    [SerializeField] private MeshRenderer _worldQuad;
    [SerializeField] private Sprite[] _emergeFrames;
    [SerializeField] private int _loopFrom = 0;

    [Header("Overlay layar (UI)")]
    [SerializeField] private Image _grabImage;
    [SerializeField] private Sprite[] _grabFrames;
    [SerializeField] private Sprite[] _pulseFrames;
    [SerializeField] private float _pulseFps = 6f;
    [SerializeField] private Image _black;

    [Header("Tangan FPS (isi salah satu)")]
    [SerializeField] private Image _handImage;
    [SerializeField] private SpriteRenderer _handSprite;
    [SerializeField] private Sprite[] _handGrabFrames;
    [SerializeField] private Sprite[] _handStruggleFrames;
    [SerializeField] private float _struggleFps = 12f;

    [Header("Player")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _pullTarget;
    [SerializeField] private Behaviour[] _disableOnGrab;

    [Header("Kamera")]
    [SerializeField] private float _lookTime = 0.3f;
    [SerializeField] private bool _levelLook = true;

    [Header("Suara")]
    [SerializeField] private AudioSource _audio;
    [SerializeField] private AudioClip _emergeSfx;
    [SerializeField] private AudioClip _grabSfx;
    [SerializeField] private AudioClip _pullSfx;

    [Header("Timing")]
    [SerializeField] private float _fps = 12f;
    [SerializeField] private float _startDelay = 0.5f;
    [SerializeField] private float _grabDelay = 2f;
    [SerializeField] private float _pullTime = 1.5f;
    [SerializeField] private float _shake = 0.08f;
    [SerializeField] private float _blackFade = 0.3f;
    [SerializeField] private float _blackHold = 1f;
    [SerializeField] private string _endScene = "Ending";

    private MaterialPropertyBlock _mpb;
    private bool _done;
    private Transform _cam;

    private void Awake()
    {
        if (_worldQuad != null) _worldQuad.gameObject.SetActive(false);
        if (_grabImage != null) _grabImage.gameObject.SetActive(false);
        if (_black != null) SetAlpha(_black, 0f);
    }

    public void Trigger()
    {
        if (_done) return;
        _done = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        float frame = 1f / _fps;
        _cam = Camera.main.transform;

        yield return new WaitForSeconds(_startDelay);

        // 1. emerge looping
        if (_worldQuad != null && _emergeFrames.Length > 0)
        {
            _worldQuad.gameObject.SetActive(true);
            PlaySfx(_emergeSfx);
            StartCoroutine(EmergeLoop(frame));
        }

        yield return new WaitForSeconds(_grabDelay);

        // 2. mencengkram
        foreach (Behaviour b in _disableOnGrab) if (b != null) b.enabled = false;
        CharacterController cc = _player != null ? _player.GetComponent<CharacterController>() : null;
        if (cc != null) cc.enabled = false;

        if (_pullTarget != null) StartCoroutine(LookLock());

        PlaySfx(_grabSfx);
        if (_grabImage != null) _grabImage.gameObject.SetActive(true);

        int grabCount = Mathf.Max(_grabFrames.Length, _handGrabFrames.Length);
        for (int i = 0; i < grabCount; i++)
        {
            if (_grabImage != null && i < _grabFrames.Length) _grabImage.sprite = _grabFrames[i];
            if (i < _handGrabFrames.Length) SetHand(_handGrabFrames[i]);
            yield return new WaitForSeconds(frame);
        }

        if (_grabImage != null && _pulseFrames.Length > 0) StartCoroutine(PulseLoop());
        if (_handStruggleFrames.Length > 0) StartCoroutine(StruggleLoop());

        // 3. ditarik
        PlaySfx(_pullSfx);
        Vector3 camBase = _cam.localPosition;
        Vector3 start = _player != null ? _player.position : Vector3.zero;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / _pullTime;
            float e = t * t;

            if (_player != null && _pullTarget != null)
            {
                Vector3 target = _pullTarget.position;
                target.y = start.y;
                _player.position = Vector3.Lerp(start, target, e);
            }

            _cam.localPosition = camBase + Random.insideUnitSphere * _shake * (0.5f + e);

            if (_black != null && t > 0.8f) SetAlpha(_black, (t - 0.8f) / 0.2f);
            yield return null;
        }

        _cam.localPosition = camBase;

        // 4. hitam lalu tamat
        if (_black != null)
        {
            float a = _black.color.a;
            while (a < 1f)
            {
                a += Time.deltaTime / _blackFade;
                SetAlpha(_black, a);
                yield return null;
            }
        }
        if (_audio != null) _audio. Stop();

        yield return new WaitForSeconds(_blackHold);
        SceneManager.LoadScene(_endScene);
    }

    private Quaternion TargetLook()
    {
        Vector3 dir = _pullTarget.position - _cam.position;
        if (_levelLook) dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return _cam.rotation;
        return Quaternion.LookRotation(dir);
    }

    private IEnumerator LookLock()
    {
        Quaternion from = _cam.rotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, _lookTime);
            _cam.rotation = Quaternion.Slerp(from, TargetLook(), Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        while (true)
        {
            _cam.rotation = TargetLook();
            yield return null;
        }
    }

    private IEnumerator EmergeLoop(float frame)
    {
        int i = 0;
        int loopStart = Mathf.Clamp(_loopFrom, 0, _emergeFrames.Length - 1);
        while (true)
        {
            SetWorldSprite(_emergeFrames[i]);
            i++;
            if (i >= _emergeFrames.Length) i = loopStart;
            yield return new WaitForSeconds(frame);
        }
    }

    private IEnumerator PulseLoop()
    {
        int i = 0;
        while (true)
        {
            _grabImage.sprite = _pulseFrames[i];
            i = (i + 1) % _pulseFrames.Length;
            yield return new WaitForSeconds(1f / _pulseFps);
        }
    }

    private IEnumerator StruggleLoop()
    {
        int i = 0;
        while (true)
        {
            SetHand(_handStruggleFrames[i]);
            i = (i + 1) % _handStruggleFrames.Length;
            yield return new WaitForSeconds(1f / _struggleFps);
        }
    }

    private void SetHand(Sprite s)
    {
        if (s == null) return;
        if (_handImage != null) _handImage.sprite = s;
        if (_handSprite != null) _handSprite.sprite = s;
    }

    private void SetWorldSprite(Sprite s)
    {
        if (s == null) return;
        if (_mpb == null) _mpb = new MaterialPropertyBlock();
        _worldQuad.GetPropertyBlock(_mpb);
        _mpb.SetTexture("_BaseMap", s.texture);
        _worldQuad.SetPropertyBlock(_mpb);
    }

    private void PlaySfx(AudioClip c)
    {
        if (_audio != null && c != null) _audio.PlayOneShot(c);
    }

    private void SetAlpha(Image img, float a)
    {
        Color c = img.color;
        c.a = Mathf.Clamp01(a);
        img.color = c;
    }
}