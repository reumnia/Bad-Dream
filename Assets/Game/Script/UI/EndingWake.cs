using System.Collections;
using UnityEngine;

public class EndingWake : MonoBehaviour
{
    [SerializeField] private RectTransform _lidTop;
    [SerializeField] private RectTransform _lidBottom;
    [SerializeField] private CanvasGroup _content;      // tulisan + tombol
    [SerializeField] private float _startHold = 1.5f;   // gelap dulu sebelum bangun
    [SerializeField] private float _textFade = 2f;

    // pola bangun: (target tertutup 0..1, durasi)
    private readonly Vector2[] _pattern =
    {
        new Vector2(0.6f, 0.8f),  // buka sedikit
        new Vector2(1f,   0.3f),  // tutup lagi
        new Vector2(0.3f, 0.7f),  // buka lebih lebar
        new Vector2(0.9f, 0.25f), // hampir tutup
        new Vector2(0f,   1.2f),  // terbuka penuh
    };

    private void Start()
    {
        if (_content != null)
        {
            _content.alpha = 0f;
            _content.interactable = false;
            _content.blocksRaycasts = false;
        }
        SetLids(1f);
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        yield return new WaitForSeconds(_startHold);

        float current = 1f;
        foreach (Vector2 step in _pattern)
        {
            float from = current;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / step.y;
                current = Mathf.Lerp(from, step.x, Mathf.SmoothStep(0f, 1f, t));
                SetLids(current);
                yield return null;
            }
        }
        SetLids(0f);

        if (_content == null) yield break;

        float a = 0f;
        while (a < 1f)
        {
            a += Time.deltaTime / _textFade;
            _content.alpha = a;
            yield return null;
        }
        _content.interactable = true;
        _content.blocksRaycasts = true;
    }

    private void SetLids(float closed)
    {
        bool show = closed > 0.001f;
        Apply(_lidTop, closed, show);
        Apply(_lidBottom, closed, show);
    }

    private void Apply(RectTransform lid, float closed, bool show)
    {
        if (lid == null) return;
        lid.gameObject.SetActive(show);
        Vector3 s = lid.localScale;
        s.y = closed;
        lid.localScale = s;
    }
}