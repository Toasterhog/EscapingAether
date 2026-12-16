using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateFollow :  PickerbotState
    {
        public float Speed = 5f;
        public float TryToAttackRange = 1.5f;
        public float giveUpRange = 4f;
        protected override void OnProcess()
        {
            float absDiff = Mathf.Abs(ctx.signedDistanceToTarget);
            if(absDiff < TryToAttackRange)
            {
                ChangeState(attackState);
                return;
            }
            if (absDiff > giveUpRange)
            {
                ChangeState(wanderState);
            }
            float direction = Mathf.Sign(ctx.signedDistanceToTarget);
            ctx.Velocity.x = direction * Speed;
            ctx.FaceDirection = direction;
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.orangeRed;
            ctx.PickAnimator.Play("WalkAggressive");
            ctx.TrackAnimator.speed = Speed;
        }
    }
}