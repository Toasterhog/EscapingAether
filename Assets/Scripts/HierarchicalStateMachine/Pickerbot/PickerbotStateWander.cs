using EnemyStates;

namespace PickerbotStates
{
    public class PickerbotStateWander :  PickerbotState
    {
        public PickerbotStateIdle idle;
        public PickerbotStateWalk walk;
        
        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle, walk};
        }
    }
}