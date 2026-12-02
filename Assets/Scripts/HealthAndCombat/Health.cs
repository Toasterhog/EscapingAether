using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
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
            Debug.Log("taking damage");
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                DieEvent?.Invoke();
            }
            else
            {
                SetImmune(ImmuneDuration);
                HurtEvent?.Invoke();
            }
        }
    }
    void Start()
    {
        health = MaxHealth;
    }
}
