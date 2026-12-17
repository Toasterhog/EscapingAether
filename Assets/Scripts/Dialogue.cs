
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class Dialogue : MonoBehaviour
{
    private InputSystem_Actions controls;
    private InputAction Interact;

    public TextMeshProUGUI textcomponent;
    public string[] lines;
    public float textspeed;

    private int index;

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

    void Start()
    {
        textcomponent.text = string.Empty;
        StartDialogue();
    }

    private void Update()
    {
        if (Interact.WasPressedThisFrame())
        {
            if (textcomponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textcomponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textcomponent.text += c;
            yield return new WaitForSeconds(textspeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textcomponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
