using UnityEngine;

namespace PlayerStates
{
    
    [RequireComponent(typeof(Jump),typeof(UpwardsFall),typeof(Fall))]
    public class Airborne : PlayerState
    {
        public Jump jump;
        public UpwardsFall upwardsFall;
        public Fall fall;

        public float moveSpeed = 6f;
        public float moveAcceleration = 60f;
        void Awake()
        {
            jump = GetComponent<Jump>();
            upwardsFall = GetComponent<UpwardsFall>();
            fall = GetComponent<Fall>();
        }
        protected override void OnProcess()
        {
            if (core.Grounded)
            {
                ChangeState(( ((PlayerStateRoot)core.Root).grounded ));
            }

            core.Velocity.x = Mathf.MoveTowards(core.Velocity.x, core.Xinput * moveSpeed, Time.deltaTime * moveAcceleration);


        }
        protected override void OnEnter()
        {
            core.spriteRenderer.color = Color.gray;
        }
        protected override void OnExit()
        {
            core.body.gravityScale = 1f;
        }

        public override State GetInitialState() => fall;
        public override State[] GetCildStates()
        {
            return new State[] {jump, upwardsFall, fall};
        }
    }
}

