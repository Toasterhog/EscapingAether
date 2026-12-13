using UnityEngine;

namespace TurtleStates
{
    public class TurtleStateHide : TurtleState
    {
        private float timer;
        public float StateDuration = 1f;
        protected override void OnProcess()
        {
            timer += Time.deltaTime;
            if (timer >= StateDuration)
            {
                ChangeState(WalkState);
            }
        }

        protected override void OnEnter()
        {
            timer = 0;
            ctx.animator.SetTrigger("hide");
            ctx.trackAnimator.speed = 0;
            ctx.Velocity = Vector2.zero;
        }
    }
    

}
