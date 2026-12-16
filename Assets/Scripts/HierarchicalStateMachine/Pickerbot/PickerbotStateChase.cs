using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateChase :  PickerbotState
    {
        public PickerbotStateAttack attack;
        public PickerbotStateFollow follow;

        protected override void OnEnter()
        {
            ctx.SetHeadSpriteAgressive(true);
        }
        
        public override State GetInitialState() => follow;
        public override State[] GetCildStates()
        {
            return new State[] {follow, attack};
        }
    }
}