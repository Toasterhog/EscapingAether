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
    public UnityEvent HealEvent = new();
    public UnityEvent<int> HealthAmountEvent = new(); //for HUD
    public event Action HurtAction;
    public event Action DieAction;

    public bool Immune { get; set; }
    public SimpleTimer timer;

    public void TakeDamage(int damage)
    {
        if (!Immune && health > 0)
        {
            if(damage <= 0) Debug.LogWarning("taking negative or zero damage?!");
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                DieEvent.Invoke();
                DieAction.Invoke();
                HealthAmountEvent.Invoke(health);
            }
            else
            {
                Immune = true;
                HurtEvent.Invoke();
                HurtAction.Invoke();
                HealthAmountEvent.Invoke(health);
                timer.StartTimer(ImmuneDuration);
            }
        }
    }
    public void Heal(int heal = 1)
    {
        if (heal > 0)
        {
            health = Mathf.Min(MaxHealth, health + heal);
            HealEvent?.Invoke();
            HealthAmountEvent.Invoke(health);
        }
        else Debug.LogWarning("healing negative or zero amount?!");
    }

    public bool CanHeal(int amount = 1)
    {
        return health + amount <= MaxHealth;
    }
    void Start()
    {
        health = MaxHealth;
        timer = gameObject.AddComponent<SimpleTimer>();
        timer.TimeOutAction += () => Immune = false;
        HealthAmountEvent.Invoke(health);
    }
}
