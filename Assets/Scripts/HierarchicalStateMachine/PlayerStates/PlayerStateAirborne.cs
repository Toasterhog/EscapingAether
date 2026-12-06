using UnityEngine;

namespace PlayerStates
{
    
    [RequireComponent(typeof(Jump),typeof(UpwardsFall),typeof(Fall))]
    public class Airborne : PlayerState
    {
        public Jump jump;
        public UpwardsFall upwardsFall;
        public Fall fall;
        public Climb climb;
        
        [Tooltip("Topphastighet / målhastighet för höger och vänster. Går att få högre hastighet genom att bli puttad.")]
        public float moveSpeed = 6f;
        [Tooltip("Acceleration från 0 hastighet till movespeed. Bara i x-led")]
        public float moveAcceleration = 40f;
        [Tooltip("Acceleration från om man rör sig i fel riktning jämfört movespeed till 0 hastighet. Bara i x-led")]
        public float moveTurnAroundAccleration = 50f;
        [Tooltip("Acceleration från godtyckligt till stillastående (när man slutar trycka A eller D. Obs: påverkar bara i X-led")]
        public float moveAirFriction = 10f;
        [Tooltip("Liknande coyote. Låter en trycka jump innan man landat.")]
        public float AcceptEarlyJumpinputTime = 0.1f;
        public AudioSource LandingSound;
        void Awake()
        {
            jump = GetComponent<Jump>();
            upwardsFall = GetComponent<UpwardsFall>();
            fall = GetComponent<Fall>();
            climb = GetComponent<Climb>();
        }
        protected override void OnProcess()
        {
            if (ctx.Grounded)
            {
                //TODO: BUGBUGBUGBUG
                Debug.LogError("jumppp "+(Time.time - ctx.JumpInputPerformedTime < AcceptEarlyJumpinputTime));
                Debug.Log("perftime"+ctx.JumpInputPerformedTime);
                if(Time.time - ctx.JumpInputPerformedTime < AcceptEarlyJumpinputTime ) ChangeState(JumpState); 
                else ChangeState(GroundedState);
                LandingSound.Play();
            }
            else if (ctx.DashInpt && DashState.AllowedToEnter())
            {
                ChangeState(DashState);
            }
            else if (ctx.AttackInput)
            {
                ChangeState(AttackState);
            }
            else if ( ctx.MoveInput.y > 0 &&  ClimbState.IntersectsLadder())
            {
                ChangeState(ClimbState);
            }
            ctx.ApplyMoeveX(ctx.Xinput * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveAirFriction);
            ctx.FaceTowardMoveInput();
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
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

