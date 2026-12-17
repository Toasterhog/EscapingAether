using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateRoot : PickerbotState
    {
        public PickerbotStateWander wander;
        public PickerbotStateChase chase;
        public PickerbotStateDie die;
        
       
    
        public override State GetInitialState() => wander;
        public override State[] GetCildStates()
        {
            return new State[] {wander, chase, die};
        }
    }
}

