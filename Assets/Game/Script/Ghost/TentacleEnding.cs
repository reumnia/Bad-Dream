using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TentacleEnding : MonoBehaviour
{
    [Header("Tentakel di pintu (Quad)")]
    [SerializeField] private MeshRenderer _worldQuad;
    [SerializeField] private Sprite[] _emergeFrames;

    [Header("Overlay layar (UI)")]
    [SerializeField] private Image _grabImage;
    [SerializeField] private Sprite[] _grabFrames;
    [SerializeField] private Sprite[] _pulseFrames;
    [SerializeField] private Image _black;

    [Header("Tangan FPS (isi salah satu)")]
    [SerializeField] private Image _handImage;
    [SerializeField] private SpriteRenderer _handSprite;
    [SerializeField] private Sprite[] _handGrabFrames;
    [SerializeField] private Sprite[] _handStruggleFrames;

    [Header("Player")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _pullTarget;
    [SerializeField] private Behaviour[] _disableOnGrab;

    [Header("Suara")]
    [SerializeField] private AudioSource _audio;
    [SerializeField] private AudioClip _emergeSfx;
    [SerializeField] private AudioClip _grabSfx;
    [SerializeField] private AudioClip _pullSfx;

    [Header("Timing")]
    [SerializeField] private float _fps = 12f;
    [SerializeField] private float _startDelay = 0.5f;
    [SerializeField] private float _holdBeforeGrab = 0.6f;
    [SerializeField] private float _pullTime = 1.5f;
    [SerializeField] private float _shake = 0.08f;
    [SerializeField] private float _blackFade = 0.3f;
    [SerializeField] private float _blackHold = 1f;
    [SerializeField] private string _endScene = "Ending";

    private MaterialPropertyBlock _mpb;
    private bool _done;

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
        Transform cam = Camera.main.transform;

        yield return new WaitForSeconds(_startDelay);

        // 1. tentakel keluar dari pintu
        if (_worldQuad != null && _emergeFrames.Length > 0)
        {
            _worldQuad.gameObject.SetActive(true);
            PlaySfx(_emergeSfx);
            foreach (Sprite s in _emergeFrames)
            {
                SetWorldSprite(s);
                yield return new WaitForSeconds(frame);
            }
        }

        yield return new WaitForSeconds(_holdBeforeGrab);

        // 2. mencengkram
        foreach (Behaviour b in _disableOnGrab) if (b != null) b.enabled = false;
        CharacterController cc = _player != null ? _player.GetComponent<CharacterController>() : null;
        if (cc != null) cc.enabled = false;

        PlaySfx(_grabSfx);
        if (_grabImage != null) _grabImage.gameObject.SetActive(true);

        int grabCount = Mathf.Max(_grabFrames.Length, _handGrabFrames.Length);
        for (int i = 0; i < grabCount; i++)
        {
            if (_grabImage != null && i < _grabFrames. Length) _grabImage.sprite = _grabFrames[i];
            if (i < _handGrabFrames.Length) SetHand(_handGrabFrames[i]);
            yield return new WaitForSeconds(frame);
        }

        // 3. ditarik ke pintu
        PlaySfx(_pullSfx);
        Vector3 camBase = cam.localPosition;
        Vector3 start = _player != null ? _player.position : Vector3.zero;
        float t = 0f, pulseTimer = 0f, handTimer = 0f;
        int pulseIndex = 0, handIndex = 0;

        while (t < 1f)
        {
            t += Time.deltaTime / _pullTime;
            float e = t * t;

            if (_player != null && _pullTarget != null)
            {
                Vector3 target = _pullTarget.position;
                target.y = start.y;
                _player.position = Vector3.Lerp(start, target, e);

                Quaternion look = Quaternion.LookRotation(_pullTarget.position - cam.position);
                cam.rotation = Quaternion.Slerp(cam.rotation, look, Time.deltaTime * 6f);
            }

            cam.localPosition = camBase + Random.insideUnitSphere * _shake * (0.5f + e);

            pulseTimer += Time.deltaTime;
            if (_grabImage != null && _pulseFrames.Length > 0 && pulseTimer >= frame * 2f)
            {
                pulseTimer = 0f;
                pulseIndex = (pulseIndex + 1) % _pulseFrames.Length;
                _grabImage.sprite = _pulseFrames[pulseIndex];
            }

            handTimer += Time.deltaTime;
            if (_handStruggleFrames.Length > 0 && handTimer >= frame)
            {
                handTimer = 0f;
                handIndex = (handIndex + 1) % _handStruggleFrames.Length;
                SetHand(_handStruggleFrames[handIndex]);
            }

            if (_black != null && t > 0.8f) SetAlpha(_black, (t - 0.8f) / 0.2f);
            yield return null;
        }

        cam.localPosition = camBase;

        // 4. layar hitam lalu tamat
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
        if (_audio != null) _audio.Stop();

        yield return new WaitForSeconds(_blackHold);
        SceneManager.LoadScene(_endScene);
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
        _mpb. SetTexture("_BaseMap", s.texture);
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