using EnemyStates;
using UnityEngine;

namespace PickerbotStates
{
    public class PickerbotStateAttack :  PickerbotState
    {
        private float enterTime;
        public float stateDuration = 1f;
        
        protected override void OnProcess()
        {
            if(enterTime + stateDuration < Time.time) ChangeState(chaseState);
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.red;
            enterTime = Time.time;
            ctx.PickAnimator.Play("Peck");
            ctx.Velocity = Vector2.zero;
            ctx.TrackAnimator.speed = 0;
        }
        
    }
}