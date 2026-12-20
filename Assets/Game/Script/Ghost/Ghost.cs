using UnityEngine;

public class Ghost : MonoBehaviour
{
    public enum Mode { Vanish, Chase }
    public Mode mode = Mode.Vanish;
    public Transform player;
    public float vanishDistance = 6f;
    public float chaseSpeed = 1.5f;
    public float catchDistance = 1.2f;
    public Jumpscare jumpscare;

    float sqrVanish, sqrCatch;

    void Start()
    {
        sqrVanish = vanishDistance * vanishDistance;   // pakai sqrMagnitude = lebih cepat
        sqrCatch = catchDistance * catchDistance;
    }

    void Update()
    {
        Vector3 diff = player.position - transform.position;
        diff.y = 0f;
        float sqrDist = diff.sqrMagnitude;

        if (mode == Mode.Vanish)
        {
            if (sqrDist < sqrVanish) gameObject.SetActive(false);
        }
        else
        {
            transform.position += diff.normalized * chaseSpeed * Time.deltaTime;
            if (sqrDist < sqrCatch)
            {
                jumpscare.Trigger();
                enabled = false;
            }
        }
    }
}