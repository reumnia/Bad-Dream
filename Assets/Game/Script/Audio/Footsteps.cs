using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] _clips;
    [SerializeField] private float _stepDistance = 1.8f; // jarak antar langkah
    [SerializeField] private float _pitchRandom = 0.1f;

    private AudioSource _audio;
    private Vector3 _lastPos;
    private float _traveled;
    private int _lastIndex = -1;

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
        _lastPos = transform.position;
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        Vector3 delta = pos - _lastPos;
        delta.y = 0f;
        _lastPos = pos;

        _traveled += delta.magnitude;
        if (_traveled < _stepDistance) return;

        _traveled = 0f;
        PlayStep();
    }

    private void PlayStep()
    {
        if (_clips == null || _clips.Length == 0) return;

        int i = Random.Range(0, _clips.Length);
        if (_clips.Length > 1 && i == _lastIndex) i = (i + 1) % _clips.Length;
        _lastIndex = i;

        _audio.pitch = 1f + Random.Range(-_pitchRandom, _pitchRandom);
        _audio.PlayOneShot(_clips[i]);
    }
}