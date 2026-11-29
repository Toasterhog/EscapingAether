using UnityEngine;

namespace PlayerStates
{
    public class UpwardsFall : PlayerState
    {
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            if (core.Velocity.y < 0f)
            {
                Parent.ChangeState(((Airborne)Parent).fall);
            }
        
            // if (core.Grounded)
            // {
            //     core.StateMachine.ChangeState(new PlayerStateIdle());
            // }
            
        }

        protected override void OnEnter()
        {
            core.body.gravityScale = GravityScale;
            core.spriteRenderer.color = Color.limeGreen;
        }
        // public override void Exit(Context ctx)
        // {
        //     if (ctx is PlayerContext c)
        //     {
        //         c.GameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
        //     }
        // }
        protected override void OnExit()
        {
        }
        public override State[] GetCildStates()
        {
            return new State[] {};
        }
    }

}

