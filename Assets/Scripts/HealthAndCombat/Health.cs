using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IHealth
{
    public int MaxHealth = 3;
    public float ImmuneDuration = 0.25f;
    
    private int health;
    private float immuneUntill = 0f;

    public UnityEvent DieEvent;
    public UnityEvent HurtEvent;

    private bool CanTakeDamage()
    {
        return immuneUntill < Time.time;
    }

    private void SetImmune(float duration)
    {
        immuneUntill = Time.time + duration;
    }

    public void TakeDamage(int damage)
    {
        if (CanTakeDamage())
        {
            if(damage <= 0) Debug.LogWarning("taking negative or zero damage?!");
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                DieEvent?.Invoke();
                Debug.Log("enemy hurt");
            }
            else
            {
                SetImmune(ImmuneDuration);
                HurtEvent?.Invoke();
                Debug.Log("enemy hurt");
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
    }
}
