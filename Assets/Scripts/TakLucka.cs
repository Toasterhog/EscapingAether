using UnityEngine;
using UnityEngine.SceneManagement;

public class TakLucka : MonoBehaviour
{
    public string SceneName;
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (SceneName is null || SceneName.Length == 0)
            {
                Debug.LogWarning("Inget scenenamn angivet för taklucka!");
                return;
            }
            LoadScene(SceneName);
        }
    }
    
}
