using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateFollow :  PickerbotState
    {
        public float Speed = 5f;
        public float TryToAttackRange = 1.5f;
    
        protected override void OnProcess()
        {
            float sdtt = ctx.signedDistanceToTarget;
            float direction = Mathf.Sign(sdtt);
            ctx.FaceDirection = direction;
            ctx.ApplyWalkSpeed(direction * Speed, 25f);
            if (!ctx.PlayerIsInVisionRange)
            {
                ChangeState(wanderState);
            }
            else if(sdtt * direction < TryToAttackRange)
            {
                ChangeState(attackState);
            }
        }

        protected override void OnEnter()
        {
            ctx.PickAnimator.Play("WalkAggressive");
        }
    }
}