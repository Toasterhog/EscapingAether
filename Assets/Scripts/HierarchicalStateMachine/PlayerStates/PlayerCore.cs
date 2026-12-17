using System;
using PlayerStates;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCore : MonoBehaviour
{
    public PlayerStateRoot Root;
    [SerializeField] private Collider2D groundCheckCollider;
    [SerializeField] public Collider2D bodyCheckCollider;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask LadderLayer;

    public Rigidbody2D body;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public AudioSource audioSource;
    public PlayerAttack attackScript;
    public Health playerHealthScript;
    public CogInventory cogInventory;
    
    [HideInInspector] public bool Grounded;
    [HideInInspector] public bool LadderConnect;
    [HideInInspector] public Vector2 Velocity;
    
    [HideInInspector] public bool JumpInput;
    [HideInInspector] public bool JumpInputStart;
    [HideInInspector] public float JumpInputPerformedTime;
    [HideInInspector] public Vector2 MoveInput;
    [HideInInspector] public float Xinput;
    [HideInInspector] public bool DashInpt;
    [HideInInspector] public bool DashInptStart;
    [HideInInspector] public bool AttackInputStart;
    [HideInInspector] public bool RespawnInputStart;
    [HideInInspector] public bool HealInput;
    [HideInInspector] public int FaceDirection => spriteRenderer.flipX ? -1 : 1;
    
    void Start()
    {
        Root.Init(this);
        Root.Enter();
        Root.ChangeState(Root);
        Debug.Log("playerHealthScript" + playerHealthScript);
        playerHealthScript.DieEvent.AddListener(() => { Root.ChangeState(Root.die); });
        playerHealthScript.HurtEvent.AddListener(() => { spriteRenderer.color = Color.red; Root.hurt.HurtSound.Play(); });
        playerHealthScript.NotImmuneAnymoreEvent.AddListener(() => { spriteRenderer.color = Color.white; });
        if(Root.die.RespawnPosition.magnitude > 0.1f) Root.die.RespawnPosition = transform.position;
        
    }
    
    void Update()
    {
        Grounded = groundCheckCollider.IsTouchingLayers(groundLayer);
        LadderConnect = bodyCheckCollider.IsTouchingLayers(LadderLayer);
        Velocity = body.linearVelocity;
        Root.Process();
        Root.Transition();
        body.linearVelocity = Velocity;
        JumpInputStart = false;
        DashInptStart = false;
        AttackInputStart = false;
        RespawnInputStart = false;
    }
   

    public void OnInput(InputAction.CallbackContext inputContext)
     {
         switch (inputContext.action.name)
         {
             case "Jump":
                 if(inputContext.performed) 
                 {
                     JumpInput = true;
                     JumpInputStart = true;
                     JumpInputPerformedTime = Time.time;
                 }
                 if(inputContext.canceled) JumpInput = false;
                 break;
             case "Move":
                 MoveInput = inputContext.ReadValue<Vector2>();
                 Xinput = MoveInput.x;
                 break;
             case "Dash":
                 if(inputContext.performed)
                 {
                     DashInpt = true;
                     DashInptStart = true;
                 }
                 if(inputContext.canceled) DashInpt = false;
                 break;
             case "Attack":
                 if(inputContext.performed) AttackInputStart = true;
                 break;
             case "Respawn":
                 if(inputContext.performed) RespawnInputStart = true;
                 break;
             case "Heal":
                 if(inputContext.performed) HealInput = true;
                 if(inputContext.canceled) HealInput = false;
                 break;

         }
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

    public void FaceTowardMoveInput()
    {
        if(Xinput != 0)
        {
            spriteRenderer.flipX = Xinput < 0;
            SpriteFlipXAction?.Invoke( Xinput < 0? -1f : 1f);
        }
    }

    public event Action<float> SpriteFlipXAction;
}
