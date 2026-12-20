using UnityEngine;

public class Billboard : MonoBehaviour
{
    static Transform cam; // dipakai bersama oleh semua sprite

    [Tooltip("Kemiringan sprite. 50 = seperti sebelumnya.")]
    [SerializeField] private float _tilt = 50f;

    void Start()
    {
        if (cam == null) cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector3 target = cam.position;
        target.y = transform.position.y;
        transform.LookAt(target);
        transform.Rotate(_tilt, 180f, 0f);
    }
}