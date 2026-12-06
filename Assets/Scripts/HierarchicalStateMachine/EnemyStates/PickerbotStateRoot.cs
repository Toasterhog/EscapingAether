using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    // public class PickerbotStateRoot : PickerbotState
    // {
    //     public PickerbotStateWander wander;
    //     public PickerbotStateChase chase;
    //     public PickerbotStateFall fall;
    //     public PickerbotStateDie die;
    //     
    //     protected override void OnEnter()
    //     {
    //         ctx.spriteRenderer.color = Color.gray;
    //     }
    //
    //     public override State GetInitialState() => wander;
    //     public override State[] GetCildStates()
    //     {
    //         return new State[] {wander, chase, fall, die};
    //     }
    // }
    public class PickerbotStateRoot : PickerbotState //temp till andra states implementerat
    {
        public PickerbotStateWander wander;
        
        
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => wander;
        public override State[] GetCildStates()
        {
            return new State[] {wander};
        }
    }
}

