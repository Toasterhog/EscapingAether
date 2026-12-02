using UnityEngine;
using UnityEngine.Events;

public class HealthPlayerTemp : MonoBehaviour, IHealth
{
    public int MaxHealth = 3;
    private int health;

    public UnityEvent DieEvent;
    public UnityEvent HurtEvent;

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
                DieEvent?.Invoke();
            }
            else
            {
                Immune = true;
                HurtEvent?.Invoke();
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
