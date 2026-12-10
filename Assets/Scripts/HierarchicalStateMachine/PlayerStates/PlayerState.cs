using UnityEngine;

namespace PlayerStates
{
    public abstract class PlayerState : State
    {
        protected PlayerCore ctx;
        public override void SetContext(MonoBehaviour context) => ctx ??= (PlayerCore)context;
        //grounded
        protected PlayerStateGrounded GroundedState => ctx.Root.grounded;
        protected Idle IdleState => ctx.Root.grounded.idle;
        protected Walk WalkState => ctx.Root.grounded.walk;
        protected Heal HealState => ctx.Root.grounded.heal;
        //airborne
        protected Airborne AirborneState => ctx.Root.airborne;
        protected Fall FallState => ctx.Root.airborne.fall;
        protected Jump JumpState => ctx.Root.airborne.jump;
        protected UpwardsFall UpwardsFallState => ctx.Root.airborne.upwardsFall;
        protected Climb ClimbState => ctx.Root.AirborneState.climb;
        //root
        protected Dash DashState => ctx.Root.dash;
        protected Attack AttackState => ctx.Root.attack;
        protected Hurt HurtState => ctx.Root.hurt;
        protected Die DieState => ctx.Root.die;


    }
}
