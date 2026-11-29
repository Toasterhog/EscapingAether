using System;
using Unity.VisualScripting;
using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(Idle))]
    public class PlayerStateGrounded : PlayerState
    {
        public Idle idle;
        public float moveSpeed = 7f;
        public float moveAcceleration = 120f;
        protected override void OnProcess()
        {
            if (core.JumpInput)
            {
                Debug.Log("grounded if jump");
                ChangeState(( ((PlayerStateRoot)core.Root).airborne.jump ));
            }
            else if (!core.Grounded) //måste vara i denna ordning och med else if, jättekonstig bugg annars
            {
                Debug.Log("grounded if not grounded");
                ChangeState( ((PlayerStateRoot)core.Root).airborne.fall);
            }
            

            core.Velocity.x = Mathf.MoveTowards(core.Velocity.x, core.Xinput * moveSpeed, Time.deltaTime * moveAcceleration);

        }
        protected override void OnEnter()
        {
            core.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle};
        }
    }
}

