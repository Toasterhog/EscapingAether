using UnityEngine;

namespace PlayerStates
{
    
    [RequireComponent(typeof(Jump),typeof(UpwardsFall),typeof(Fall))]
    public class Airborne : PlayerState
    {
        public Jump jump;
        public Climb climb;
        public UpwardsFall upwardsFall;
        public Fall fall;

        public float moveSpeed = 6f;
        public float moveAcceleration = 40f;
        public float moveTurnAroundAccleration = 50f;
        public float moveAirFriction = 10f;
        void Awake()
        {
            jump = GetComponent<Jump>();
            climb = GetComponent<Climb>();
            upwardsFall = GetComponent<UpwardsFall>();
            fall = GetComponent<Fall>();
        }
        protected override void OnProcess()
        {
            if (ctx.Grounded)
            {
                ChangeState(GroundedState);
            }
            
            ctx.ApplyMoeveX(ctx.Xinput * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveAirFriction);
            ctx.FaceTowardMoveInput();
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
            ctx.animator.Play("PlayerJump");
        }
        protected override void OnExit()
        {
            ctx.body.gravityScale = 1f;
        }

        public override State GetInitialState() => fall;
        public override State[] GetCildStates()
        {
            return new State[] {jump, upwardsFall, fall, climb};
        }
    }
}

