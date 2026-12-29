using UnityEngine;

namespace TurtleStates
{
    public class TurtleStateWalk : TurtleState
    {
        private float timer;
        public Vector2 StateDurationRange = new Vector2(1f, 2f);
        private float stateDuration = 1f;
        public float Speed = 1.5f;
        protected override void OnProcess()
        {
            timer += Time.deltaTime;
            if (timer >= stateDuration)
            {
                ChangeState(HideState);
            }
            //ctx.Velocity = new Vector2(ctx.FaceDirection * Speed, 0);
            ctx.ApplyMoeveX(ctx.FaceDirection * Speed);
        }

        protected override void OnEnter()
        {
            timer = 0;
            ctx.animator.SetTrigger("wake");
            ctx.FaceDirection = Random.Range(-1f, 1f);
            ctx.trackAnimator.speed = Speed;
            stateDuration = Random.Range(StateDurationRange.x, StateDurationRange.y);
            
        }
    }

}
