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
    
    public float FaceDirection
    {
        get => transform.localScale.x < 0 ? -1 : 1;
        set
        {
            Vector3 t = transform.localScale;
            t.x = Mathf.Abs(t.x) * Mathf.Sign(value);
            transform.localScale = t;
        }
    }

    public virtual void Start()
    {
        healthScript ??= GetComponent<Health>();
        healthScript.HurtEvent.AddListener( () => Modulate(Color.red));
        healthScript.NotImmuneAnymoreEvent.AddListener(() => Modulate(Color.white));
        
        Root.Init(this);
        Root.Enter();
        Root.ChangeState(Root);
    }

    public virtual void Update()
    {
        Velocity = body.linearVelocity;
        Root.Process();
        Root.Transition();
        
    }

    public virtual void FixedUpdate()
    {
        body.linearVelocity = Velocity;
    }

    public virtual void Modulate(Color color)
    {
        spriteRenderer.color = color;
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


