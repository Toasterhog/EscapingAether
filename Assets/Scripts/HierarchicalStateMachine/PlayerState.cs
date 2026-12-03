using PlayerStates;
using UnityEngine;

public abstract class PlayerState : State
{
    protected PlayerCore ctx;
    public override void SetContext(MonoBehaviour context) => ctx ??= (PlayerCore)context;
    protected PlayerStateGrounded GroundedState => ctx.Root.grounded;
    protected Idle IdleState => ctx.Root.grounded.idle;
    protected Airborne AirborneState => ctx.Root.airborne;
    protected Fall FallState => ctx.Root.airborne.fall;
    protected Jump JumpState => ctx.Root.airborne.jump;
    protected Climb ClimbState => ctx.Root.airborne.climb;
    protected UpwardsFall UpwardsFallState => ctx.Root.airborne.upwardsFall;
    

}