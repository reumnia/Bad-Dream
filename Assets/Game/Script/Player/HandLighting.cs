using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HandLighting : MonoBehaviour
{
    public Image handImage;
    public Transform player;

    [Header("Lampu koridor (kosongkan = cari otomatis berdasar nama)")]
    public List<Light> corridorLights = new List<Light>();
    public string autoFindName = "CorridorLight";

    [Header("Warna")]
    public Color darkColor = new Color(0.12f, 0.12f, 0.15f, 1f);
    public float lightStrength = 1f;
    public float extraRange = 1.5f;     // tambah jangkauan supaya terasa
    public bool flatDistance = true;    // abaikan tinggi lampu di plafon

    [Header("Respon kedip")]
    public float smooth = 30f;          // makin besar makin tajam kedipnya

    void Start()
    {
        if (handImage == null) handImage = GetComponent<Image>();

        if (corridorLights.Count == 0)
        {
            Light[] all = FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Light l in all)
                if (l.name.Contains(autoFindName)) corridorLights.Add(l);
        }
        Debug.Log("HandLighting: " + corridorLights.Count + " lampu koridor terdaftar");
    }

    void Update()
    {
        if (handImage == null || player == null) return;

        Color sum = darkColor;

        foreach (Light l in corridorLights)
        {
            if (l == null || !l.enabled || !l.gameObject.activeInHierarchy) continue;
            if (l.intensity <= 0f) continue;

            Vector3 a = player.position;
            Vector3 b = l.transform.position;
            if (flatDistance) { a.y = 0; b.y = 0; }

            float range = l.range + extraRange;
            float d = Vector3.Distance(a, b);
            if (d > range) continue;

            float t = 1f - d / range;
            t *= t;
            sum += l.color * l.intensity * t * lightStrength;  // intensitas live -> ikut kedip
        }

        sum.r = Mathf.Clamp01(sum.r);
        sum.g = Mathf.Clamp01(sum.g);
        sum.b = Mathf.Clamp01(sum.b);
        sum.a = 1f;

        handImage.color = Color.Lerp(handImage.color, sum, Time.deltaTime * smooth);
    }
}