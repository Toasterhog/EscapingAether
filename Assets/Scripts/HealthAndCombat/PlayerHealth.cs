using System;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IHealth
{
    public int MaxHealth = 3;
    private int health;
    public float ImmuneDuration = 0.75f;
    
    public UnityEvent DieEvent = new();
    public UnityEvent HurtEvent = new();
    public event Action HurtAction;
    public event Action DieAction;

    public bool Immune { get; set; }
    public SimpleTimer timer;

    public void TakeDamage(int damage)
    {
        if (!Immune)
        {
            if(damage <= 0) Debug.LogWarning("taking negative or zero damage?!");
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                DieEvent.Invoke();
                DieAction.Invoke();
            }
            else
            {
                Immune = true;
                HurtEvent.Invoke();
                HurtAction.Invoke();
                timer.StartTimer(ImmuneDuration);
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
        timer = gameObject.AddComponent<SimpleTimer>();
        timer.TimeOutAction += () => Immune = false;
    }
}
