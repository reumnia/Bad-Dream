using UnityEngine;

public class HandBob : MonoBehaviour
{
    public PlayerController player;
    public float amount = 0.03f;
    public float speed = 8f;

    Vector3 startPos;
    float t;

    void Start() => startPos = transform.localPosition;

    void Update()
    {
        if (player.IsMoving())
        {
            t += Time.deltaTime * speed;
            transform.localPosition = startPos + new Vector3(
                Mathf.Cos(t * 0.5f) * amount, Mathf.Abs(Mathf.Sin(t)) * amount, 0f);
        }
        else
        {
            // napas pelan saat diam
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(transform.localPosition,
                startPos + Vector3.up * Mathf.Sin(t * 1.5f) * 0.005f, Time.deltaTime * 5f);
        }
    }
}