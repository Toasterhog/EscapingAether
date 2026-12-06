using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerStates
{
    public class Dash : PlayerState
    {
        [Tooltip("Man går tilbaka till idle/fall etc när antingen man har färdats längre än DISTANCE ELLER det har gått längre än DURATION sekunder från att dashen började.")]
        public float Distance = 5f;
        [Tooltip("Man går tilbaka till idle/fall etc när antingen man har färdats längre än DISTANCE ELLER det har gått längre än DURATION sekunder från att dashen började.")]
        public float Duration = 2f;
        [Tooltip("Den (nuvarande konstanta) hastigheten")]
        public float Speed = 15f;
        [Tooltip("Om hastigheten ska nollställas när dashen slutar")]
        public bool StopOnExit = false;
        [Tooltip("tid mellan man slutat dasha till man kan igen")]
        public float cooldown = 1;

        
        private float enterTime;
        private Vector3 enterPosition;
        private float direction;
        protected override void OnProcess()
        {
            ctx.Velocity = new Vector2(direction * Speed, 0);
            
            if (Time.time - enterTime > Duration || Mathf.Abs(ctx.transform.position.x - enterPosition.x) > Distance)
            {
                ChangeState((PlayerStateRoot)Parent);
            }
        }

        protected override void OnEnter()
        {
            if(!AllowedToEnter()) Debug.LogWarning("enter dash before cooldown");
            ctx.spriteRenderer.color = Color.orange;
            enterTime = Time.time;
            enterPosition = ctx.transform.position;
            direction =  ctx.spriteRenderer.flipX ? -1 : 1;
            ctx.animator.Play("dash");
        }

        protected override void OnExit()
        {
            if(StopOnExit) ctx.Velocity = Vector2.zero;
        }

        public bool AllowedToEnter()
        {
            return enterTime + Duration + cooldown <= Time.time;
        }

        public void ResetCooldown()
        {
            enterTime = 0f;
        }
    }
}

