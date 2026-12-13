using UnityEngine;

namespace TurtleStates
{
    public class TurtleStateWalk : TurtleState
    {
        private float timer;
        public float StateDuration = 1f;
        protected override void OnProcess()
        {
            timer += Time.deltaTime;
            if (timer >= StateDuration)
            {
                ChangeState(HideState);
            }
            ctx.Velocity = new Vector2(ctx.FaceDirection, 0);
        }

        protected override void OnEnter()
        {
            timer = 0;
            ctx.animator.SetTrigger("wake");
            ctx.FaceDirection = Random.Range(-1f, 1f);
            ctx.trackAnimator.speed = 1f;
            
        }
    }

}
