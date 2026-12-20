using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyeBlink : MonoBehaviour
{
    public static EyeBlink I;

    [SerializeField] private RectTransform _lidTop;
    [SerializeField] private RectTransform _lidBottom;

    [Header("Tepi lembut")]
    [SerializeField, Range(0.01f, 0.6f)] private float _softness = 0.3f;

    [Header("Tutup")]
    [SerializeField] private float _closeTime = 1.2f;
    [SerializeField] private float _holdTime = 1f;

    [Header("Kedutan saat bangun")]
    [SerializeField] private bool _useFlutter = true;
    [SerializeField, Range(0f, 1f)] private float _flutterOpenAmount = 0.35f;
    [SerializeField] private float _flutterTime = 0.35f;
    [SerializeField] private float _flutterPause = 0.25f;

    [Header("Buka")]
    [SerializeField] private float _openTime = 1.8f;

    [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public bool IsBusy { get; private set; }

    private void Awake()
    {
        I = this;

        var rt = (RectTransform)transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // seberapa jauh kelopak melewati tengah, supaya gradasi tidak bolong saat tertutup
        float overlap = 0.5f * _softness / (1f - _softness);

        SetupLid(_lidTop, true, overlap);
        SetupLid(_lidBottom, false, overlap);
        SetLids(0f);
    }

    private void SetupLid(RectTransform lid, bool top, float overlap)
    {
        lid.anchorMin = new Vector2(0f, top ? 0.5f - overlap : 0f);
        lid.anchorMax = new Vector2(1f, top ? 1f : 0.5f + overlap);
        lid.pivot = new Vector2(0.5f, top ? 1f : 0f);
        lid.offsetMin = Vector2.zero;
        lid.offsetMax = Vector2.zero;

        var img = lid.GetComponent<Image>();
        img.sprite = MakeGradient(top);
        img.type = Image.Type.Simple;
        img.color = Color.black;
        img.raycastTarget = false;
    }

    // Gradasi: pekat di tepi layar, memudar di tepi kelopak
    private Sprite MakeGradient(bool top)
    {
        const int h = 256;
        var tex = new Texture2D(1, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < h; y++)
        {
            float v = y / (h - 1f);           // 0 = bawah, 1 = atas
            float d = top ? v : 1f - v;        // jarak dari tepi lembut
            float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(d / _softness));
            tex.SetPixel(0, y, new Color(1f, 1f, 1f, a));
        }
        tex. Apply();

        return Sprite.Create(tex, new Rect(0, 0, 1, h), new Vector2(0.5f, 0.5f));
    }

    public void Blink(Action onClosed)
    {
        if (IsBusy) return;
        StartCoroutine(BlinkRoutine(onClosed));
    }

    private IEnumerator BlinkRoutine(Action onClosed)
    {
        IsBusy = true;

        yield return Animate(0f, 1f, _closeTime);
        onClosed?.Invoke();
        yield return new WaitForSeconds(_holdTime);

        if (_useFlutter)
        {
            float half = 1f - _flutterOpenAmount;
            yield return Animate(1f, half, _flutterTime);
            yield return Animate(half, 1f, _flutterTime * 0.7f);
            yield return new WaitForSeconds(_flutterPause);
        }

        yield return Animate(1f, 0f, _openTime);

        IsBusy = false;
    }

    private IEnumerator Animate(float from, float to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            SetLids(Mathf.Lerp(from, to, _curve.Evaluate(Mathf.Clamp01(t / time))));
            yield return null;
        }
        SetLids(to);
    }

    // 0 = mata terbuka, 1 = tertutup
    private void SetLids(float closed)
    {
        bool show = closed > 0.001f;
        _lidTop.gameObject.SetActive(show);
        _lidBottom.gameObject.SetActive(show);
        _lidTop.localScale = new Vector3(1f, closed, 1f);
        _lidBottom.localScale = new Vector3(1f, closed, 1f);
    }
}