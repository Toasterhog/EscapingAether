using System;
using UnityEngine;
using UnityEngine.Events;

public class CogInventory : MonoBehaviour
{
    private int numCogs;
    public Vector2 ThrowVelocity = new Vector2(7, 2);
    [SerializeField] private int maxNumCogPickedUp;
    [SerializeField] private GameObject cogPrefab;
    [SerializeField] private AudioSource PickUpSound;
    [SerializeField] private AudioSource ThrowSound;
    public UnityEvent<int> AmountChangeEvent;
    public int NumCogs => numCogs;
    
    public void AddCogg()
    {
        numCogs += 1;
        PickUpSound.Play();
        AmountChangeEvent.Invoke(numCogs);
    }

    public bool CanPickUpCog()
    {
        return numCogs < maxNumCogPickedUp;
    }

    public void RemoveCog()
    {
        numCogs = Mathf.Max(numCogs - 1, 0);
        AmountChangeEvent.Invoke(numCogs);
        Debug.Log("Cog Removed"+ numCogs);
    }

    public bool ThrowCog(bool left)
    {
        if (numCogs <= 0) return false;
        RemoveCog();
        ThrowSound.Play();
        GameObject cogPrefab = GetCogObject();
        Vector2 velocity = new Vector2((left ? -1 : 1), 1) * ThrowVelocity;
        cogPrefab.GetComponent<Rigidbody2D>().linearVelocity = velocity;
        cogPrefab.transform.position = transform.position + Vector3.right * (left ? -1 : 1);
        cogPrefab.SetActive(true);
        return true;
    }

    private GameObject GetCogObject()
    {
        return Instantiate(cogPrefab);
    }

    private void Start()
    {
        AmountChangeEvent.Invoke(numCogs);
    }
}
