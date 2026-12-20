using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [Header("Referensi")]
    public Light lightSource;

    [Header("Jeda Nyala")]
    public float onDelay = 0.4f;          // jeda sebelum mulai nyala
    public int startupFlickers = 3;       // berapa kali kedip saat mau nyala
    public float flickerInterval = 0.06f; // cepat kedip

    [Header("Flicker (opsional, saat menyala)")]
    public bool flicker = false;
    public float flickerChance = 0.02f;   // peluang kedip per frame

    [Header("Audio (opsional)")]
    public AudioSource clickSound;

    float baseIntensity;
    bool isOn;
    bool switching;
    Coroutine routine;

    void Start()
    {
        if (lightSource == null) lightSource = GetComponentInChildren<Light>(true);
        baseIntensity = lightSource.intensity;
        lightSource.enabled = false;
        isOn = false;
    }

    bool Ready() => HandAnim.I != null && HandAnim.I.IsReady(ItemType.Flashlight);

    public bool IsOn() => isOn;

    void Update()
    {
        // senter disimpan / ganti item → matikan
        if (!Ready())
        {
            if (isOn || switching) TurnOffImmediate();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && !switching)
        {
            if (clickSound != null) clickSound.Play();

            if (isOn) TurnOffImmediate();
            else routine = StartCoroutine(TurnOnRoutine());
        }

        // kedip acak saat sudah menyala
        if (isOn && flicker && !switching && Random.value < flickerChance)
            StartCoroutine(QuickFlicker());
    }

    IEnumerator TurnOnRoutine()
    {
        switching = true;

        yield return new WaitForSeconds(onDelay);

        for (int i = 0; i < startupFlickers; i++)
        {
            lightSource.enabled = true;
            lightSource.intensity = baseIntensity * Random.Range(0.3f, 0.8f);
            yield return new WaitForSeconds(flickerInterval);
            lightSource.enabled = false;
            yield return new WaitForSeconds(flickerInterval * Random.Range(0.8f, 2f));
        }

        lightSource.intensity = baseIntensity;
        lightSource.enabled = true;
        isOn = true;
        switching = false;
        routine = null;
    }

    IEnumerator QuickFlicker()
    {
        switching = true;
        lightSource.intensity = baseIntensity * 0.2f;
        yield return new WaitForSeconds(0.05f);
        lightSource.intensity = baseIntensity;
        switching = false;
    }

    void TurnOffImmediate()
    {
        if (routine != null) { StopCoroutine(routine); routine = null; }
        lightSource.intensity = baseIntensity;
        lightSource.enabled = false;
        isOn = false;
        switching = false;
    }
}