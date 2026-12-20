using System.Collections;
using UnityEngine;

public class Jumpscare : MonoBehaviour
{
    [SerializeField] private Transform _ghost;
    [SerializeField] private AudioSource _audio;
    [SerializeField] private float _delay = 0.3f;       // jeda setelah pintu terbuka
    [SerializeField] private float _rushTime = 0.25f;   // lama hantu melesat ke kamera
    [SerializeField] private float _stopDistance = 0.6f;// jarak berhenti di depan kamera
    [SerializeField] private float _holdTime = 0.4f;    // diam di depan muka
    [SerializeField] private float _shake = 0.05f;      // goyang kamera

    private bool _done;

    public void Trigger()
    {
        if (_done) return;
        _done = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        yield return new WaitForSeconds(_delay);

        Transform cam = Camera.main.transform;
        Vector3 start = _ghost.position;
        _ghost.gameObject.SetActive(true);
        if (_audio != null) _audio.Play();

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / _rushTime;
            Vector3 target = cam.position + cam.forward * _stopDistance;
            target.y = start.y;
            _ghost.position = Vector3.Lerp(start, target, t * t); // makin cepat
            yield return null;
        }

        Vector3 camBase = cam.localPosition;
        float h = 0f;
        while (h < _holdTime)
        {
            h += Time.deltaTime;
            cam.localPosition = camBase + Random.insideUnitSphere * _shake;
            yield return null;
        }
        cam.localPosition = camBase;

        _ghost.gameObject.SetActive(false);
    }
}