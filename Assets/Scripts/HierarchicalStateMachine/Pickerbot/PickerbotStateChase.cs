using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateChase :  PickerbotState
    {
        public PickerbotStateAttack attack;
        public PickerbotStateFollow follow;
        
        
        public override State GetInitialState() => follow;
        public override State[] GetCildStates()
        {
            return new State[] {follow, attack};
        }
    }
}