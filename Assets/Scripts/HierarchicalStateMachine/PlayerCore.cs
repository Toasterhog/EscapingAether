using PlayerStates;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCore : MonoBehaviour
{
    [Header("assignement/internal use")]
    public PlayerStateRoot Root;
    [SerializeField] private Collider2D groundCheckCollider;
    private LayerMask groundLayer;
    [SerializeField] private Collider2D generalCheckCollider;
    private LayerMask stairLayer;
    
    public Rigidbody2D body;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    
    public bool JumpInput;
    public bool Grounded;
    public bool LookingRight;
    public Vector2 MoveInput;
    public float Xinput;
    public Vector2 Velocity;
    public bool StairConnect;
    void Start()
    {
        groundLayer = LayerMask.GetMask("Ground");
        stairLayer = LayerMask.GetMask("Stair");
        Root.Init(this);
        Root.Enter();
        Root.ChangeState(Root);
    }

    void Update()
    {
        Grounded = groundCheckCollider.IsTouchingLayers(groundLayer);
        StairConnect = generalCheckCollider.IsTouchingLayers(stairLayer);
        if (StairConnect) Debug.Log("Stair");
        Velocity = body.linearVelocity;
        Root.Process();
        Root.TransitionChainFunc();
        body.linearVelocity = Velocity;
    }
   

    public void OnInput(InputAction.CallbackContext inputContext)
     {
         switch (inputContext.action.name)
         {
             case "Jump":
                 if(inputContext.performed) JumpInput = true;
                 if(inputContext.canceled) JumpInput = false;
                 break;
             case "Move":
                 MoveInput = inputContext.ReadValue<Vector2>();
                 Xinput = MoveInput.x;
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
        if(Xinput != 0) spriteRenderer.flipX = Xinput < 0;
    }
}
