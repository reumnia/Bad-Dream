using UnityEngine;

public class LoopManager : MonoBehaviour
{
    public CharacterController player;
    public Transform startPoint;
    public GameObject[] loopContents;
    public Light[] corridorLights;
    public Flashlight flashlight;
    public AudioSource knockSound;

    int loop = 0;

    void Start() => ApplyLoop();

    public void NextLoop()
    {
        if (loop >= loopContents.Length - 1) return;

    player.enabled = false;
    player.transform.SetPositionAndRotation(startPoint.position, startPoint.rotation);
    Physics.SyncTransforms();
    player.enabled = true;

    loop++;
    ApplyLoop();
    }

    void ApplyLoop()
    {
        for (int i = 0; i < loopContents.Length; i++)
            loopContents[i].SetActive(i == loop);

        if (loop == 1 && knockSound) knockSound.Play();

        bool lightsOn = loop < 2;
        foreach (var l in corridorLights) l.enabled = lightsOn;

        flashlight.flicker = loop >= 2;
    }
}