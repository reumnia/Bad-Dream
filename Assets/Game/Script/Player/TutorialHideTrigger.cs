using UnityEngine;

public class TutorialHideTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (TutorialPanel.I != null) TutorialPanel.I.Hide();
        enabled = false;
    }
}