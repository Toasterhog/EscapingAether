using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class Pausing : MonoBehaviour
{
    private InputSystem_Actions controls;
    private InputAction Pause;

    [SerializeField] private GameObject Pausecontainer;
    [SerializeField] private bool ispaused;

    private void Awake()
    {
        controls = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        Pause = controls.Menu.Pause;
        Pause.Enable();
        Pause.performed += Menu;
    }
    private void OnDisable()
    {
        Pause.Disable();   
    }

    void Menu(InputAction.CallbackContext context)
    {
        ispaused = !ispaused;

        if (ispaused)
        {
            ActivateMenu();
        }
        else
        {
            DeactivateMenu();
        }
    }

    void ActivateMenu()
    {
        Time.timeScale = 0;
        Pausecontainer.SetActive(true);
    }
    public void DeactivateMenu()
    {
        Time.timeScale = 1;
        Pausecontainer.SetActive(false);
        ispaused = false;  
    }

}
