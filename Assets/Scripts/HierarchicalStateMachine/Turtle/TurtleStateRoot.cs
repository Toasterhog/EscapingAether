using UnityEngine;

namespace TurtleStates
{
    public class TurtleStateRoot : TurtleState
    {
        public TurtleStateHide hide;
        public TurtleStateWalk walk;

        public override State GetInitialState() => hide;

        public override State[] GetCildStates()
        {
            return new State[] { hide, walk };
        }
    }
}