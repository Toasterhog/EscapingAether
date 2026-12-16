using UnityEngine;

namespace PlayerStates
{
    public class Jump : PlayerState
    {
        [Tooltip("Hastighet som sätts en gång när man trycker space")]
        [SerializeField] private float JumpForce = 5f;
        [Tooltip("Multiplicerare med den globala fysik gravitation inställningen. 0 = ingen gravitation, 1 = samma som default, >1 = mer gravitation.")]
        [SerializeField] private float GravityScale = 1f;
        public AudioSource jumpSound;
        protected override void OnProcess()
        {
            if ( !ctx.JumpInput)
            {
                Parent.ChangeState(FallState);
            }
            if (ctx.Velocity.y < 0f)
            {
                Parent.ChangeState(FallState);
            }
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.spriteRenderer.color = Color.darkSeaGreen;
            ctx.animator.Play("jump");
            jumpSound.Play();
            ctx.Velocity.y = JumpForce;
            
            //ctx.JumpInputPerformedTime = 0; //bör ej göra stor skillnad med förhindrar flera hopp om de är väldigt kort //BUGGIGT fast i airborne tror jag
        }
        
    }

}

