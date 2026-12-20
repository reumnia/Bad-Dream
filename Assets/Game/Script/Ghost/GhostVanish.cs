using UnityEngine;

public class GhostVanish : MonoBehaviour
{
    [SerializeField] private float _vanishDistance = 6f; // hilang kalau pemain sedekat ini
    [SerializeField] private AudioSource _audio;         // opsional: bisikan/suara saat hilang

    private Transform _player;

    private void Start()
    {
        _player = Camera.main.transform;
    }

    private void Update()
    {
        Vector3 a = transform.position; a.y = 0f;
        Vector3 b = _player.position;   b.y = 0f;

        if (Vector3.Distance(a, b) <= _vanishDistance)
        {
            if (_audio != null) _audio.Play();
            gameObject.SetActive(false);
        }
    }
}