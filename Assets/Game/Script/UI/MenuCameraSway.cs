using UnityEngine;

public class MenuCameraSway : MonoBehaviour
{
    [SerializeField] private float _posAmount = 0.03f;
    [SerializeField] private float _rotAmount = 0.6f;
    [SerializeField] private float _speed = 0.3f;

    private Vector3 _basePos;
    private Quaternion _baseRot;

    private void Start()
    {
        _basePos = transform.localPosition;
        _baseRot = transform.localRotation;
    }

    private void Update()
    {
        float t = Time.time * _speed;
        float x = Mathf.PerlinNoise(t, 0f) - 0.5f;
        float y = Mathf.PerlinNoise(0f, t) - 0.5f;

        transform.localPosition = _basePos + new Vector3(x, y, 0f) * _posAmount;
        transform.localRotation = _baseRot * Quaternion.Euler(y * _rotAmount, x * _rotAmount, 0f);
    }
}