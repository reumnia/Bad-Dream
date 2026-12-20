using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private bool _showCursor = false;   // centang di scene menu/ending
    [SerializeField] private string _triggerScene = "";  // isi kalau dipakai sebagai trigger

    private void Start()
    {
        Cursor.lockState = _showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _showCursor;
    }

    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerScene == "") return;
        if (other.CompareTag("Player")) Load(_triggerScene);
    }
}