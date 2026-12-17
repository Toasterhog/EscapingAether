
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public GameObject dialogueObject;

    private InputSystem_Actions controls;
    private InputAction Interact;

    private bool playerNearby;

    private void Awake()
    {
        controls = new InputSystem_Actions();
        Interact = controls.Player.Interact;
    }

    private void OnEnable()
    {
        Interact.Enable();
    }

    private void OnDisable()
    {
        Interact.Disable();
    }

    private void Update()
    {
        if (playerNearby && Interact.WasPressedThisFrame())
        {
            dialogueObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
