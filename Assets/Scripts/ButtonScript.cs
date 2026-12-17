using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

public class ButtonScript : MonoBehaviour
    {
    [SerializeField] private GameObject settingscontainer;
    [SerializeField] private bool settingsopen;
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
    public void SettingsPauseOpen()
        {
        if (settingsopen == false)
            {
                settingscontainer.SetActive(true);
                settingsopen = true;
            }
        else
            {
                settingscontainer.SetActive(false);
                settingsopen = false;
            }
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