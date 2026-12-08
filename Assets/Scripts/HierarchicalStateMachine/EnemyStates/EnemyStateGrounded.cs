// using System.Collections.Generic;
// using UnityEngine;
//
// namespace EnemyStates
// {
//     public class EnemyStateGrounded : EnemyState
//     {
//         public EnemyState idle;
//         public EnemyState walk;
//         public EnemyState fall;
//         
//         protected override void OnProcess()
//         {
//             
//             // if (!ctx.Grounded) //måste vara i denna ordning och med else if, jättekonstig bugg annars
//             // {
//             //     ChangeState(fall);
//             // }
//         }
//         protected override void OnEnter()
//         {
//             ctx.spriteRenderer.color = Color.gray;
//         }
//
//         public override State GetInitialState() => idle;
//         public override State[] GetCildStates()
//         {
//             List<State> res = new();
//             if(idle != null) res.Add(idle);
//             if(walk != null) res.Add(walk);
//             if(fall != null) res.Add(fall);
//             return res.ToArray();
//         }
//     }
// }
//
