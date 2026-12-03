using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
{
        

    public void Loadscene(string sceneName)
        {
        SceneManager.LoadScene(sceneName);
        }
    public void Quit()
    {
        Application.Quit();
    }
}