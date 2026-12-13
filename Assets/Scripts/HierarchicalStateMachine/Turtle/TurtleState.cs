using UnityEngine;

namespace TurtleStates
{
    public class TurtleState : State
    {
        public override void SetContext(MonoBehaviour ctx) => this.ctx = (TurtleCore)ctx;
        protected TurtleCore ctx;

        protected TurtleStateWalk WalkState => ctx.Root.walk;
        protected TurtleStateHide HideState => ctx.Root.hide;
    }
}