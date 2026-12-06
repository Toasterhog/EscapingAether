using EnemyStates;
using UnityEngine;



    public class EnemyCore<RootType> : MonoBehaviour where RootType : State
{
    public RootType Root;
    
    public Rigidbody2D body;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public EnemyAttack attackScript;
    public Health healthScript;
    
    [HideInInspector] public Vector2 Velocity;
    
    public virtual void Start()
    {
        Root.Init(this);
        Root.Enter();
        Root.ChangeState(Root);
    }

    public virtual void Update()
    {
        Velocity = body.linearVelocity;
        Root.Process();
        Root.Transition();
        body.linearVelocity = Velocity;
    }
   

    public void ApplyMoeveX(float velocityTarget, float acceleration = 60f) =>
        ApplyMoeveX(velocityTarget, acceleration, acceleration, acceleration);
    public void ApplyMoeveX(float velocityTarget, float acceleration, float turnAroundAcceleration, float friction)
    {
        if (velocityTarget > 0)
        {
            if (Velocity.x >= velocityTarget) return;
            if(Velocity.x >= 0) Velocity.x =  Mathf.Min(Velocity.x + acceleration * Time.deltaTime, velocityTarget);
            else Velocity.x = Mathf.Min(Velocity.x + turnAroundAcceleration * Time.deltaTime, velocityTarget);
        }
        else if (velocityTarget < 0)
        {
            if (Velocity.x <= velocityTarget) return;
            if(Velocity.x <= 0) Velocity.x =  Mathf.Max(Velocity.x - acceleration * Time.deltaTime, velocityTarget);
            else Velocity.x = Mathf.Max(Velocity.x - turnAroundAcceleration * Time.deltaTime, velocityTarget);
        }
        else
        {
            if(Velocity.x > 0) Velocity.x = Mathf.Max(0,  Velocity.x - friction * Time.deltaTime);
            else if(Velocity.x < 0) Velocity.x = Mathf.Min(0,  Velocity.x + friction * Time.deltaTime);
        }
    }
    
}


