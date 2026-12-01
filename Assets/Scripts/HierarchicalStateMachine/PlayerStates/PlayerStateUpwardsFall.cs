using UnityEngine;

namespace PlayerStates
{
    public class UpwardsFall : PlayerState
    {
        [Tooltip("Multiplicerare med den globala fysik gravitation inställningen. 0 = ingen gravitation, 1 = samma som default, >1 = mer gravitation.")]
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            if (ctx.Velocity.y < 0f)
            {
                Parent.ChangeState(FallState);
            }
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.spriteRenderer.color = Color.limeGreen;
            ctx.animator.Play("fall");
        }
        
        public override State[] GetCildStates() => new State[] {};
    }
}

