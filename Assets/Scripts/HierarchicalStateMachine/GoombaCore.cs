// using EnemyStates;
// using UnityEngine;
//
// namespace EnemyStates
// {
//     public class GoombaCore : EnemyCore
// {
//     public EnemyState Root;
//     [SerializeField] private Collider2D groundCheckCollider;
//     [SerializeField] private LayerMask groundLayer;
//     
//     public Rigidbody2D body;
//     public SpriteRenderer spriteRenderer;
//     public Animator animator;
//     
//     [HideInInspector] public bool Grounded;
//     [HideInInspector] public bool LookingRight;
//     [HideInInspector] public Vector2 Velocity;
//     
//     public override void Start()
//     {
//         //groundLayer = LayerMask.GetMask("Ground");
//         Root.Init(this);
//         Root.Enter();
//         Root.ChangeState(Root);
//     }
//
//     public override void Update()
//     {
//         base.Update();
//     }
//    
//
//     
//
//     public void ApplyMoeveX(float velocityTarget, float acceleration = 60f) =>
//         ApplyMoeveX(velocityTarget, acceleration, acceleration, acceleration);
//     public void ApplyMoeveX(float velocityTarget, float acceleration, float turnAroundAcceleration, float friction)
//     {
//         if (velocityTarget > 0)
//         {
//             if (Velocity.x >= velocityTarget) return;
//             if(Velocity.x >= 0) Velocity.x =  Mathf.Min(Velocity.x + acceleration * Time.deltaTime, velocityTarget);
//             else Velocity.x = Mathf.Min(Velocity.x + turnAroundAcceleration * Time.deltaTime, velocityTarget);
//         }
//         else if (velocityTarget < 0)
//         {
//             if (Velocity.x <= velocityTarget) return;
//             if(Velocity.x <= 0) Velocity.x =  Mathf.Max(Velocity.x - acceleration * Time.deltaTime, velocityTarget);
//             else Velocity.x = Mathf.Max(Velocity.x - turnAroundAcceleration * Time.deltaTime, velocityTarget);
//         }
//         else
//         {
//             if(Velocity.x > 0) Velocity.x = Mathf.Max(0,  Velocity.x - friction * Time.deltaTime);
//             else if(Velocity.x < 0) Velocity.x = Mathf.Min(0,  Velocity.x + friction * Time.deltaTime);
//         }
//     }
//
//     public void FaceTowardMoveInput()
//     {
//         //if(Xinput != 0) spriteRenderer.flipX = Xinput < 0;
//     }
// }
// }
//
