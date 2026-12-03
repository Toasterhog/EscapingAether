using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IHealth
{
    public int MaxHealth = 3;
    private int health;

    public UnityEvent DieEvent = new();
    public UnityEvent HurtEvent = new();
    public event Action HurtAction;
    public event Action DieAction;

    public bool Immune { get; set; }

    public void TakeDamage(int damage)
    {
        if (!Immune)
        {
            if(damage <= 0) Debug.LogWarning("taking negative or zero damage?!");
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                //Debug.Log("die event should invoke here");
                DieEvent.Invoke();
                DieAction.Invoke();
            }
            else
            {
                Immune = true;
                //Debug.Log("hurt event should invoke here");
                HurtEvent.Invoke();
                HurtAction.Invoke();
            }
        }
    }
    public void Heal(int heal)
    {
        if (heal > 0)
        {
            health = Mathf.Min(MaxHealth, health + heal);
        }
        else Debug.LogWarning("healing negative or zero amount?!");
    }
    void Start()
    {
        health = MaxHealth;
        HurtEvent = new UnityEvent();
    }
}
