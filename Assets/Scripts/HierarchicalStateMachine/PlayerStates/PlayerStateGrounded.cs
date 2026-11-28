using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(PlayerStateIdle))]
    public class PlayerStateGrounded : PlayerState
    {
        public PlayerStateIdle idle;
        protected override void OnProcess()
        {
            if (core.JumpInput)
            {
                ChangeStateVertical(( ((PlayerStateRoot)core.Root).airborne.jump ));
            }

            if (!core.Grounded)
            {
                ChangeStateVertical( ((PlayerStateRoot)core.Root).airborne.fall);
            }
            
        }
        protected override void OnEnter()
        {
            core.gameObject.GetComponent<SpriteRenderer>().color = Color.gray;
        }

        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle};
        }
    }
}

