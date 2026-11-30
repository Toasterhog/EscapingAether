using UnityEngine;

namespace PlayerStates
{
    public class Idle : PlayerState
    {
        protected override void OnProcess()
        {
            if(ctx.Xinput != 0) ChangeState(WalkState);
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.dodgerBlue;
            ctx.animator.Play("PlayerIdle");
        }

        public override State[] GetCildStates() => new State[] {};
    }
}

