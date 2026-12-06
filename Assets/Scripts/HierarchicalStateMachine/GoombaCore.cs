// using EnemyStates;
// using UnityEngine;
//
// namespace EnemyStates
// {
//     public class GoombaCore : EnemyCore<State>
// {
//     public State Root;
//     [SerializeField] private Collider2D groundCheckCollider;
//     [SerializeField] private LayerMask groundLayer;
//     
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
// }
// }
//
