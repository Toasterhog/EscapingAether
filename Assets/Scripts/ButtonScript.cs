using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ButtonScript : MonoBehaviour
    {
    public void Loadscene(string sceneName)
        {
            StartCoroutine(Delay(sceneName));
        }
        IEnumerator Delay(string sceneName)
        { 
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(sceneName);
        }
        public void PauseLoadscene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    public void Quit()
        {
        StartCoroutine(Delay());
        }
    IEnumerator Delay()
        {
        yield return new WaitForSeconds(0.3f);
        Application.Quit();
        }
    }