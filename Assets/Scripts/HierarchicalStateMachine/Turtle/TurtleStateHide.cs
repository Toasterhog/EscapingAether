using UnityEngine;

namespace TurtleStates
{
    public class TurtleStateHide : TurtleState
    {
        private float timer;
        public Vector2 StateDurationRange = new Vector2(1f, 2f);
        private float stateDuration = 1f;
        protected override void OnProcess()
        {
            timer += Time.deltaTime;
            if (timer >= stateDuration)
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
            stateDuration = Random.Range(StateDurationRange.x, StateDurationRange.y);
        }
    }
    

}
