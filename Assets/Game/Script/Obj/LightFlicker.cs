using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 0.3f;
    public float maxIntensity = 1.5f;
    [Range(0, 1)] public float offChance = 0.1f;
    public float minDelay = 0.05f;
    public float maxDelay = 0.4f;

    Light lt;
    float timer;

    void Start() { lt = GetComponent<Light>(); }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        lt.intensity = Random.value < offChance ? 0f : Random.Range(minIntensity, maxIntensity);
        timer = Random.Range(minDelay, maxDelay);
    }
}