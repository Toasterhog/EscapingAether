using PickerbotStates;
using UnityEngine;

namespace PickerbotStates
{
    public abstract class PickerbotState : State
    {
        protected PickerBotCore ctx;
        public override void SetContext(MonoBehaviour context) => ctx ??= (PickerBotCore)context;

        protected PickerbotStateWander wanderState => ctx.Root.wander;
        protected PickerbotStateWalk walkState => ctx.Root.wander.walk;
        protected PickerbotStateIdle idleState => ctx.Root.wander.idle;
        protected PickerbotStateChase chaseState => ctx.Root.chase;
        protected PickerbotStateAttack attackState => ctx.Root.chase.attack;
        protected PickerbotStateFollow followState => ctx.Root.chase.follow;
    }
}
