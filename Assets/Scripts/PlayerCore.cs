using PlayerStates;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCore : MonoBehaviour
{
    [Header("assignement/internal use")]
    public State Root;
    [SerializeField] private Collider2D groundCheckCollider;
    private LayerMask groundLayer;
    public Rigidbody2D body;
    public SpriteRenderer spriteRenderer;
    public bool JumpInput;
    public bool Grounded;
    public bool LookingRight;
    public Vector2 MoveInput;
    public float Xinput;
    public Vector2 Velocity;
    
    void Start()
    {
        Debug.Log("start executed on playermovement : MONO");
        groundLayer = LayerMask.GetMask("ground");
        Root.Init(this);
        Root.Enter();
        Root.ChangeState(Root);
    }

    void Update()
    {
        Grounded = groundCheckCollider.IsTouchingLayers(groundLayer);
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
         //Debug.Log("Input Performed! " + inputContext);
     }
}
/////////////////////
/// ////////////////
/// /////////////////

// public class TestTempPlayerMovement : Core
// {
//     [SerializeField] private Collider2D groundCheckCollider;
//     [SerializeField] private Rigidbody2D body;
//     [SerializeField] private SpriteRenderer spriteRenderer;
//     private LayerMask groundLayer;
//     public bool jumpInput;
//     public bool grounded;
//     public bool lookingRight;
//     public Vector2 moveInput;
//     public float Xinput;
//     protected override void OnStart()
//     {
//         groundLayer = LayerMask.GetMask("ground");
//         Debug.Log("start executed on playermovement : core");
//     }
//
//     protected override void OnUpdate()
//     {
//         grounded = groundCheckCollider.IsTouchingLayers(groundLayer);
//         Vector2 velocity = body.linearVelocity;
//         
//         if (Mathf.Abs(Xinput) > 0.1f)
//         {
//             velocity.x += Xinput;
//         }
//         if(jumpInput)
//         
//     }
//    
//
//     public void OnInput(InputAction.CallbackContext inputContext)
//     {
//         switch (inputContext.action.name)
//         {
//             case "Jump":
//                 if(inputContext.performed) jumpInput = true;
//                 if(inputContext.canceled) jumpInput = false;
//                 break;
//             case "Move":
//                 moveInput = inputContext.ReadValue<Vector2>();
//                 Xinput = moveInput.x;
//                 break;
//
//         }
//         Debug.Log("Input Performed! " + inputContext);
//     }
// }
//

