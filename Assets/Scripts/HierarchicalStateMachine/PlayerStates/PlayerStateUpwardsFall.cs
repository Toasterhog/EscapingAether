using UnityEngine;

namespace PlayerStates
{
    public class UpwardsFall : PlayerState
    {
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            if (ctx.JumpInput && ctx.StairConnect)
            {
                Debug.Log("You are climbing");
                Parent.ChangeState(ClimbState);
            }
            else if (ctx.Velocity.y < 0f)
            {
                Parent.ChangeState(FallState);
            }

            
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.spriteRenderer.color = Color.limeGreen;
        }
        
        public override State[] GetCildStates() => new State[] {};
    }
}

