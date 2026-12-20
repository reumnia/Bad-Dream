using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Header("Referensi")]
    public Transform player;

    [Header("Bob Jalan")]
    public float walkSpeedThreshold = 0.05f;
    public float bobFrequency = 6.5f;
    public float bobVertical = 0.06f;
    public float bobHorizontal = 0.04f;
    public float speedReference = 1f;
    public float tiltAmount = 1.2f;

    [Header("Idle - Napas")]
    public float breathFrequency = 1.2f;   // napas per detik (x 2π)
    public float breathAmount = 0.015f;    // naik-turun dada

    [Header("Idle - Goyang Kepala (Perlin)")]
    public float swaySpeed = 0.35f;        // kecepatan goyang
    public float swayPosAmount = 0.01f;    // geser posisi
    public float swayPitch = 0.8f;         // angguk (derajat)
    public float swayYaw = 1.0f;           // tengok kiri-kanan (derajat)
    public float swayRoll = 0.6f;          // miring (derajat)

    [Header("Transisi")]
    public float smooth = 8f;
    public float idleBlendSpeed = 2f;      // seberapa cepat idle sway muncul lagi saat berhenti

    Vector3 startLocalPos;
    Quaternion startLocalRot;
    Vector3 lastPlayerPos;
    float walkTimer;
    float idleWeight;
    float seed;

    void Start()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
        if (player == null) player = transform.root;
        lastPlayerPos = player.position;
        seed = Random. Range(0f, 100f);
    }

    void LateUpdate()
    {
        // kecepatan horizontal player
        Vector3 delta = player.position - lastPlayerPos;
        delta.y = 0f;
        float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPlayerPos = player.position;

        bool moving = speed > walkSpeedThreshold;
        idleWeight = Mathf.MoveTowards(idleWeight, moving ? 0f : 1f, Time.deltaTime * idleBlendSpeed);

        Vector3 pos = startLocalPos;
        Vector3 euler = Vector3.zero;

        // ---- bob jalan ----
        if (moving)
        {
            float f = Mathf.Clamp(speed / speedReference, 0.5f, 1.8f);
            walkTimer += Time.deltaTime * bobFrequency * f;
            pos.y += Mathf.Abs(Mathf.Sin(walkTimer)) * bobVertical * f;
            pos.x += Mathf.Cos(walkTimer) * bobHorizontal * f;
            euler.z += Mathf.Cos(walkTimer) * tiltAmount;
        }
        else
        {
            walkTimer = 0f;
        }

        // ---- idle: napas + goyang Perlin ----
        float t = Time.time;
        float breath = Mathf.Sin(t * breathFrequency * Mathf.PI * 2f * 0.25f) * breathAmount;

        float st = t * swaySpeed;
        float nx = Mathf.PerlinNoise(seed, st) * 2f - 1f;
        float ny = Mathf.PerlinNoise(seed + 10f, st) * 2f - 1f;
        float nz = Mathf.PerlinNoise(seed + 20f, st) * 2f - 1f;
        float nw = Mathf. PerlinNoise(seed + 30f, st) * 2f - 1f;

        Vector3 idlePos = new Vector3(nx * swayPosAmount, breath + ny * swayPosAmount * 0.5f, 0f);
        Vector3 idleRot = new Vector3(ny * swayPitch + breath * 20f, nx * swayYaw, nz * swayRoll + nw * 0.2f);

        pos += idlePos * idleWeight;
        euler += idleRot * idleWeight;

        transform.localPosition = Vector3.Lerp(transform.localPosition, pos, Time.deltaTime * smooth);
        Quaternion targetRot = startLocalRot * Quaternion. Euler(euler);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * smooth);
    }
}